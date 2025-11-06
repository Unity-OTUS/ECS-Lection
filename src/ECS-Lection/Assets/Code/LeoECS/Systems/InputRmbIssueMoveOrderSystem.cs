using Code._Core;
using Code.LeoECS.Components;
using Code.LeoECS.Components._Common;
using Code.LeoECS.Components.Move;
using Leopotam.EcsLite;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Code.LeoECS.Systems
{
  public class InputRmbIssueMoveOrderSystem : IEcsRunSystem
  {
    private readonly Camera _cam;
    private readonly LayerMask _groundMask;      // слои «земли», куда можно кликать
    private readonly float _raycastMaxDistance;

    public InputRmbIssueMoveOrderSystem(
      Camera cam,
      float raycastMaxDistance = 2000f)
    {
      _cam = cam;
      _groundMask =  LayerMask.GetMask(LayerMasks.GROUND);
      _raycastMaxDistance = raycastMaxDistance;
    }

    public void Run(IEcsSystems systems)
    {
      // блокируем, если мышь над UI
      if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        return;

      if (!Input.GetMouseButtonDown(1))
        return;
      
      if (_cam == null) { Debug.LogError("RMB: Camera is null"); return; }

      Debug.Log($"RMB: mouse={Input.mousePosition} mask={_groundMask.value} dist={_raycastMaxDistance}");
      
      var ray = _cam.ScreenPointToRay(Input.mousePosition);
      Debug.DrawRay(ray.origin, ray.direction * 50f, Color.cyan, 1f);
      
      if (Physics.Raycast(ray, out var hitAny, _raycastMaxDistance, ~0, QueryTriggerInteraction.Collide))
        Debug.Log($"HIT(any): {hitAny.collider.name} layer={hitAny.collider.gameObject.layer}");
      else
        Debug.Log("HIT(any): NONE");

      // 3) Твой целевой рейкаст
      if (!Physics.Raycast(ray, out var hit, _raycastMaxDistance, _groundMask, QueryTriggerInteraction.Collide))
      {
        Debug.Log("HIT(groundMask): NONE");
        return;
      }

      Debug.Log($"HIT(groundMask): {hit.collider.name} @ {hit.point}");

      Debug.Log(hit.collider.gameObject.name);
      var world = systems.GetWorld();
      var filter = world.Filter<SelectedTag>().Inc<TransformRef>().Inc<MoveStatsComponent>().End();
      var movePool = world.GetPool<MoveToComponent>();

      foreach (var e in filter)
      {
        // выдать / заменить приказ MoveTo
        ref var order = ref (movePool.Has(e) ? ref movePool.Get(e) : ref movePool.Add(e));
        order.Value = hit.point;
      }
    }
  }
}