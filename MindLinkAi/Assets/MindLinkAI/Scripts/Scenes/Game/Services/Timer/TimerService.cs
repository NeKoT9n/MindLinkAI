using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.Timer
{
    public class TimerService : ITimerService
    {
        public UniTask StartTimer(float sec)
        {
            Debug.Log(@"Timer started " + sec.ToString());
            return UniTask.WaitForSeconds(sec);
        }
    }
}
