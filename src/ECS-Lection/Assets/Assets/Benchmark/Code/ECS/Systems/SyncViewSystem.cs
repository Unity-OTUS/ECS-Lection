using Assets.Benchmark.Code.ECS.Components;
using Leopotam.EcsLite;

namespace Assets.Benchmark.Code.ECS.Systems
{
  public class SyncViewSystem : IEcsRunSystem
  {
    public void Run(IEcsSystems systems)
    {
      var world = systems.GetWorld();
      var filter = world.Filter<Position>().Inc<ViewRef>().End();

      var posPool  = world.GetPool<Position>();
      var viewPool = world.GetPool<ViewRef>();
      var rotPool  = world.GetPool<Rotation>(); // если ты его используешь где-то

      foreach (var e in filter)
      {
        ref var view = ref viewPool.Get(e);
        if (view.Transform == null) continue;

        var p = posPool.Get(e).Value;

        if (rotPool.Has(e))
        {
          var r = rotPool.Get(e).Value;
          view.Transform.SetPositionAndRotation(p, r);
        }
        else
        {
          view.Transform.position = p;
        }
      }
    }
  }
}