using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Enemy.Data;
using Newtonsoft.Json;
using System;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.ActionParams
{
    [Serializable]
    public class SpawnEnemyParams : IActionParams
    {
        [JsonProperty("enemyId")]
        public EnemyType EnemyType;

        [JsonProperty("count")]
        public int Count = 1;
    }
}
