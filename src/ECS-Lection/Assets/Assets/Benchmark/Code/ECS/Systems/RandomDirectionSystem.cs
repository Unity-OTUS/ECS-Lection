using Assets.Benchmark.Code.ECS.Components;
using Leopotam.EcsLite;
using UnityEngine;

namespace Assets.Benchmark.Code.ECS.Systems
{
  public class RandomDirectionSystem : IEcsRunSystem
  {
    public void Run(IEcsSystems systems)
    {
      var world = systems.GetWorld();
      var filter = world.Filter<Velocity>().Inc<ChangeTimer>().Inc<Speed>().End();

      var velPool = world.GetPool<Velocity>();
      var timerPool = world.GetPool<ChangeTimer>();
      var speedPool = world.GetPool<Speed>();

      float dt = Time.deltaTime;

      foreach (var e in filter)
      {
        ref var timer = ref timerPool.Get(e);
        timer.Value += dt;

        if (timer.Value >= 2f) // Change interval
        {
          timer.Value = 0f;

          ref var vel = ref velPool.Get(e);
          vel.Value = Random.insideUnitSphere.normalized;
        }
      }
    }
  }
}