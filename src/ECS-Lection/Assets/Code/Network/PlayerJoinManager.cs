using System.Collections.Generic;
using Code.Network.Client;
using Fusion;
using UnityEngine;

namespace Code.Network
{
  public class PlayerJoinManager : SimulationBehaviour, IPlayerJoined, IPlayerLeft
  {
    [SerializeField]
    private NetworkPrefabRef _playerPrefab;

    private readonly Dictionary<PlayerRef, NetworkObject> _players = new Dictionary<PlayerRef, NetworkObject>();

    private OwnerId _nextOwnerId = OwnerId.Player1;
    private int _nextPlayerIndex = 0;

    void IPlayerJoined.PlayerJoined(PlayerRef player)
    {
      if (!Runner.IsServer) 
        return;

      // 1) выдаём OwnerId и индекс
      OwnerId ownerId = _nextOwnerId;
      _nextOwnerId++;

      int playerIndex = _nextPlayerIndex++;
      Color32 color = GetColorForPlayerIndex(playerIndex); // можешь сделать свой метод / убрать

      // 2) спавним профиль
      NetworkObject playerObject = Runner.Spawn(_playerPrefab, Vector3.zero, Quaternion.identity, player);
      _players.Add(player, playerObject);

      var profile = playerObject.GetComponent<PlayerNetProfile>();
      profile.Init(ownerId, playerIndex, color);

      // 3) канонично связать PlayerRef с объектом
      Runner.SetPlayerObject(player, playerObject);
    }

    void IPlayerLeft.PlayerLeft(PlayerRef player)
    {
      if (!Runner.IsServer) 
        return;

      if (_players.Remove(player, out NetworkObject playerObject))
        Runner.Despawn(playerObject);
    }

    private Color32 GetColorForPlayerIndex(int index)
    {
      // Простой пример, можешь заменить своей логикой
      switch (index)
      {
        case 0: return new Color32(255, 0, 0, 255);
        case 1: return new Color32(0, 255, 0, 255);
        case 2: return new Color32(0, 0, 255, 255);
        default: return new Color32(255, 255, 255, 255);
      }
    }
  }
}