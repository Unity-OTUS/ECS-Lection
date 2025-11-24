using Code._Core;
using Code.Gameplay.Features.Units.Behaviours;
using Code.Infrastructure._Common;
using Code.Infrastructure._ServiceLocator;
using Code.Infrastructure.Services.Config;
using Code.Infrastructure.Services.Config.Configs;
using Code.LeoECS;
using Code.LeoECS.Components._Common;
using Code.Network;
using Code.Network.Client;
using Code.Network.Leo.Components;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Entities;
using UnityEngine;

namespace Code.Gameplay.Factories
{
  public class GameFactory : IGameFactory
  {
    private readonly IConfigDataService _configs;

    public GameFactory(IConfigDataService configs)
    {
      _configs = configs;
    }

    public int CreateKnight(int netId, OwnerId owner, Vector3 position)
    {
      UnitConfigData data = _configs.GetUnitData(UnitId.Knight);
      GameObject gameObject = Object.Instantiate(data.Prefab, position, Quaternion.identity);

      EcsWorld world = EcsNetStartup.World;
      int entity = world.NewEntity();

      gameObject.GetComponent<Entity>().Initialize(entity, world);

      world.GetPool<OwnerTag>().Add(entity) = new OwnerTag { Value = owner };
      world.GetPool<NetUnitLink>().Add(entity) = new NetUnitLink { Value = netId };

      UnitFacade unit = gameObject.GetComponent<UnitFacade>();
      unit.SetOwner(owner);

      return entity;
    }

  }
}