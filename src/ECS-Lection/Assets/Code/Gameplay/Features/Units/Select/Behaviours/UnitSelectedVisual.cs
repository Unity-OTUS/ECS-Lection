using System;
using UnityEngine;

namespace Code.Gameplay.Features.Units.Select.Behaviours
{
  public class UnitSelectedVisual : MonoBehaviour
  {
    [SerializeField] private MeshRenderer _meshRenderer;

    private void Awake()
    {
      _meshRenderer.enabled = false;
    }

    public void UpdateVisual(bool value) => 
      _meshRenderer.enabled = value;
  }
}