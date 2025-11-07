using Code.LeoEcs.Components._Common;
using Code.LeoEcs.Components.Move;
using Leopotam.EcsLite.Entities;
using UnityEngine;

namespace Code.Gameplay.Features.Units.Behaviours
{
  public class KnightInstaller : EntityInstaller
  {
    [SerializeField] private Transform _transform;
    [SerializeField] private UnitFacade _unitFacade;

    protected override void Install(Entity entity)
    {
       entity.AddData(new MoveStatsComponent
       {
         MoveSpeed = 5,
         RotateSpeed = 600,
         StopDistance = 0.2f
       });
       entity.AddData(new TransformObertka{Value = _transform});
    }

    protected override void Dispose(Entity entity)
    {
      entity.GetWorld().DelEntity(entity.Id);
    }
  }
}