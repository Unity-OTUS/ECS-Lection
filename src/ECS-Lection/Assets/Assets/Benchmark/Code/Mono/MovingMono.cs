using UnityEngine;

public class MovingMono : MonoBehaviour
{
  public Vector3 Velocity;
  public float Speed = 5f;
  public float RotationSpeed = 180f; // скорость поворота (град/сек)
  public float ChangeDirInterval = 2f; // как часто менять направление
  public Transform View;

  private float timer;

  void Start()
  {
    PickRandomDirection();
    // Можно рандомизировать стартовый таймер, чтобы не все меняли направление одновременно
    timer = Random.Range(0f, ChangeDirInterval);
  }

  void Update()
  {
    timer += Time.deltaTime;
    if (timer >= ChangeDirInterval)
    {
      timer = 0f;
      PickRandomDirection();
    }

    // движение
    transform.position += Velocity * Speed * Time.deltaTime;

    // плавный поворот к направлению движения
    if (Velocity != Vector3.zero)
    {
      var targetRot = Quaternion.LookRotation(Velocity);
      transform.rotation = Quaternion.RotateTowards(
        transform.rotation,
        targetRot,
        RotationSpeed * Time.deltaTime
      );
    }

    // синхроним view (mesh)
    if (View != null)
    {
      View.position = transform.position;
      View.rotation = transform.rotation;
    }
  }

  void PickRandomDirection()
  {
    Velocity = Random.insideUnitSphere.normalized;
  }
}