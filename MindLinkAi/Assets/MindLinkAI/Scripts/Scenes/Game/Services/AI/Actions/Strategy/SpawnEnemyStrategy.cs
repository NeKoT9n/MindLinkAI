using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.ActionParams;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Enemy;
using Cysharp.Threading.Tasks;
using System;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.Strategy
{
    public class SpawnEnemyStrategy : IActionStrategy
    {
        private readonly IEnemySpawner _enemySpawner;

        public SpawnEnemyStrategy(IEnemySpawner enemySpawner)
            => _enemySpawner = enemySpawner;

        public UniTask Execute(IActionParams actionParams)
        {
            var data = actionParams as SpawnEnemyParams
                ?? throw new ArgumentException(
                    "Wrond Data type in " + nameof(SpawnEnemyStrategy));;

            return _enemySpawner.Spawn(data.EnemyType);
        }
    }
}
