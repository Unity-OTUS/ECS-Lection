using Code.Gameplay.Features.Units.Behaviours;
using Code.LeoECS.Components;
using Code.LeoECS.Components._Common;
using Code.LeoECS.Components.Move;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.LeoECS.Systems
{
  public sealed class MeleeAttackSystem : IEcsRunSystem
  {
    readonly EcsFilterInject<Inc<MeleeAttackComponent, TransformRef, OwnerComponent>> _attackers = default;
    readonly EcsFilterInject<Inc<TransformRef, OwnerComponent, HealthComponent>> _targets = default;

    readonly EcsPoolInject<MeleeAttackComponent> _meleePool = default;
    readonly EcsPoolInject<TransformRef> _trPool = default;
    readonly EcsPoolInject<OwnerComponent> _ownerPool = default;
    readonly EcsPoolInject<MoveToComponent> _moveToPool = default;

    // пул для события — мы будем создавать сущности вручную через мир, поэтому инъект пул не обязателен,
    // но для консистентности можно оставить тип:
    readonly EcsPoolInject<DamageEvent> _damageEventPool = default;

    public void Run(IEcsSystems systems)
    {
      var world = systems.GetWorld();

      float dt = Time.deltaTime;

      foreach (var e in _attackers.Value)
      {
        ref var melee = ref _meleePool.Value.Get(e);
        ref var tr = ref _trPool.Value.Get(e);
        ref var owner = ref _ownerPool.Value.Get(e);

        if (melee.SearchInterval <= 0f) melee.SearchInterval = 0.5f;
        if (melee.AttackInterval <= 0f) melee.AttackInterval = melee.SearchInterval;

        melee.searchTimer -= dt;
        melee.attackTimer -= dt;

        int bestEnemy = -1;
        float bestSqr = melee.Range * melee.Range;

        if (melee.searchTimer <= 0f)
        {
          melee.searchTimer = melee.SearchInterval;
          Vector3 myPos = tr.Value.position;

          foreach (var cand in _targets.Value)
          {
            if (cand == e) continue;
            ref var cOwner = ref _ownerPool.Value.Get(cand);
            if (cOwner.Value == owner.Value) continue;

            ref var cHp = ref systems.GetWorld().GetPool<HealthComponent>().Get(cand);
            if (cHp.Value <= 0f) continue;

            Vector3 cPos = _trPool.Value.Get(cand).Value.position;
            Vector3 d = cPos - myPos;
            d.y = 0f;
            float sq = d.sqrMagnitude;
            if (sq <= bestSqr)
            {
              bestSqr = sq;
              bestEnemy = cand;
            }
          }
        }

        if (bestEnemy != -1)
        {
          // стопаем движение
          if (_moveToPool.Value.Has(e)) _moveToPool.Value.Del(e);

          // удар по кулдауну
          if (melee.attackTimer <= 0f)
          {
            melee.attackTimer = melee.AttackInterval;
            
            {
              var myT = tr.Value;
              Vector3 myPos = myT.position;
              Vector3 targetPos = _trPool.Value.Get(bestEnemy).Value.position;

              Vector3 to = targetPos - myPos; to.y = 0f;
              if (to.sqrMagnitude > 0.0001f)
              {
                var lookRot = Quaternion.LookRotation(to.normalized, Vector3.up);
                myT.rotation = lookRot; // жёсткий разворот именно в кадре удара
              }
            }

            // создаём сущность-событие урона
            int ev = world.NewEntity();
            ref var evData = ref world.GetPool<DamageEvent>().Add(ev);
            evData.TargetEntity = bestEnemy;
            evData.Amount = melee.Damage;
            evData.SourceEntity = e;  

            // запускаем анимацию атаки
            var unit = tr.Value.GetComponent<UnitFacade>();
            if (unit != null)
              unit.UnitAnimator.Attack();
          }
        }
      }
    }
  }
}