using Code.LeoECS.Components._Common;
using Code.LeoECS.Components.Move;
using Leopotam.EcsLite;
using UnityEngine;

namespace Code.LeoECS.Systems
{
  public class ExampleSystem : IEcsRunSystem
  {
    public void Run(IEcsSystems systems)
    {
      var world = systems.GetWorld();

      var f = world.Filter<MoveToComponent>()
        .Inc<TransformRef>()
        .Inc<MoveStatsComponent>()
        .End();

      var moveToPool = world.GetPool<MoveToComponent>();
      var trPool     = world.GetPool<TransformRef>();
      var statsPool  = world.GetPool<MoveStatsComponent>();

      float dt = Time.deltaTime;

      foreach (var entity in f)
      {
        ref var transformRef = ref trPool.Get(entity);
        ref var stats        = ref statsPool.Get(entity);
        ref var moveTo       = ref moveToPool.Get(entity);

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
          moveToPool.Del(entity);
          continue;
        }

        // направление по земле
        Vector3 dir = to / dist;

        // поворот к цели (только по Y)
        if (dir.sqrMagnitude > 0.0001f)
        {
          var lookRot = Quaternion.LookRotation(
            new Vector3(dir.x, 0f, dir.z),
            Vector3.up
          );
          transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            lookRot,
            stats.RotateSpeed * dt
          );
        }

        // движение
        float step = stats.MoveSpeed * dt;
        Vector3 next = Vector3.MoveTowards(pos, flatTarget, step);
        transform.position = next;
      }
    }
  }
}