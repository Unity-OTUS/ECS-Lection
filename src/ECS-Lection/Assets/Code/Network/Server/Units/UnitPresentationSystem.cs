using System.Collections.Generic;
using Code._Core;
using Code.Gameplay.Factories;
using Code.Network.Services.Starter;
using Leopotam.EcsLite;
using UnityEngine;

namespace Code.Network.Server.Units
{
  public class UnitPresentationSystem : IEcsRunSystem
  {
    private readonly GameStateDataNetwork _netData;
    private readonly IGameFactory _factory;

    // netId -> ECS entity
    private readonly Dictionary<int, int> _netIdToEntity = new Dictionary<int, int>();

    public UnitPresentationSystem(GameStateDataNetwork netData, IGameFactory factory)
    {
      _netData = netData;
      _factory = factory;
    }

    public void Run(IEcsSystems systems)
    {
      EcsWorld world = systems.GetWorld();

      for (int netId = 0; netId < _netData.GetMaxUnits; netId++)
      {
        var flags = _netData.UnitsFlags[netId];
        bool spawned = flags.Spawned;

        bool hasEntity = _netIdToEntity.TryGetValue(netId, out int entity);

        if (spawned && !hasEntity)
        {
          var dyn = _netData.UnitsDynamic[netId];

          if (flags.UnitId == UnitId.Knight)
          {
            int newEntity = _factory.CreateKnight(netId, flags.OwnerId, dyn.Position);
            _netIdToEntity[netId] = newEntity;
          }
        }
        else if (!spawned && hasEntity)
        {
          // тут по-хорошему нужно удалить GameObject и ECS-entity
          world.DelEntity(_netIdToEntity[netId]);
          _netIdToEntity.Remove(netId);
        }
      }
    }
  }
}