using System;

namespace Leopotam.EcsLite.Gateways
{
  public interface IGateway : IDisposable
  {
    void IDisposable.Dispose() { }
  }
}