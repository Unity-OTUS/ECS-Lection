using Code.Gameplay.Factories;
using Code.LeoECS.Systems.Move;
using Code.Network.Client.Move;
using Code.Network.Server.Move;
using Code.Network.Server.Units;
using Code.Network.Services.NetId;
using Code.Network.Services.Starter;
using Fusion;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;
using Zenject;

namespace Code.Network
{
  public class EcsNetStartup : NetworkBehaviour
  {
    [SerializeField] private GameStateDataNetwork _netData;

    private static EcsWorld _world;
    private IEcsSystems _systems;
    private INetIdService _netIds;
    private IGameFactory _gameFactory;

    public INetIdService NetIdService => _netIds;
    public static GameStateDataNetwork NetData { get; private set; }
    public static EcsWorld World => _world;

    [Inject]
    public void Construct(INetIdService netIds,
      IGameFactory gameFactory)
    {
      _gameFactory = gameFactory;
      _netIds = netIds;
    }

    public override void Spawned()
    {
      NetData = _netData;
      _world = new EcsWorld();
      
      Debug.Log($"[ECS] Spawned on {Runner.GameMode}, world={_world != null}");

      _systems = new EcsSystems(_world)
        .Add(new InputRmbMoveOrderSystem(Camera.main))
        .Add(new UnitPresentationSystem(_netData, _gameFactory))
        .Add(new UnitTransformSyncSystem(_netData));

      if (Runner.IsServer)
      {
        _systems
          .Add(new ServerUnitSpawnSystem(_netIds, _netData, Runner))
        .Add(new ServerUnitMoveSystem(Runner, _netData));
      }
      
#if UNITY_EDITOR
      _systems.Add(new Leopotam.EcsLite.UnityEditor.EcsWorldDebugSystem());
#endif
      _systems.Inject();
      _systems.Init();
    }

    public override void FixedUpdateNetwork()
    {
      _systems?.Run();
    }

    public override void Render()
    {
      _systems?.Run();
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
      if (_systems != null)
      {
        _systems.Destroy();
        _systems = null;
      }

      _world?.Destroy();
      _world = null;
    }

  }
}