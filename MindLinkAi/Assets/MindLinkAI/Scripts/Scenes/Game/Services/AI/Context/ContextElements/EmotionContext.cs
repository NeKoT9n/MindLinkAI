namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Data.ContextElements
{
    public class EmotionContext : IAIContextElement
    {
        private readonly string _emotion;

        public EmotionContext(string emotion)
        {
            _emotion = emotion;
        }

        public string GetContext() => $"Emotion: {_emotion}";
    }

}
