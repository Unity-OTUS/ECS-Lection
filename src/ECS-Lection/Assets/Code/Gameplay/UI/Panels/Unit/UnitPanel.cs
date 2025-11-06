using System;
using Code._Core;
using Code.Gameplay.Factories;
using Code.Infrastructure._ServiceLocator;
using UnityEngine;
using UnityEngine.UI;

namespace Code.Gameplay.UI.Panels.Unit
{
  public class UnitPanel : MonoBehaviour
  {
    [SerializeField] private Button _knightButton;
    [SerializeField] private Button _knightEnemyButton;
    private GameFactory _factory;

    private void Awake()
    {
      _factory = ServiceLocator.Resolve<GameFactory>();
      _knightButton.onClick.AddListener(CreateKnight);
      _knightEnemyButton.onClick.AddListener(CreateEnemyKnight);
    }

    private void CreateKnight()
    {
      _factory.CreateKnight(OwnerId.Player);
    }

    private void CreateEnemyKnight()
    {
      _factory.CreateEnemyKnight();
    }
  }
}