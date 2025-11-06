using System;

namespace Leopotam.EcsLite.Gateways
{
  public readonly struct GatewayKey : IEquatable<GatewayKey>
  {
    public readonly Type Type;

    public GatewayKey(Type type)
    {
      Type = type ?? throw new ArgumentNullException(nameof(type));
    }

    public bool Equals(GatewayKey other) =>
      Type == other.Type;

    public override bool Equals(object obj) =>
      obj is GatewayKey k && Equals(k);

    public override int GetHashCode() =>
      Type.GetHashCode();

    public override string ToString() =>
      Type.Name;
  }
}