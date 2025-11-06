using Code.Gameplay.Features.Units.Behaviours;
using Code.LeoECS.Components._Common;
using Code.LeoECS.Components.Attack;
using Code.LeoECS.Components.Move;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.LeoECS.Systems.Attack
{
  public sealed class MeleeAttackSystem : IEcsRunSystem
  {
    readonly EcsFilterInject<Inc<MeleeAttackComponent, TransformRef, OwnerTag>> _attackers;
    readonly EcsFilterInject<Inc<TransformRef, OwnerTag, HealthComponent>> _targets;

    readonly EcsPoolInject<MeleeAttackComponent> _meleePool;
    readonly EcsPoolInject<TransformRef> _transformPool;
    readonly EcsPoolInject<OwnerTag> _ownerPool;
    private readonly EcsPoolInject<MoveToComponent> _moveToPool;

    // пул для события — мы будем создавать сущности вручную через мир, поэтому инъект пул не обязателен,
    // но для консистентности можно оставить тип:
    readonly EcsPoolInject<DamageEvent> _damageEventPool = default;

    public void Run(IEcsSystems systems)
    {
      var world = systems.GetWorld();

      float dTime = Time.deltaTime;

      foreach (var entity in _attackers.Value)
      {
        ref var melee = ref _meleePool.Value.Get(entity);
        ref var transform = ref _transformPool.Value.Get(entity);
        ref var owner = ref _ownerPool.Value.Get(entity);

        if (melee.SearchInterval <= 0f) 
          melee.SearchInterval = 0.5f;
        if (melee.AttackInterval <= 0f) 
          melee.AttackInterval = melee.SearchInterval;

        melee.searchTimer -= dTime;
        melee.attackTimer -= dTime;

        int bestEnemy = -1;
        float bestSqr = melee.Range * melee.Range;

        if (melee.searchTimer <= 0f)
        {
          melee.searchTimer = melee.SearchInterval;
          Vector3 myPos = transform.Value.position;

          foreach (var candidate in _targets.Value)
          {
            if (candidate == entity) continue;
            ref var candidateOwner = ref _ownerPool.Value.Get(candidate);
            if (candidateOwner.Value == owner.Value) continue;

            ref var candidateHp = ref systems.GetWorld().GetPool<HealthComponent>().Get(candidate);
            if (candidateHp.Value <= 0f) continue;

            Vector3 candidatePos = _transformPool.Value.Get(candidate).Value.position;
            Vector3 direction = candidatePos - myPos;
            direction.y = 0f;
            float sq = direction.sqrMagnitude;
            if (sq <= bestSqr)
            {
              bestSqr = sq;
              bestEnemy = candidate;
            }
          }
        }

        if (bestEnemy != -1)
        {
          // стопаем движение
          if (_moveToPool.Value.Has(entity)) _moveToPool.Value.Del(entity);

          // удар по кулдауну
          if (melee.attackTimer <= 0f)
          {
            melee.attackTimer = melee.AttackInterval;
            
            {
              var myT = transform.Value;
              Vector3 myPos = myT.position;
              Vector3 targetPos = _transformPool.Value.Get(bestEnemy).Value.position;

              Vector3 to = targetPos - myPos; to.y = 0f;
              if (to.sqrMagnitude > 0.0001f)
              {
                var lookRot = Quaternion.LookRotation(to.normalized, Vector3.up);
                myT.rotation = lookRot; // жёсткий разворот именно в кадре удара
              }
            }
            
            // запускаем анимацию атаки
            var unit = transform.Value.GetComponent<UnitFacade>();
            if (unit != null)
              unit.UnitAnimator.Attack();

            // создаём сущность-событие урона
            int ev = world.NewEntity();
            ref var evData = ref world.GetPool<DamageEvent>().Add(ev);
            evData.TargetEntity = bestEnemy;
            evData.Amount = melee.Damage;
            evData.SourceEntity = entity;  
          }
        }
      }
    }
  }
}