using Newtonsoft.Json;
using System;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions
{
    [Serializable]
    public class AIAction
    {
        [JsonProperty("ActionType")]
        public ActionType ActionType;

        [JsonProperty("message")]
        public string Message;

        [JsonProperty("params")]
        public string ParamsJson;
    }
}
