namespace Code.LeoECS.Components.Move
{
  public struct DamageEvent {
    public int TargetEntity;   // entity id цели (или EcsPackedEntity если нужно безопасно)
    public float Amount;
    public int SourceEntity;   // кто нанес (опционально)
  }
}