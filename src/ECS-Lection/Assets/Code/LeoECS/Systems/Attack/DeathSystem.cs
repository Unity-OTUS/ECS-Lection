using Code.Gameplay.Features.Units.Behaviours;
using Code.LeoECS.Components;
using Code.LeoECS.Components._Common;
using Code.LeoECS.Components.Attack;
using Code.LeoECS.Components.Move;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Code.LeoECS.Systems.Attack
{
  public struct DestroyAfterComponent
  {
    public float Timer;
  }

  public sealed class DeathSystem : IEcsRunSystem
  {
    // Нашли умерших (нужно хотя бы TransformRef, чтобы проиграть анимацию / удалить объект)
    readonly EcsFilterInject<Inc<DeathTag, TransformRef>> _dead;

    // Для тиков таймеров удаления
    EcsFilter _destroyFilterCached;
    bool _destroyFilterInit;

    // Пулы
    readonly EcsPoolInject<DeathTag> _deathPool;
    readonly EcsPoolInject<TransformRef> _trPool;
    readonly EcsPoolInject<MoveToComponent> _moveToPool;
    readonly EcsPoolInject<MeleeAttackComponent> _meleePool;
    readonly EcsPoolInject<DestroyAfterComponent> _destroyPool;

    public void Run(IEcsSystems systems)
    {
      var world = systems.GetWorld();
      float dt = Time.deltaTime;

      // 1) Обработка свежих смертей: анимация + выключение логики + установка таймера удаления
      foreach (var entity in _dead.Value)
      {
        ref var death = ref _deathPool.Value.Get(entity);
        var tr = _trPool.Value.Get(entity).Value;

        // выключаем игровую логику
        if (_moveToPool.Value.Has(entity)) _moveToPool.Value.Del(entity);
        if (_meleePool.Value.Has(entity)) _meleePool.Value.Del(entity);

        // анимация смерти: сначала пробуем UnitFacade, иначе Animator-триггер
        if (tr != null)
        {
          var facade = tr.GetComponent<UnitFacade>();
          if (facade != null && facade.UnitAnimator != null)
          {
            // свой аниматор-фасад
            facade.UnitAnimator.Die();
          }
        }

        // ставим таймер удаления
        if (!_destroyPool.Value.Has(entity))
        {
          ref var d = ref _destroyPool.Value.Add(entity);
          d.Timer = death.DestroyDelay > 0f ? death.DestroyDelay : 1f;
        }

        // чтобы не обрабатывать повторно на каждом кадре — снимаем DeathComponent
        _deathPool.Value.Del(entity);
      }

      // 2) Тикаем таймеры удаления и чистим сущности
      if (!_destroyFilterInit)
      {
        _destroyFilterCached = world.Filter<DestroyAfterComponent>().Inc<TransformRef>().End();
        _destroyFilterInit = true;
      }

      foreach (var e in _destroyFilterCached)
      {
        ref var d = ref _destroyPool.Value.Get(e);
        d.Timer -= dt;
        if (d.Timer <= 0f)
        {
          var tr = _trPool.Value.Get(e).Value;
          if (tr != null)
          {
            Object.Destroy(tr.gameObject);
          }

          world.DelEntity(e);
        }
      }
    }
  }
}