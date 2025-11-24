namespace Code.Network.Services.NetId
{
  public interface INetIdService
  {
    int Capacity { get; }

    /// <summary>
    /// Пытается выдать свободный netId.
    /// Возвращает true, если удалось, иначе false (пул забит).
    /// </summary>
    bool TryGetId(out int netId);

    /// <summary>
    /// Освобождает ранее выданный netId.
    /// Если id некорректен или уже свободен — тихо игнорируем.
    /// </summary>
    void DelId(int netId);

    /// <summary>
    /// Проверка, занят ли id.
    /// </summary>
    bool IsUsed(int netId);

    /// <summary>
    /// Полный сброс пула в исходное состояние.
    /// </summary>
    void Reset();
  }
}