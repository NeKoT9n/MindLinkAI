using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions.Strategy;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Context;
using UnityEngine;
using Zenject;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Test
{
    public class AITest : MonoBehaviour
    {

        [Inject] private IAIService _aiService;
        [Inject] private ContextFactory _contextFactory;
        [Inject] private ActionExecutor _actionExecutor;

        private async void Start()
        {
            var context = _contextFactory.BuildCurrent();

            AIAction reply = await _aiService.GetResponse(context);
            await _actionExecutor.Execute(reply);
            
            Debug.Log($"🤖 AI replied: {reply.Message}");
        }

    }
}
