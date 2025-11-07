using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.Strategy
{
    public class GiveHintStrategy : IActionStrategy
    {
        public UniTask Execute(IActionParams actionParams)
        {
            Debug.Log("Hint Gived");
            return UniTask.CompletedTask;
        }
    }
}
