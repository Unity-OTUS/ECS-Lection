using Code._Core;
using Code.Network.Client;
using Code.Network.Leo.Components;
using Code.Network.Services.NetId;
using Code.Network.Services.Starter;
using Fusion;
using Leopotam.EcsLite;
using UnityEngine;

namespace Code.Network.Server.Units
{
  public class ServerUnitSpawnSystem : IEcsRunSystem
  {
    private readonly INetIdService _netIds;
    private readonly GameStateDataNetwork _netData;
    private readonly NetworkRunner _runner;

    public ServerUnitSpawnSystem(INetIdService netIds, GameStateDataNetwork netData, NetworkRunner runner)
    {
      _netIds = netIds;
      _netData = netData;
      _runner = runner;
    }

    public void Run(IEcsSystems systems)
    {
      // только на сервере
      if (!_runner.IsServer)
        return;

      var world = systems.GetWorld();
      var filter = world.Filter<SpawnUnitEvent>().End();
      var pool = world.GetPool<SpawnUnitEvent>();

      foreach (var entity in filter)
      {
        ref var evt = ref pool.Get(entity);
        SpawnKnight(evt.OwnerId);

        world.DelEntity(entity);
      }
    }

    private void SpawnKnight(OwnerId owner)
    {
      if (!_netIds.TryGetId(out int netId))
      {
        Debug.LogWarning("[ServerSpawnKnightSystem] No free netId");
        return;
      }

      // Простейшая позиция для примера
      Vector3 position = new Vector3(Random.Range(-5f, 5f), 0, Random.Range(-5f, 5f));

      // Dynamic
      var dyn = _netData.UnitsDynamic[netId];
      dyn.Alive = true;
      dyn.Hp = 100f; // можно взять из конфига
      dyn.Position = position;
      dyn.Yaw = 0f;
      _netData.UnitsDynamic.Set(netId, dyn);

      // Flags
      var flags = _netData.UnitsFlags[netId];
      flags.Spawned = true;
      flags.OwnerId = owner;
      flags.UnitId = UnitId.Knight;
      _netData.UnitsFlags.Set(netId, flags);

      Debug.Log($"[ServerSpawnKnightSystem] Spawn Knight netId={netId} owner={owner}");
    }
  }
}