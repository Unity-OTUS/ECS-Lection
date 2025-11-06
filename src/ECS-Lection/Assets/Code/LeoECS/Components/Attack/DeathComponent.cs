namespace Code.LeoECS.Components.Move
{
  // Маркер смерти + data для анимации/удаления
  public struct DeathComponent {
    public string AnimTrigger;   // "Die"
    public float DestroyDelay;   // через сколько секунд удалять (если 0 — можно ждать animation event)
  }
}