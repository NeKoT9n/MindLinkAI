using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.ActionParams;
using Cysharp.Threading.Tasks;
using System;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.Strategy
{
    public class StartTimerStrategy : IActionStrategy
    {
        private readonly ITimerService _timerService;

        public StartTimerStrategy(ITimerService timerService)
            => _timerService = timerService;

        public UniTask Execute(IActionParams actionParams)
        {
            var data = actionParams as StartTimerParams
                ?? throw new ArgumentException(
                "Wrond Data type in " + nameof(StartTimerStrategy)); ;

            return _timerService.StartTimer(data.DurationInSec);
        }
    }
}
