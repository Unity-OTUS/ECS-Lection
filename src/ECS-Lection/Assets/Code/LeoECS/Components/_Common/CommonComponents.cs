using Code.Gameplay.Features.Units.Behaviours;
using Code.Network.Client;
using UnityEngine;

namespace Code.LeoECS.Components._Common
{
  public struct TransformRef { public Transform Value; }
  public struct RigidbodyRef { public Rigidbody Value; }
  public struct UnitFacadeRef { public UnitFacade Value; }
  public struct SelectedTag { }
  public struct OwnerTag { public OwnerId Value; }
  public struct HealthComponent { public float Value; }
}