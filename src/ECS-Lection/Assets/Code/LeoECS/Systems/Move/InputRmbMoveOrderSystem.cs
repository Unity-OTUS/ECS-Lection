using Code._Core;
using Code.LeoECS.Components._Common;
using Code.LeoECS.Components.Move;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.LeoECS.Systems.Move
{
  public class InputRmbMoveOrderSystem : IEcsRunSystem
  {
    readonly EcsFilterInject<Inc<SelectedTag, TransformRef, MoveStatsComponent>> _selectedUnits;
    readonly EcsPoolInject<MoveToComponent> _moveToPool;

    private readonly Camera _cam;
    private readonly LayerMask _groundMask; // слои «земли», куда можно кликать
    private readonly float _raycastMaxDistance;

    public InputRmbMoveOrderSystem(
      Camera cam,
      float raycastMaxDistance = 2000f)
    {
      _cam = cam;
      _groundMask = LayerMask.GetMask(LayerMasks.GROUND);
      _raycastMaxDistance = raycastMaxDistance;
    }

    public void Run(IEcsSystems systems)
    {
      if (!Input.GetMouseButtonDown(1))
        return;

      if (_cam == null)
      {
        // Debug.LogError("RMB: Camera is null");
        return;
      }

      // Debug.Log($"RMB: mouse={Input.mousePosition} mask={_groundMask.value} dist={_raycastMaxDistance}");

      var ray = _cam.ScreenPointToRay(Input.mousePosition);
      // if (Physics.Raycast(ray, out var hitAny, _raycastMaxDistance, ~0, QueryTriggerInteraction.Collide))
      //   Debug.Log($"HIT(any): {hitAny.collider.name} layer={hitAny.collider.gameObject.layer}");
      // else
      //   Debug.Log("HIT(any): NONE");

      // 3) Твой целевой рейкаст
      if (!Physics.Raycast(ray, out var hit, _raycastMaxDistance, _groundMask, QueryTriggerInteraction.Collide))
      {
        // Debug.Log("HIT(groundMask): NONE");
        return;
      }

      // Debug.Log($"HIT(groundMask): {hit.collider.name} @ {hit.point}");
      // Debug.Log(hit.collider.gameObject.name);

      foreach (var entity in _selectedUnits.Value)
      {
        // выдать / заменить приказ MoveTo
        ref var order 
          = ref (_moveToPool.Value.Has(entity)
          ? ref _moveToPool.Value.Get(entity)
          : ref _moveToPool.Value.Add(entity));
        order.Value = hit.point;
      }
    }
  }
}