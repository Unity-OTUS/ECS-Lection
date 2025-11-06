using Code.LeoECS.Components._Common;
using Code.LeoECS.Components.Move;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace Code.LeoECS.Systems
{
  public sealed class DamageSystem : IEcsRunSystem {
    // перебираем все event-entities, у которых есть DamageEvent
    readonly EcsFilterInject<Inc<DamageEvent>> _events = default;

    readonly EcsPoolInject<DamageEvent> _evPool = default;
    readonly EcsPoolInject<HealthComponent> _hpPool = default;
    readonly EcsPoolInject<DeathComponent> _deathPool = default;
    readonly EcsPoolInject<TransformRef> _trPool = default;

    public void Run(IEcsSystems systems) {
      var world = systems.GetWorld();

      foreach (var evEntity in _events.Value) {
        ref var de = ref _evPool.Value.Get(evEntity);
        int target = de.TargetEntity;
        float dmg = de.Amount;

        if (_hpPool.Value.Has(target)) {
          ref var hp = ref _hpPool.Value.Get(target);
          hp.Value -= dmg;
          if (hp.Value <= 0f) {
            // ставим компонент смерти (если ещё не поставлен)
            if (!_deathPool.Value.Has(target)) {
              ref var death = ref _deathPool.Value.Add(target);
              death.AnimTrigger = "Die";
              // либо укажи разумную задержку (длительность клипа),
              // либо 0 и используй AnimationEvent для вызова удаления.
              death.DestroyDelay = 1.2f;
            }
          }
        }

        // удаляем event-entity (чтобы не обрабатывать снова)
        _evPool.Value.Del(evEntity);
        world.DelEntity(evEntity); // можно и так — гарантированно удалим событие
      }
    }
  }
}