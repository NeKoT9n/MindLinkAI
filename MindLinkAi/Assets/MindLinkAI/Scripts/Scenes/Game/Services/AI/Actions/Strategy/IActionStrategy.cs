using Cysharp.Threading.Tasks;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.Strategy
{
    public interface IActionStrategy
    {
        public UniTask Execute(IActionParams actionParams);
    }
}
