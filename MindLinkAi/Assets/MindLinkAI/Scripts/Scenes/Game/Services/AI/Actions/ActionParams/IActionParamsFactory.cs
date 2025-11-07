namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.ActionParams
{
    public interface IActionParamsFactory
    {
        IActionParams Create(ActionType type, string json);
    }
}
