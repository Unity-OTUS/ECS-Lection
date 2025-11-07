using System;
using Code.LeoEcs.Systems;
using Code.LeoEcs.Systems.Move;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.LeoEcs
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
        .Add(new InputRmbMoveOrderSystem(Camera.main))
        .Add(new MoveToSystem());
    }

    private void Start()
    {
      _systems.Inject();
      _systems.Init();
    }
    
    private void Update() => 
      _systems?.Run();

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
    
    public static EcsWorld GetWorld() => 
      _world;
  }
}