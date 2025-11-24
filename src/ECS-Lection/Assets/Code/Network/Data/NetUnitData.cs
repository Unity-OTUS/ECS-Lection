using Fusion;
using UnityEngine;

namespace Code.Network.Data
{
  public class NetUnitData : INetworkStruct
  {
    public int isAlive;       // 0 / 1
    public int ownerPlayerId; // кто владелец

    // позиция
    public float posX;
    public float posY;
    public float posZ;

    // цель движения
    public float targetX;
    public float targetY;
    public float targetZ;

    // скорость
    public float moveSpeed;
    
    // Удобный хелпер (не обязателен, просто для читаемости)
    public Vector3 Position
    {
      get => new Vector3(posX, posY, posZ);
      set
      {
        posX = value.x;
        posY = value.y;
        posZ = value.z;
      }
    }

    public Vector3 Target
    {
      get => new Vector3(targetX, targetY, targetZ);
      set
      {
        targetX = value.x;
        targetY = value.y;
        targetZ = value.z;
      }
    }
  }
}