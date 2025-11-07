using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.ActionParams;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.Strategy
{
    public class ActionExecutor
    {
        private readonly IReadOnlyDictionary<ActionType, IActionStrategy> _strategies;
        private readonly IActionParamsFactory _actionParamsFactory;
        private readonly IAudioService _audioService;
        private readonly IAIServerClient _aIServerClient;

        public ActionExecutor(
            IReadOnlyDictionary<ActionType, IActionStrategy> strategies,
            IActionParamsFactory actionParamsFactory,
            IAudioService audioService,
            IAIServerClient aIServerClient
            )
        {
            _strategies = strategies ?? throw new ArgumentNullException(nameof(strategies));
            _actionParamsFactory = actionParamsFactory;
            _audioService = audioService;
            _aIServerClient = aIServerClient;
        }

        public async UniTask Execute(AIAction action)
        {

            var speech = await _aIServerClient.GetSpeech(action.Message);
            _audioService.Play(speech);

            if (action.ActionType == ActionType.None)
                return;

            if (_strategies.TryGetValue(action.ActionType, out var strategy) == false)
                throw new KeyNotFoundException($"Strategy not registered for {action.ActionType}");

            var papameters = _actionParamsFactory.Create(action.ActionType, action.ParamsJson);

            await strategy.Execute(papameters);
        }
    }
}
