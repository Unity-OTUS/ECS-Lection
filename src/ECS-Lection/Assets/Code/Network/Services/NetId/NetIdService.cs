using System;
using System.Collections.Generic;

namespace Code.Network.Services.NetId
{
  public class NetIdService : INetIdService
  {
    private readonly Stack<int> _freeIds;
    private readonly bool[] _used;

    public int Capacity => _used.Length;

    public NetIdService(int capacity)
    {
      if (capacity <= 0)
        throw new ArgumentOutOfRangeException(nameof(capacity));

      _used = new bool[capacity];
      _freeIds = new Stack<int>(capacity);

      // Заполняем пул: 0..capacity-1
      // Можно в любом порядке, пусть будет от последнего к нулю.
      for (int i = capacity - 1; i >= 0; i--)
      {
        _freeIds.Push(i);
      }
    }

    /// <summary>
    /// Пытается выдать свободный netId.
    /// Возвращает true, если удалось, иначе false (пул забит).
    /// </summary>
    public bool TryGetId(out int netId)
    {
      if (_freeIds.Count == 0)
      {
        netId = -1;
        return false;
      }

      netId = _freeIds.Pop();
      _used[netId] = true;
      return true;
    }

    /// <summary>
    /// Освобождает ранее выданный netId.
    /// Если id некорректен или уже свободен — тихо игнорируем.
    /// </summary>
    public void DelId(int netId)
    {
      if (netId < 0 || netId >= Capacity)
        return;

      if (!_used[netId])
        return;

      _used[netId] = false;
      _freeIds.Push(netId);
    }

    /// <summary>
    /// Проверка, занят ли id.
    /// </summary>
    public bool IsUsed(int netId)
    {
      if (netId < 0 || netId >= Capacity)
        return false;

      return _used[netId];
    }

    /// <summary>
    /// Полный сброс пула в исходное состояние.
    /// </summary>
    public void Reset()
    {
      _freeIds.Clear();
      for (int i = _used.Length - 1; i >= 0; i--)
      {
        _used[i] = false;
        _freeIds.Push(i);
      }
    }
  }

}