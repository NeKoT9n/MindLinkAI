using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Data;
using System.Collections.Generic;
using System.Text;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI
{
    public class AIContext
    {
        private readonly List<IAIContextElement> _elements = new();

        public void AddElement(IAIContextElement element)
        {
            if (element != null)
                _elements.Add(element);
        }

        public string BuildPrompt()
        {
            var stringBuilder = new StringBuilder();

            foreach (var element in _elements)
                stringBuilder.AppendLine(element.GetContext());
  
            return stringBuilder.ToString();
        }
    }
}
