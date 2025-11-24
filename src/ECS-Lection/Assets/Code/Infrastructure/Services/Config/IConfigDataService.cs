using Code._Core;
using Code.Infrastructure.Services.Config.Configs;

namespace Code.Infrastructure.Services.Config
{
  public interface IConfigDataService
  {
    UnitConfigData GetUnitData(UnitId unitId);
  }
}