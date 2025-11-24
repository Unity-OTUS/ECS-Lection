using Code._Core;
using Code.Network.Client;
using Fusion;
using UnityEngine;

namespace Code.Network.Leo.Components
{
  public struct UnitDynamicState : INetworkStruct
  {
    public bool Alive;
    public float Hp;
    public Vector3 Position;
    public float Yaw;
  }

  public struct UnitFlagsState : INetworkStruct
  {
    public bool Spawned;
    public OwnerId OwnerId;
    public UnitId UnitId;
  }

  public struct BuildingDynamicState: INetworkStruct
  {
    public bool Alive;
    public float Hp;
  }

  public struct BuildingFlagsState : INetworkStruct
  {
    public bool Placed;
  }
}