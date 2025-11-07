using Cysharp.Threading.Tasks;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services
{
    public interface ITimerService
    {
        public UniTask StartTimer(float sec);
    }
}
