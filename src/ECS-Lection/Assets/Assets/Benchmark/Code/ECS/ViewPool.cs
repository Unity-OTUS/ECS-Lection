using System.Collections.Generic;
using UnityEngine;

namespace Assets.Benchmark.Code.ECS
{
  public class ViewPool : MonoBehaviour
  {
    [SerializeField] private GameObject viewPrefab;
    [SerializeField] private int prewarm = 10000;

    private readonly Queue<Transform> _pool = new();
    private Transform _root;

    void Awake()
    {
      // _root = new GameObject("ViewsRoot").transform;
      // for (int i = 0; i < prewarm; i++)
      // {
      //   var go = Instantiate(viewPrefab, _root);
      //   go.SetActive(false);
      //   _pool.Enqueue(go.transform);
      // }
    }

    public Transform Rent()
    {
      var t = _pool.Count > 0 ? _pool.Dequeue() : Instantiate(viewPrefab, _root).transform;
      t.gameObject.SetActive(true);
      return t;
    }

    public void Return(Transform t)
    {
      t.gameObject.SetActive(false);
      t.SetParent(_root, false);
      _pool.Enqueue(t);
    }
  }
}