using Code.LeoECS.Components;
using Code.LeoECS.Components._Common;
using Code.LeoECS.Components.Attack;
using Code.LeoECS.Components.Move;
using Leopotam.EcsLite.Entities;
using UnityEngine;

namespace Code.Gameplay.Features.Units.Behaviours
{
  public class KnightInstaller : EntityInstaller
  {
    [SerializeField] private Transform _transform;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private UnitFacade _unitFacade;

    protected override void Install(Entity entity)
    {
      entity.AddData(new UnitFacadeRef { Value = _unitFacade });
      entity.AddData(new MoveStatsComponent
      {
        MoveSpeed = 5,
        RotateSpeed = 800,
        StopDistance = 0.3f
      });
      entity.AddData(new TransformRef { Value = _transform });
      entity.AddData(new HealthComponent() { Value = 100 });
      entity.AddData(new MeleeAttackComponent()
      {
        Damage = 15f,
        Range = 1.6f,
        AttackInterval = 0.6f,
        SearchInterval = 0.4f,
      });
      entity.AddData(new RigidbodyRef { Value = _rigidbody });
    }

    protected override void Dispose(Entity entity)
    {
    }
  }
}