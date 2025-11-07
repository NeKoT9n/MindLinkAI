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
        [Inject] private readonly IAIServerClient _aiServer;
        [Inject] private readonly ContextFactory _contextFactory;
        [Inject] private readonly ActionExecutor _actionExecutor;

        private async void Start()
        {
            var context = _contextFactory.BuildCurrent();

            AIAction reply = await _aiServer.GetAction(context);
            await _actionExecutor.Execute(reply);
            
            Debug.Log($"🤖 AI replied: {reply.Message}");
        }

    }
}
