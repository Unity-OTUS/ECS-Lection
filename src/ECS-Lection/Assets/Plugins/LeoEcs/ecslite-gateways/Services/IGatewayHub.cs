namespace Leopotam.EcsLite.Gateways
{
  public interface IGatewayHub
  {
    T Get<T>() where T : class, IGateway;
    bool TryGet<T>(out T gateway) where T : class, IGateway;
    void Cleanup();
    void Register<T>(T gateway) where T : class, IGateway;
  }
}