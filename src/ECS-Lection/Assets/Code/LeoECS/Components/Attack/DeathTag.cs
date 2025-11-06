namespace Code.LeoECS.Components.Attack
{
  // Маркер смерти + data для анимации/удаления
  public struct DeathTag {
    public string AnimTrigger;   // "Die"
    public float DestroyDelay;   // через сколько секунд удалять (если 0 — можно ждать animation event)
  }
}