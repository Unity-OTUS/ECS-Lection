using Assets.Benchmark.Code.ECS;
using UnityEngine;

public class MonoSpawner : MonoBehaviour
{
  public int Count = 10000;
  [SerializeField] private ViewPool viewPool;

  void Start()
  {
    for (int i = 0; i < Count; i++)
    {
      var go = new GameObject("MonoObj");
      var m = go.AddComponent<MovingMono>();
      m.Velocity = Random.insideUnitSphere * 5f;
      m.RotationSpeed = Random.Range(30f, 180f);

      // выдаём View
      // var view = viewPool.Rent();
      // m.View = view;
    }
  }
}