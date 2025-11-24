using Code.Network;
using Code.Network.Client;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Code.Gameplay.UI.Panels.Unit
{
  public class UnitPanel : MonoBehaviour
  {
    [SerializeField] private Button _knightButton;

    private void Awake()
    {
      _knightButton.onClick.AddListener(OnKnightClicked);
    }

    private void OnKnightClicked()
    {
      var profile = PlayerNetProfile.Local;
      if (profile == null)
      {
        Debug.LogWarning("[UnitPanel] No local PlayerNetProfile yet");
        return;
      }

      profile.RpcRequestSpawnUnit();
    }
  }
}