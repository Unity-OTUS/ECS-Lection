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
    }

    protected override void Dispose(Entity entity)
    {
    }
  }
}