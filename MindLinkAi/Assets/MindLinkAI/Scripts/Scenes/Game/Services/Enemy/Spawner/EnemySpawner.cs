using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Enemy.Data;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.Enemy.Spawner
{
    public class EnemySpawner : IEnemySpawner
    {
        public UniTask Spawn(EnemyType enemyType)
        {
            Debug.Log("Enemy spawned " + enemyType);
            return UniTask.CompletedTask;
        }
    }
}
