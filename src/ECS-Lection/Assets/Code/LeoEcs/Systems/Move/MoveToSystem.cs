using Code.LeoEcs.Components._Common;
using Code.LeoEcs.Components.Move;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.LeoEcs.Systems.Move
{
  public class MoveToSystem : IEcsRunSystem
  {
    private EcsFilterInject<Inc<MoveToComponent, TransformObertka, MoveStatsComponent>> _moveUnits;
    
    private EcsPoolInject<MoveToComponent> _moveToPool;
    private EcsPoolInject<TransformObertka> _transformPool;
    private EcsPoolInject<MoveStatsComponent> _moveStatsPool;
    
    public void Run(IEcsSystems systems)
    {
      float dTime = Time.deltaTime;

      foreach (int entity in _moveUnits.Value)
      {
        ref var transfromRef = ref _transformPool.Value.Get(entity);
        ref var stats = ref _moveStatsPool.Value.Get(entity);
        ref var moveTo = ref _moveToPool.Value.Get(entity);
        
        var transform = transfromRef.Value;
        Vector3 pos = transform.position;
        
        Vector3 target = moveTo.Value;
        Vector3 flatTarget = new Vector3(target.x, 0, target.z);
        
        Vector3 to = flatTarget - pos;
        float dist = to.magnitude;

        if (dist <= stats.StopDistance)
        {
          _moveToPool.Value.Del(entity);
          return;
        }

        Vector3 dir = dist > 0 ? to / dist : Vector3.zero;

        if (dir.sqrMagnitude > 0.0001f)
        {
          var lookRot = Quaternion.LookRotation(new Vector3(dir.x, 0, dir.z), Vector3.up);
          transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRot, stats.RotateSpeed * dTime);
        }
        
        float step = stats.MoveSpeed * dTime;
        Vector3 nextPos = Vector3.MoveTowards(pos, flatTarget, step);
        transform.position = nextPos;
      }
    }
  }
}