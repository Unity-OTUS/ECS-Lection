using Code.LeoECS.Components.Move;
using Code.Network.Leo.Components;
using Fusion;
using Leopotam.EcsLite;
using UnityEngine;

namespace Code.Network.Client
{
  // Если у тебя уже есть такой enum — удали этот и используй свой

  /// <summary>
  /// Сетевой профиль игрока.
  /// Висит на _playerPrefab, который спавнится в PlayerJoinManager.
  /// </summary>
  public class PlayerNetProfile : NetworkBehaviour
  {
    [Networked]
    public OwnerId OwnerId { get; private set; }

    /// <summary>
    /// Порядковый индекс слота (0,1,2...) – если нужен.
    /// </summary>
    [Networked]
    public int PlayerIndex { get; private set; }

    /// <summary>
    /// Цвет игрока – по желанию, можешь убрать.
    /// </summary>
    [Networked]
    public Color32 PlayerColor { get; private set; }

    /// <summary>
    /// Локальный профиль (для этого клиента).
    /// </summary>
    public static PlayerNetProfile Local { get; private set; }

    public bool IsLocal => Object != null && Object.HasInputAuthority;

    /// <summary>
    /// Инициализация профиля. Вызывать ТОЛЬКО на сервере сразу после Spawn.
    /// </summary>
    public void Init(OwnerId ownerId, int playerIndex, Color32 playerColor)
    {
      if (!Runner.IsServer)
      {
        Debug.LogWarning("[PlayerNetProfile] Init called not on server");
        return;
      }

      OwnerId = ownerId;
      PlayerIndex = playerIndex;
      PlayerColor = playerColor;
    }

    public override void Spawned()
    {
      if (IsLocal)
      {
        Local = this;
        Debug.Log($"[PlayerNetProfile] Local player spawned. OwnerId={OwnerId}, index={PlayerIndex}");
      }
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
      if (Local == this)
        Local = null;
    }

    /// <summary>
    /// Утилита: получить OwnerId по PlayerRef (удобно на сервере).
    /// </summary>
    public static OwnerId GetOwnerIdForPlayer(NetworkRunner runner, PlayerRef player)
    {
      var obj = runner.GetPlayerObject(player);
      if (!obj)
        return OwnerId.None;

      var profile = obj.GetComponent<PlayerNetProfile>();
      return profile != null ? profile.OwnerId : OwnerId.None;
    }
    
    private const int MaxCommandUnits = 64;

    [Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]
    public void RpcMoveUnits(Vector3 target, int[] unitNetIds, int count)
    {
      // выполняется на сервере
      var world = EcsNetStartup.World;
      if (world == null)
        return;

      var netLinkPool = world.GetPool<NetUnitLink>();
      var moveToPool  = world.GetPool<MoveToComponent>();

      // OwnerId профиля = владелец, от имени которого пришла команда
      OwnerId owner = OwnerId;

      // проходим по всем переданным netId
      for (int i = 0; i < count && i < unitNetIds.Length; i++)
      {
        int netId = unitNetIds[i];
        if (netId < 0)
          continue;

        // 1) проверка: юнит реально наш?
        var flags = EcsNetStartup.NetData.UnitsFlags[netId]; // или передай netData в другую систему
        if (!flags.Spawned || flags.OwnerId != owner)
          continue; // чужой / не существует → игнор

        // 2) находим ECS-entity с этим netId
        // через фильтр по NetUnitLink
        var filter = world.Filter<NetUnitLink>().End();
        foreach (var entity in filter)
        {
          ref var link = ref netLinkPool.Get(entity);
          if (link.Value != netId)
            continue;

          // выдаём / обновляем приказ MoveTo
          ref var moveTo = ref (moveToPool.Has(entity)
            ? ref moveToPool.Get(entity)
            : ref moveToPool.Add(entity));

          moveTo.Value = target;
        }
      }
    }
    
    [Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]
    public void RpcRequestSpawnUnit()
    {
      // Этот код выполняется только на StateAuthority (сервер)
      EcsWorld world = EcsNetStartup.World;
      if (world == null)
      {
        Debug.LogWarning("[PlayerNetProfile] No ECS world for spawn");
        return;
      }

      int entity = world.NewEntity();
      var pool = world.GetPool<SpawnUnitEvent>();

      ref var evt = ref pool.Add(entity);
      evt.OwnerId = OwnerId; // Владелец юнита = владелец игрока
    }
  }
}
