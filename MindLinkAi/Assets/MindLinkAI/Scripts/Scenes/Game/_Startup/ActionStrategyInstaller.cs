using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.Strategy;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions;
using Zenject;
using System.Collections.Generic;
using System;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.ActionParams;

namespace Assets.MindLinkAI.Scripts.Scenes.Game._Startup
{
    public class ActionStrategyInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindActionStrategies();
            BindActionParams();
        }

        private void BindActionStrategies()
        {
            Container.Bind<IActionStrategy>()
                 .WithId(ActionType.Interfere_SpawnEnemy)
                 .To<SpawnEnemyStrategy>()
                 .AsSingle();

            Container.Bind<IActionStrategy>()
                 .WithId(ActionType.Interfere_StartTimer)
                 .To<StartTimerStrategy>()
                 .AsSingle();

            Container.Bind<IActionStrategy>()
                 .WithId(ActionType.GiveHint)
                 .To<GiveHintStrategy>()
                 .AsSingle();

            Container.Bind<IReadOnlyDictionary<ActionType, IActionStrategy>>()
                 .FromMethod(context =>
                 {
                     return CreateStrategyMap(context);
                 })
                 .AsSingle();
        }

        private void BindActionParams()
        {
            Container.Bind<IReadOnlyDictionary<ActionType, Type>>()
                .FromInstance(new Dictionary<ActionType, Type>
                    {
                        { ActionType.Interfere_SpawnEnemy, typeof(SpawnEnemyParams) },
                        { ActionType.Interfere_StartTimer,typeof(StartTimerParams) },

                    })
                .AsSingle();

            Container.Bind<IActionParamsFactory>()
                .To<ActionParamsFactory>()
                .AsSingle();
        }

        private IReadOnlyDictionary<ActionType, IActionStrategy> CreateStrategyMap(
            InjectContext context)
        {
            var strategies = new Dictionary<ActionType, IActionStrategy>();
            foreach (ActionType type in Enum.GetValues(typeof(ActionType)))
            {
                if (context.Container.HasBindingId<IActionStrategy>(type))
                {
                    var strategy = context
                       .Container
                       .ResolveId<IActionStrategy>(type);

                    strategies[type] = strategy;
                }
            }
            return strategies;
        }
    }
}
