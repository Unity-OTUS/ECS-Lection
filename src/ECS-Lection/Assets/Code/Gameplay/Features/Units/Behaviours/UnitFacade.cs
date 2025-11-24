using Code._Core;
using Code.Gameplay.Features.Units.Select.Behaviours;
using Code.LeoECS.Components;
using Code.LeoECS.Components._Common;
using Code.Network.Client;
using Leopotam.EcsLite.Entities;
using UnityEngine;

namespace Code.Gameplay.Features.Units.Behaviours
{
  public class UnitFacade : MonoBehaviour
  {
    [field: SerializeField] public Entity Entity { get; private set; }
    [field: SerializeField] public UnitAnimator UnitAnimator { get; private set; }
    [field: SerializeField] public UnitSelectedVisual UnitSelectedVisual { get; private set; }
    public OwnerId OwnerId {  get; private set; }

    public void SetSelectedUnit(bool isSelected)
    {
      if (isSelected)
      {
        var _world = Entity.GetWorld();
        _world.GetPool<SelectedTag>().Add(Entity.Id);
        UnitSelectedVisual.UpdateVisual(isSelected);
      }
      else
      {
        var _world = Entity.GetWorld();
        _world.GetPool<SelectedTag>().Del(Entity.Id);
        UnitSelectedVisual.UpdateVisual(isSelected);
      }
    }

    public void SetOwner(OwnerId ownerId) => 
      OwnerId = ownerId;
  }
}