using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Infrastructure._ServiceLocator
{
  public class ServiceLocator : MonoBehaviour
  {
    private static readonly Dictionary<Type, object> _map = new();

    public static void Clear() => _map.Clear();

    public static void Register<T>(T instance) where T : class
    {
      var key = typeof(T);
      _map[key] = instance; // перезаписываем; или if (_map.ContainsKey(key)) throw ...
    }

    public static void Register(Type type, object instance)
    {
      _map[type] = instance; // перезаписываем
    }

    public static T Resolve<T>() where T : class
    {
      if (!_map.TryGetValue(typeof(T), out var obj))
        throw new KeyNotFoundException($"Service '{typeof(T).FullName}' not registered.");
      return (T)obj;
    }

    public static bool TryResolve<T>(out T service) where T : class
    {
      if (_map.TryGetValue(typeof(T), out var obj))
      {
        service = (T)obj;
        return true;
      }

      service = null;
      return false;
    }
  }
}