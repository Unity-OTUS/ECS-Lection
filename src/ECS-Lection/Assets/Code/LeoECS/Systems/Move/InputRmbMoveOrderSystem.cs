using Code._Core;
using Code.LeoECS.Components._Common;
using Code.LeoECS.Components.Move;
using Code.Network.Client;
using Code.Network.Leo.Components;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.LeoECS.Systems.Move
{
  public class InputRmbMoveOrderSystem : IEcsRunSystem
  {
    readonly EcsFilterInject<Inc<SelectedTag, NetUnitLink, MoveStatsComponent>> _selectedUnits;

    private readonly Camera _cam;
    private readonly LayerMask _groundMask;
    private readonly float _raycastMaxDistance;

    // буфер под netId
    private readonly int[] _netIdBuffer = new int[64];

    public InputRmbMoveOrderSystem(Camera cam, float raycastMaxDistance = 2000f)
    {
      _cam = cam;
      _groundMask = LayerMask.GetMask(LayerMasks.GROUND);
      _raycastMaxDistance = raycastMaxDistance;
    }

    public void Run(IEcsSystems systems)
    {
      // только на локальном игроке с InputAuthority
      var profile = PlayerNetProfile.Local;
      if (profile == null)
        return;

      if (!Input.GetMouseButtonDown(1))
        return;

      if (_cam == null)
        return;

      var ray = _cam.ScreenPointToRay(Input.mousePosition);
      if (!Physics.Raycast(ray, out var hit, _raycastMaxDistance, _groundMask, QueryTriggerInteraction.Collide))
        return;

      Vector3 target = hit.point;

      // собираем netId выделенных юнитов
      int count = 0;
      foreach (var entity in _selectedUnits.Value)
      {
        if (count >= _netIdBuffer.Length)
          break;

        ref var netId = ref _selectedUnits.Pools.Inc2.Get(entity); // NetUnitLink
        _netIdBuffer[count++] = netId.Value;
      }

      if (count == 0)
        return;

      // отправляем RPC на сервер
      profile.RpcMoveUnits(target, _netIdBuffer, count);
    }
  }
}