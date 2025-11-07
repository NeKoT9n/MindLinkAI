using Newtonsoft.Json;
using System;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.ActionParams
{
    [Serializable]
    public class StartTimerParams : IActionParams
    {
        [JsonProperty("durationSec")]
        public float DurationInSec;
    }
}
