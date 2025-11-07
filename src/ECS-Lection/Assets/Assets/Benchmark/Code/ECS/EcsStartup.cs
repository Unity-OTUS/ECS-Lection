using Assets.Benchmark.Code.ECS.Components;
using Assets.Benchmark.Code.ECS.Systems;
using Leopotam.EcsLite;
using UnityEngine;

namespace Assets.Benchmark.Code.ECS
{
  public class EcsStartup : MonoBehaviour
  {
    [SerializeField] private int _count = 10000;
    [SerializeField] private ViewPool _viewPool;

    private EcsWorld _world;
    private EcsSystems _systems;

    void Start()
    {
      _world = new EcsWorld();
      _systems = new EcsSystems(_world);
      _systems
        .Add(new MoveSystem())
        .Add(new RandomDirectionSystem())
        // .Add(new SyncViewSystem())
        .Init();

      CreateEntities(_count);
    }

    void Update() => _systems?.Run();

    void OnDestroy()
    {
      _systems?.Destroy();
      _systems = null;
      _world?.Destroy();
      _world = null;
    }

    void CreateEntities(int n)
    {
      var posPool  = _world.GetPool<Position>();
      var velPool  = _world.GetPool<Velocity>();
      var timerPool= _world.GetPool<ChangeTimer>();
      var speedPool= _world.GetPool<Speed>();
      var viewPool = _world.GetPool<ViewRef>();
      // (опционально) var rotPool = _world.GetPool<Rotation>();

      for (int i = 0; i < n; i++) // <-- было _count
      {
        int e = _world.NewEntity();

        var pos = Random.insideUnitSphere * 10f;
        posPool.Add(e).Value = pos;
        velPool.Add(e).Value = Random.insideUnitSphere.normalized;
        timerPool.Add(e).Value = Random.Range(0f, 2f);
        speedPool.Add(e).Value = 5f;

        // var t = _viewPool.Rent();
        // сразу поставить стартовую позицию, чтобы было видно, что «привязалось»
        // t.position = pos;

        // viewPool.Add(e).Transform = t;

        // если хочешь работать с поворотами — добавь компонент Rotation
        // rotPool.Add(e).Value = Quaternion.identity;
      }
    }
  }
}