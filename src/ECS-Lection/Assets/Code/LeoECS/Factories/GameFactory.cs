using Code._Core;
using Code.Gameplay.Features.Units.Behaviours;
using Code.Infrastructure._Common;
using Code.Infrastructure._ServiceLocator;
using Code.Infrastructure.Services.Config;
using Code.Infrastructure.Services.Config.Configs;
using Code.LeoECS.Components;
using Code.LeoECS.Components._Common;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Entities;
using UnityEngine;

namespace Code.LeoECS.Factories
{
  public class GameFactory : MonoBehaviour, IService
  {
    private ConfigDataService configs;

    private void Awake()
    {
      configs = ServiceLocator.Resolve<ConfigDataService>();
    }

    public void CreateKnight(OwnerId owner)
    {
      UnitConfigData data = configs.GetUnitData(UnitId.Knight);
      GameObject gameObject = Instantiate(data.Prefab, new Vector3(0, 0, 0), Quaternion.identity);

      EcsWorld world = EcsStartup.World;
      int newEntity = world.NewEntity();
      gameObject.GetComponent<Entity>().Initialize(newEntity, world);
      world.GetPool<OwnerComponent>().Add(newEntity) = new OwnerComponent { Value = owner };
      
      UnitFacade unit = gameObject.GetComponent<UnitFacade>();
      unit.SetOwner(OwnerId.Player);
    }

    public void CreateEnemyKnight()
    {
      UnitConfigData data = configs.GetUnitData(UnitId.Knight);
      GameObject gameObject = Instantiate(data.Prefab, new Vector3(0, 0, 10), Quaternion.identity);
      
      EcsWorld world = EcsStartup.World;
      int newEntity = world.NewEntity();
      gameObject.GetComponent<Entity>().Initialize(newEntity, world);
      world.GetPool<OwnerComponent>().Add(newEntity) = new OwnerComponent { Value = OwnerId.Enemy };
      
      UnitFacade unit = gameObject.GetComponent<UnitFacade>();
      unit.SetOwner(OwnerId.Enemy);
      unit.UnitAnimator.EnemyVisual();
    }
  }
}