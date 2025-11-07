using System.Threading.Tasks;
using Code._Core;
using Code.LeoEcs.Components._Common;
using Code.LeoEcs.Components.Move;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.LeoEcs.Systems.Move
{
  public class InputRmbMoveOrderSystem : IEcsRunSystem
  {
    private readonly EcsFilterInject<Inc<SelectedTag, TransformObertka, MoveStatsComponent>> _selectedUnits;
    private EcsPoolInject<MoveToComponent> _moveToPool;

    private Camera _cam;
    private LayerMask _groundMask;
    private float _raycastDistance;

    public InputRmbMoveOrderSystem(
      Camera camera)
    {
      _cam = camera;
      _groundMask = LayerMask.GetMask(LayerMasks.GROUND);
      _raycastDistance = 3000;
    }
    
    public void Run(IEcsSystems systems)
    {
      if (!Input.GetMouseButtonDown(1))
        return;
      Debug.Log("Button Down");
      if (_cam == null)
        return;
      
      var ray  = _cam.ScreenPointToRay(Input.mousePosition);
   
      if (!Physics.Raycast(ray, out var hit, _raycastDistance, _groundMask))
      {
        Debug.Log(hit.transform.name);
        return;
      }

      foreach (int entity in _selectedUnits.Value)
      {
        ref var order 
          = ref _moveToPool.Value.Has(entity)
          ? ref _moveToPool.Value.Get(entity)
          : ref _moveToPool.Value.Add(entity);

        order.Value = hit.point;
      }
    }
  }
}