using Code._Core;
using Code.Gameplay.Features.Units.Behaviours;
using Code.Infrastructure._Common;
using Code.Infrastructure._ServiceLocator;
using Code.Infrastructure.Services.Config;
using Code.Infrastructure.Services.Config.Configs;
using Code.LeoEcs;
using Code.LeoEcs.Components._Common;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Entities;
using UnityEngine;

namespace Code.Gameplay.Factories
{
  public class GameFactory : MonoBehaviour, IService
  {
    private ConfigDataService configs;

    private void Awake()
    {
      configs = ServiceLocator.Resolve<ConfigDataService>();
    }

    public void CreateKnight()
    {
      UnitConfigData data = configs.GetUnitData(UnitId.Knight);
      GameObject gameObject = Instantiate(data.Prefab, new Vector3(0, 0, 0), Quaternion.identity);

      UnitFacade unit = gameObject.GetComponent<UnitFacade>();
      unit.SetOwner(OwnerId.Player);

      EcsWorld world = EcsStartup.GetWorld();
      int newEntity = world.NewEntity(); //(11)
      gameObject.GetComponent<Entity>().Initialize(newEntity, world);
      world.GetPool<OwnerTag>().Add(newEntity) = new OwnerTag { Value = OwnerId.Player };
    }

    public void CreateEnemyKnight()
    {
      UnitConfigData data = configs.GetUnitData(UnitId.Knight);
      GameObject gameObject = Instantiate(data.Prefab, new Vector3(0, 0, 10), Quaternion.identity);

      UnitFacade unit = gameObject.GetComponent<UnitFacade>();
      unit.SetOwner(OwnerId.Enemy);
      unit.UnitAnimator.EnemyVisual();
    }
  }
}