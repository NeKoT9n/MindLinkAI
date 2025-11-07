using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI
{

    public interface IAIServerClient
    {
        public UniTask<AIAction> GetAction(AIContext context);
        public UniTask<AudioSource> GetSpeech(string text);
    }
}
