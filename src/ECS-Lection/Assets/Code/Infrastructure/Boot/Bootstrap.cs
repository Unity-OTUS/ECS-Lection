using Code.Infrastructure._Common;
using Code.Infrastructure._ServiceLocator;
using UnityEngine;

namespace Code.Infrastructure.Boot
{
  [DefaultExecutionOrder(-10000)]
  public class Bootstrap : MonoBehaviour
  {
    [Tooltip("Логировать в консоль регистрацию сервисов")]
    public bool verboseLogs = true;

    private static bool _initialized;

    private void Awake()
    {
      if (_initialized)
      {
        if (verboseLogs) Debug.Log("[Bootstrap] Already initialized — destroying duplicate.");
        Destroy(gameObject);
        return;
      }

      _initialized = true;

      // Живём между сценами всегда
      DontDestroyOnLoad(gameObject);

      // и дочерние объекты с сервисами тоже
      foreach (Transform child in transform)
        DontDestroyOnLoad(child.gameObject);

      RegisterServices();
    }

    private void RegisterServices()
    {
      // только на включённых объектах (includeInactive = false)
      var services = GetComponentsInChildren<MonoBehaviour>(false);

      int registered = 0;
      foreach (var service in services)
      {
        if (service == null || service == this) continue;

        if (service is IService)
        {
          Debug.Log("[Bootstrap] Registering service " + service.name);
          ServiceLocator.Register(service.GetType(), service);

          if (verboseLogs)
            Debug.Log($"[Bootstrap] Registered -> {service.GetType().Name} ({service.gameObject.name})");
          registered++;
        }
      }

      if (verboseLogs) Debug.Log($"[Bootstrap] Done. Services registered: {registered}");
    }
  }
}