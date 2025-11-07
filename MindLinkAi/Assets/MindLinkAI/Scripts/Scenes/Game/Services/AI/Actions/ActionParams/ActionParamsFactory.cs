using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.ActionParams
{
    public class ActionParamsFactory : IActionParamsFactory
    {
        private readonly IReadOnlyDictionary<ActionType, Type> _typeMap;

        public ActionParamsFactory(IReadOnlyDictionary<ActionType, Type> typeMap)
        {
            _typeMap = typeMap ?? throw new ArgumentNullException(nameof(typeMap));
        }

        public IActionParams Create(ActionType type, string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json == "{}")
                return null;

            if (!_typeMap.TryGetValue(type, out var targetType))    
                return new DefultParams();
          
            return (IActionParams)JsonConvert.DeserializeObject(json, targetType);
        }
    }
}
