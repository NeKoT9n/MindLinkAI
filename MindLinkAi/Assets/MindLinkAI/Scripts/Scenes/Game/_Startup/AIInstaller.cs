using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Clint;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI;
using Zenject;
using UnityEngine;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Context;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Data;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.Strategy;

namespace Assets.MindLinkAI.Scripts.Scenes.Game._Startup
{
    public class AIInstaller : MonoInstaller
    {
        [SerializeField] private AISettings _aiSettings;
        public override void InstallBindings()
        {
            Container.Bind<IHttpClient>().To<UnityHttpClient>().AsSingle();
            Container.Bind<AISettings>().FromInstance(_aiSettings).AsSingle();
            Container.Bind<ContextFactory>().AsSingle();
            Container.Bind<IAIServerClient>().To<PythonAIServerClient>().AsSingle();
            Container.Bind<ActionExecutor>().AsSingle();
        }
    }
}
