using Code.LeoECS.Components;
using Code.LeoECS.Systems;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Leopotam.EcsLite.Entities;
using UnityEngine;

namespace Code.LeoECS
{
  public class EcsStartup : MonoBehaviour
  {
    private static EcsWorld _world;
    private IEcsSystems _systems;

    private void Awake()
    {
      _world = new EcsWorld();
      _systems = new EcsSystems(_world);
      _systems
        .Add(new InputRmbIssueMoveOrderSystem(Camera.main))
        .Add(new MoveToSystem())
        .Add(new MeleeAttackSystem())
        .Add(new DamageSystem())
        .Add(new DeathSystem())

#if UNITY_EDITOR
        .Add(new Leopotam.EcsLite.UnityEditor.EcsWorldDebugSystem());
#endif
    }

    private void Start()
    {
      _systems.Inject();
      _systems.Init();
    }

    private void Update()
    {
      _systems?.Run();
    }

    private void OnDestroy()
    {
      if (_systems != null)
      {
        _systems.Destroy();
        _systems = null;
      }

      if (_world != null)
      {
        _world.Destroy();
        _world = null;
      }
    }
    
    public static EcsWorld World => _world;
  }
}