using Code.Gameplay.Features.Units.Behaviours;
using Code.LeoECS.Components;
using Code.LeoECS.Components._Common;
using Code.LeoECS.Components.Move;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.LeoECS.Systems
{
  public sealed class MeleeAttack : IEcsRunSystem
  {
    // В случае, если в компонентах не задан интервал, используем 0.5s по умолчанию
    const float DefaultSearchInterval = 0.5f;

    // атакующие юниты
    readonly EcsFilterInject<Inc<MeleeAttackComponent, TransformRef, OwnerComponent>> _attackers = default;

    // потенциальные цели
    readonly EcsFilterInject<Inc<TransformRef, OwnerComponent, HealthComponent>> _targets = default;
    readonly EcsPoolInject<MeleeAttackComponent> _meleePool = default;
    readonly EcsPoolInject<TransformRef> _trPool = default;
    readonly EcsPoolInject<OwnerComponent> _ownerPool = default;
    readonly EcsPoolInject<HealthComponent> _hpPool = default;
    readonly EcsPoolInject<MoveToComponent> _moveToPool = default;

    public void Run(IEcsSystems systems)
    {
      float dt = Time.deltaTime;

      foreach (var entity in _attackers.Value)
      {
        ref var melee = ref _meleePool.Value.Get(entity);
        ref var transform = ref _trPool.Value.Get(entity);
        ref var owner = ref _ownerPool.Value.Get(entity);

        if (melee.SearchInterval <= 0f) melee.SearchInterval = DefaultSearchInterval;
        if (melee.AttackInterval <= 0f) melee.AttackInterval = melee.SearchInterval;

        melee.searchTimer -= dt;
        melee.attackTimer -= dt;

        int bestEnemy = -1;
        float bestSqr = melee.Range * melee.Range;

        // ищем цель по расписанию
        if (melee.searchTimer <= 0f)
        {
          melee.searchTimer = melee.SearchInterval;

          Vector3 myPos = transform.Value.position;
          foreach (var candidat in _targets.Value)
          {
            if (candidat == entity) continue;

            ref var candidatOwner = ref _ownerPool.Value.Get(candidat);
            if (candidatOwner.Value == owner.Value) continue; // свой

            ref var candidatHp = ref _hpPool.Value.Get(candidat);
            if (candidatHp.Value <= 0f) continue; // мёртв

            Vector3 cPos = _trPool.Value.Get(candidat).Value.position;
            Vector3 d = cPos - myPos;
            d.y = 0f;
            float sq = d.sqrMagnitude;

            if (sq <= bestSqr)
            {
              bestSqr = sq;
              bestEnemy = candidat;
            }
          }
        }

        // если враг в радиусе — стопаем движение и бьём по кулдауну
        if (bestEnemy != -1)
        {
          // стоп движения: снимаем MoveToComponent
          if (_moveToPool.Value.Has(entity))
          {
            _moveToPool.Value.Del(entity);
          }

          // готов ли удар?
          if (melee.attackTimer <= 0f)
          {
            melee.attackTimer = melee.AttackInterval;

            if (_hpPool.Value.Has(bestEnemy))
            {
              ref var targetHp = ref _hpPool.Value.Get(bestEnemy);
              targetHp.Value -= melee.Damage;
              if (targetHp.Value < 0f)
                targetHp.Value = 0f;
            }

            // проигрываем анимацию, если есть Animator и задан триггер
            var unit = transform.Value.GetComponent<UnitFacade>();
            if (unit != null)
              unit.UnitAnimator.Attack();
          }
        }
      }
      // если врагов рядом нет — ничего не делаем; MoveTo вернёт другое поведение внешними системами
    }
  }
}