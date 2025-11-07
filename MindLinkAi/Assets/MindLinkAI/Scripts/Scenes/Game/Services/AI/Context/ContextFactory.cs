using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Context.ContextElements;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Data.ContextElements;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Emotion;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.GameState;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Context
{
    public class ContextFactory
    {
        private readonly PlayerService _playerService;
        private readonly EmotionService _emotionService;
        private readonly GameStateService _stateService;
        private readonly AISettings _aISettings;

        public ContextFactory(
            PlayerService player,
            EmotionService emotion,
            GameStateService state,
            AISettings aISettings)
        {
            _playerService = player;
            _emotionService = emotion;
            _stateService = state;
            _aISettings = aISettings;
        }

        public AIContext BuildCurrent()
        {
            var context = new AIContext();
            context.AddElement(new GameStateContext(_stateService.CurrentStateDescription));
            context.AddElement(new EmotionContext(_emotionService.CurrentEmotionDescription));
            context.AddElement(new PlayerActionContext(_playerService.LastActionDescription));
            context.AddElement(new SystemInstructionContextElement(_aISettings.SystemInstructions));
            return context;
        }
    }
}
