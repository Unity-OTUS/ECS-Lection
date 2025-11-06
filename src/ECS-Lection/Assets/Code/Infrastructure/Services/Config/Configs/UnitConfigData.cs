using Code._Core;
using UnityEngine;

namespace Code.Infrastructure.Services.Config.Configs
{
  [CreateAssetMenu (fileName = "UnitData", menuName = "Configs/UnitData")]
  public class UnitConfigData : ScriptableObject
  {
    public UnitId UnitId;
    public GameObject Prefab;
    public int Health;
    public float Speed;
  }
}