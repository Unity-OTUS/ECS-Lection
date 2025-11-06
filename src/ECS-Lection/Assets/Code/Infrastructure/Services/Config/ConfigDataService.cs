using System;
using System.Collections.Generic;
using System.Linq;
using Code._Core;
using Code.Infrastructure._Common;
using Code.Infrastructure.Services.Config.Configs;
using UnityEngine;

namespace Code.Infrastructure.Services.Config
{
  [DefaultExecutionOrder(-9999)]
  public class ConfigDataService : MonoBehaviour, IService
  {
    private Dictionary<UnitId, UnitConfigData> _unitConfigs = new Dictionary<UnitId, UnitConfigData>();

    public void Awake()
    {
      _unitConfigs = Resources.LoadAll<UnitConfigData>("Configs/Units")
        .ToDictionary(x => x.UnitId, x => x);
    }

    public UnitConfigData GetUnitData(UnitId unitId) =>
      _unitConfigs.TryGetValue(unitId, out var data)
        ? data
        : null;
  }
}