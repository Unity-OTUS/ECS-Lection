// пример: отдельная ECS-система

using Code.LeoECS.Components._Common;
using Code.Network.Leo.Components;
using Code.Network.Services.Starter;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.Network.Client.Move
{
  public class UnitTransformSyncSystem : IEcsRunSystem
  {
    readonly EcsFilterInject<Inc<NetUnitLink, TransformRef>> _units;

    private readonly GameStateDataNetwork _netData;

    public UnitTransformSyncSystem(GameStateDataNetwork netData)
    {
      _netData = netData;
    }

    public void Run(IEcsSystems systems)
    {
      if (_netData == null)
        return;

      foreach (var entity in _units.Value)
      {
        ref var link = ref _units.Pools.Inc1.Get(entity);
        ref var tr   = ref _units.Pools.Inc2.Get(entity);

        var dyn = _netData.UnitsDynamic[link.Value];

        tr.Value.position = dyn.Position;
        tr.Value.rotation = Quaternion.Euler(0, dyn.Yaw, 0);
      }
    }
  }
}