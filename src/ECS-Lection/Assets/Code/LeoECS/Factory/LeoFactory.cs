using Code.Network.Services.NetId;

namespace Code.LeoECS.Factory
{
  public class LeoFactory : ILeoFactory
  {
    private readonly INetIdService _netIds;

    public LeoFactory(INetIdService netIds)
    {
      _netIds = netIds;
    }   
  }
}