using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Enemy.Data;
using Cysharp.Threading.Tasks;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.Enemy
{
    public interface IEnemySpawner
    {
        public UniTask Spawn(EnemyType enemyType);
    }
}
