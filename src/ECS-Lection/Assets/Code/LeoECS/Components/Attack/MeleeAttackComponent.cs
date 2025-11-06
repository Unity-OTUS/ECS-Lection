namespace Code.LeoECS.Components.Attack
{
  public struct MeleeAttackComponent {
    public float Damage;           // урон за удар
    public float Range;            // радиус удара по XZ
    public float AttackInterval;   // период между ударами
    public float SearchInterval;   // как часто искать ближайшего (обычно 0.5f)
    public float searchTimer;      // runtime: таймер поиска
    public float attackTimer;      // runtime: таймер удара
  }
}