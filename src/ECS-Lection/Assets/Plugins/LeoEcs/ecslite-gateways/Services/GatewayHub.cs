using System.Collections.Generic;

namespace Leopotam.EcsLite.Gateways
{
  public static class GatewayHub
  {
    private static Dictionary<GatewayKey, IGateway> _gateways = new();
    
    public static void Register<T>(T gateway) where T : class, IGateway
    {
      var key = new GatewayKey(typeof(T));
      _gateways[key] = gateway;
    }

    public static T Get<T>() where T : class, IGateway
    {
      var key = new GatewayKey(typeof(T));
      if (_gateways.TryGetValue(key, out var gateway))
        return (T)gateway;

      throw new KeyNotFoundException($"Gateway {typeof(T).Name} не зарегистрирован");
    }

    public static bool TryGet<T>(out T gateway) where T : class, IGateway
    {
      var key = new GatewayKey(typeof(T));
      if (_gateways.TryGetValue(key, out var g))
      {
        gateway = (T)g;
        return true;
      }

      gateway = null;
      return false;
    }

    public static void Cleanup()
    {
      foreach (var kvp in _gateways) 
        kvp.Value.Dispose();
      
      _gateways.Clear();
    }
  }
}