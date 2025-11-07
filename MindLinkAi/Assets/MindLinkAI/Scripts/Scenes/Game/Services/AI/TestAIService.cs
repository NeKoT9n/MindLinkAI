using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Data
{
    public class TestAIService : IAIServerClient
    {
        public async UniTask<AIAction> GetAction(AIContext context)
        {
            await UniTask.WaitForSeconds(3);

            AIAction response = new()
            {
                ActionType = ActionType.GiveHint,
                Message = "Обернись!",
                ParamsJson = { }
                
            };

            return response;
        }

        public async UniTask<AudioSource> GetSpeech(string text)
        {
            return null;
        }
    }
    
}
