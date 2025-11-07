using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Player.View;
using UnityEngine;
using Zenject;

namespace Assets.MindLinkAI.Scripts.Scenes.Game._Startup
{
    public class ViewInstaller : MonoInstaller
    {
        [SerializeField] private PlayerView _playerView;
        public override void InstallBindings()
        {
            Container
                .BindInterfacesTo<PlayerPresentor>()
                .AsSingle()
                .WithArguments(_playerView)
                .NonLazy();
                
        }
    }
}
