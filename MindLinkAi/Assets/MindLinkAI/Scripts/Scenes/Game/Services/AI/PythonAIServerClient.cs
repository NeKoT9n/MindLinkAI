using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI;
using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Clint;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Actions;
using Newtonsoft.Json;

public class PythonAIServerClient : IAIServerClient
{
    private readonly IHttpClient _client;
    private readonly AISettings _settings;

    public PythonAIServerClient(IHttpClient client, AISettings settings)
    {
        _client = client;
        _settings = settings;
    }

    public async UniTask<AIAction> GetAction(AIContext context)
    {

        var payload = new PromptPayload { Prompt = context.BuildPrompt() };

        string json = JsonConvert.SerializeObject(payload);

        Debug.Log(json);

        try
        {
            string response = await _client.PostAsync(_settings.ResponseUrl, json);

            if(string.IsNullOrEmpty(response))
            {
                throw new Exception("Empty AI response");
            }
            Debug.Log(response);

            AIAction action = JsonConvert.DeserializeObject<AIAction>(response);

            return action;
        }
        catch (Exception ex)
        {
            Debug.LogError($"[AIService] Error: {ex.Message}");
            return new AIAction() { ActionType = ActionType.None };
        }
    }

    public async UniTask<AudioSource> GetSpeech(string text)
    {
        var source = await _client.GetAudioSource(_settings.SpeechUrl, text);

        return source;
    }


}

[Serializable]
public class PromptPayload
{
    [JsonProperty("prompt")]
    public string Prompt;
}


