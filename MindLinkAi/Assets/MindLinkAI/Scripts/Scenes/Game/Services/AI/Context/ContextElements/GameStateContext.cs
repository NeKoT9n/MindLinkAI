namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Data.ContextElements
{
    public class GameStateContext : IAIContextElement
    {
        private readonly string _state;

        public GameStateContext(string state)
        {
            _state = state;
        }

        public string GetContext() => $"Game State: {_state}";
    }

}
