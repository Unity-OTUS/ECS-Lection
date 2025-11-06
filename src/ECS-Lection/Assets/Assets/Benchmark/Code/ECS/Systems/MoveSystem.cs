using Assets.Benchmark.Code.ECS.Components;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Assets.Benchmark.Code.ECS.Systems
{
  public class MoveSystem : IEcsRunSystem
  {
    public void Run(IEcsSystems systems)
    {
      var world = systems.GetWorld();
      var filter = world.Filter<Position>().Inc<Velocity>().Inc<Speed>().End();

      var posPool = world.GetPool<Position>();
      var velPool = world.GetPool<Velocity>();
      var speedPool = world.GetPool<Speed>();

      float dt = Time.deltaTime;

      foreach (var e in filter)
      {
        ref var pos = ref posPool.Get(e);
        ref var vel = ref velPool.Get(e);
        ref var speed = ref speedPool.Get(e);

        pos.Value += vel.Value * speed.Value * dt;
      }
    }
  }
}