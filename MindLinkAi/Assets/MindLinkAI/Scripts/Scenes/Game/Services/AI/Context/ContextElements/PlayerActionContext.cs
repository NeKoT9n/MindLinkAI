namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Data.ContextElements
{
    public class PlayerActionContext : IAIContextElement
    {
        private readonly string _playerAction;

        public PlayerActionContext(string playerAction)
        {
            _playerAction = playerAction;
        }

        public string GetContext() => $"Player Action: {_playerAction}";
    }

}
