using Code.Network.Data;
using Code.Network.Leo.Components;
using Fusion;

namespace Code.Network.Services.Starter
{
  public class GameStateDataNetwork : NetworkBehaviour
  {
    private const int MaxUnits = 512;
    public const int MaxBuildings = 128;

    // ===== UNITS =====
    [Networked, Capacity(MaxUnits)]
    public NetworkArray<UnitDynamicState> UnitsDynamic { get; }

    [Networked, Capacity(MaxUnits)]
    public NetworkArray<UnitFlagsState> UnitsFlags { get; }

    // ===== BUILDINGS =====
    [Networked, Capacity(MaxBuildings)]
    public NetworkArray<BuildingDynamicState> BuildingsDynamic { get; }

    [Networked, Capacity(MaxBuildings)]
    public NetworkArray<BuildingFlagsState> BuildingsFlags { get; }
    
    public int GetMaxUnits => MaxUnits;
    public float GetDeltaTime() => Runner.DeltaTime;
    
  }
}