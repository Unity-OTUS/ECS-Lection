namespace Code.LeoECS.Components.Move
{
  public struct MoveStatsComponent
  {
    public float MoveSpeed;    // м/с
    public float RotateSpeed;  // град/с
    public float StopDistance; // когда считаем, что пришли
  }
}