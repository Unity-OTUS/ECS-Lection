using UnityEngine;

namespace Code.Gameplay.Features.Fps
{
  public class FpsSetup : MonoBehaviour
  {
    private void Awake()
    {
      Application.targetFrameRate = 64;
      QualitySettings.vSyncCount = 0; // важно отключить vsync, иначе фреймрейт будет игнорироваться
    }
  }
}