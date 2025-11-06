using UnityEngine;

namespace Code.Gameplay.Features.Units.Behaviours
{
  public class UnitAnimator : MonoBehaviour
  {
    [SerializeField] private Animator _animator;
    [SerializeField] private SkinnedMeshRenderer _mesh;

    public void EnemyVisual()
    {
      _mesh.material.SetColor("_BaseColor", Color.softRed);
    }

    public void Move(bool value)
    {
      _animator.SetBool("IsMove", value);
    }

    public void Charge()
    {
      
    }

    public void Attack()
    {
      _animator.SetTrigger("Attack");
    }

    public void Die()
    {
    }
  }
}