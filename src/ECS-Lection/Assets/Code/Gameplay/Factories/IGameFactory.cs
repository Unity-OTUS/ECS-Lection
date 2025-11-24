using Code._Core;
using Code.Network.Client;
using UnityEngine;

namespace Code.Gameplay.Factories
{
  public interface IGameFactory
  {
    int CreateKnight(int netId, OwnerId owner, Vector3 position);
  }
}