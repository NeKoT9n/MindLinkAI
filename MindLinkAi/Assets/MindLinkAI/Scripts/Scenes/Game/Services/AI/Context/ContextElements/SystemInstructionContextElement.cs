using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Data;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Context.ContextElements
{
    public class SystemInstructionContextElement : IAIContextElement
    {
        private readonly string _systemInstructions;

        public SystemInstructionContextElement(string systemInstructions)
            => _systemInstructions = systemInstructions;

        public string GetContext() => $"Instrution: { _systemInstructions}";
    }
}
