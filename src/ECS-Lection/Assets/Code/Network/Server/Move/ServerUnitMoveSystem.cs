using Code.LeoECS.Components._Common;     // RigidbodyRef
using Code.LeoECS.Components.Move;
using Code.Network.Leo.Components;
using Code.Network.Services.Starter;
using Fusion;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.Network.Server.Move
{
  /// <summary>
  /// Серверная система движения юнитов по приказу MoveTo.
  /// Двигает юнитов через Rigidbody и пишет результат в GameStateDataNetwork.
  /// </summary>
  public class ServerUnitMoveSystem : IEcsRunSystem
  {
    private readonly NetworkRunner _runner;
    private readonly GameStateDataNetwork _netData;

    // Юниты, которые умеют ходить и имеют Rigidbody
    readonly EcsFilterInject<Inc<NetUnitLink, MoveStatsComponent, RigidbodyRef>> _units = default;

    // Приказы движения
    readonly EcsPoolInject<MoveToComponent> _moveToPool = default;

    public ServerUnitMoveSystem(NetworkRunner runner, GameStateDataNetwork netData)
    {
      _runner  = runner;
      _netData = netData;
    }

    public void Run(IEcsSystems systems)
    {
      // Двигаем только на сервере / хосте как state authority
      if (!_runner.IsServer)
        return;

      if (_netData == null)
        return;

      float dt = _runner.DeltaTime;

      foreach (var entity in _units.Value)
      {
        // Без приказа — не трогаем Rigidbody (пусть стоит как есть)
        if (!_moveToPool.Value.Has(entity))
          continue;

        ref var moveTo = ref _moveToPool.Value.Get(entity);
        ref var stats  = ref _units.Pools.Inc2.Get(entity); // MoveStatsComponent
        ref var link   = ref _units.Pools.Inc1.Get(entity); // NetUnitLink
        ref var rbRef  = ref _units.Pools.Inc3.Get(entity); // RigidbodyRef

        int netId = link.Value;
        if (netId < 0 || netId >= _netData.GetMaxUnits)
          continue;

        var unit = _netData.UnitsDynamic[netId];
        if (!unit.Alive)
        {
          _moveToPool.Value.Del(entity);
          continue;
        }

        var rb = rbRef.Value;
        if (rb == null)
          continue;

        Vector3 current = rb.position;
        Vector3 target  = moveTo.Value;

        // Двигаемся по земле: цель на той же высоте, что и текущая позиция
        target.y = current.y;

        Vector3 toTarget = target - current;
        float distSqr = toTarget.sqrMagnitude;
        float stopDist = stats.StopDistance > 0 ? stats.StopDistance : 0.1f;
        float stopSqr = stopDist * stopDist;

        // Уже дошли?
        if (distSqr <= stopSqr)
        {
          // Снимаем приказ и глушим скорость
          _moveToPool.Value.Del(entity);
          rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
          // Обновляем стейт из фактической позиции
          unit.Position = rb.position;
          unit.Yaw      = rb.rotation.eulerAngles.y;
          _netData.UnitsDynamic.Set(netId, unit);
          continue;
        }

        // Направление в XZ
        Vector3 dir = toTarget.normalized;

        // Скорость вперёд, Y оставляем физике (гравитация и т.п.)
        Vector3 velocity = dir * stats.MoveSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;

        // Поворот по направлению движения
        float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        rb.MoveRotation(Quaternion.Euler(0f, yaw, 0f));

        // Обновляем net-state из Rigidbody
        unit.Position = rb.position;
        unit.Yaw      = yaw;
        _netData.UnitsDynamic.Set(netId, unit);
      }
    }
  }
}
