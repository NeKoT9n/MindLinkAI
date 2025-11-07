using Assets.MindLinkAI.Scripts.Scenes.Game.Services;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Audio;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Emotion;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Enemy;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Enemy.Spawner;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.GameState;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Timer;
using Zenject;

namespace Assets.MindLinkAI.Scripts.Scenes.Game._Startup
{
    public class ServiceInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<InputService>().AsSingle();
            Container.Bind<GameStateService>().AsSingle();
            Container.Bind<EmotionService>().AsSingle();
            Container.Bind<IAudioService>().To<AudioService>().AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerService>().AsSingle();

            Container.Bind<IEnemySpawner>().To<EnemySpawner>().AsSingle();
            Container.Bind<ITimerService>().To<TimerService>().AsSingle();
        }
    }
}
