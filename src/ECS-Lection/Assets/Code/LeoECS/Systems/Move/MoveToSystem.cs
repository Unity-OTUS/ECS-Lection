using Code.LeoECS.Components._Common;
using Code.LeoECS.Components.Move;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.LeoECS.Systems.Move
{
  public class MoveToSystem: IEcsRunSystem
  {
    readonly EcsFilterInject<Inc<MoveToComponent, TransformRef, MoveStatsComponent>> _filter;
    
    readonly EcsPoolInject<MoveToComponent> _moveToPool;
    readonly EcsPoolInject<TransformRef> _transformPool;
    readonly EcsPoolInject<MoveStatsComponent> _statsPool;

    public void Run(IEcsSystems systems)
    {
      float dTime = Time.deltaTime;

      // проход по фильтру
      foreach (var entity in _filter.Value)
      {
        ref var transformRef = ref _transformPool.Value.Get(entity);
        ref var stats        = ref _statsPool.Value.Get(entity);
        ref var moveTo       = ref _moveToPool.Value.Get(entity);

        var transform = transformRef.Value;
        Vector3 pos = transform.position;

        // двигаемся по плоскости XZ (Y оставляем)
        Vector3 target = moveTo.Value;
        Vector3 flatTarget = new Vector3(target.x, pos.y, target.z);

        Vector3 to = flatTarget - pos;
        float dist = to.magnitude;

        // пришли?
        if (dist <= stats.StopDistance)
        {
          _moveToPool.Value.Del(entity);
          continue;
        }

        // направление по земле
        Vector3 dir = (dist > 1e-6f) ? to / dist : Vector3.zero;

        // поворот к цели (только по Y)
        if (dir.sqrMagnitude > 0.0001f)
        {
          var lookRot = Quaternion.LookRotation(new Vector3(dir.x, 0f, dir.z), Vector3.up);
          transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRot, stats.RotateSpeed * dTime);
        }

        // движение
        float step = stats.MoveSpeed * dTime;
        Vector3 next = Vector3.MoveTowards(pos, flatTarget, step);
        transform.position = next;
      }
    }
  }
}