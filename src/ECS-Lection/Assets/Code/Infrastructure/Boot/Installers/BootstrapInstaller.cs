using Code.Gameplay.Factories;
using Code.Infrastructure.Services.Config;
using Code.Infrastructure.Services.Input;
using Code.Network.Leo.Components;
using Code.Network.Services.NetId;
using Zenject;

namespace Code.Infrastructure.Boot.Installers
{
  public class BootstrapInstaller : MonoInstaller
  {
    override public void InstallBindings()
    {
      Container.Bind<IInputService>().To<StandaloneInputService>().AsSingle();
      Container.Bind<INetIdService>().To<NetIdService>().AsSingle().WithArguments(512);
      Container.Bind<IConfigDataService>().To<ConfigDataService>().AsSingle();
      Container.Bind<IGameFactory>().To<GameFactory>().AsSingle();
    }
  }
}