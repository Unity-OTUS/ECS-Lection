using Leopotam.EcsLite;

namespace Code.LeoECS.Services
{
  public static class PoolExtensions 
  {
    public static ref T GetOrAdd<T>(this EcsPool<T> p, int e) where T: struct =>
      ref (p.Has(e) ? ref p.Get(e) : ref p.Add(e));
  }
}