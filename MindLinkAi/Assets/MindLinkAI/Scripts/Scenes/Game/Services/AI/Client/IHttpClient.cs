using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Clint
{
    public interface IHttpClient
    {
        UniTask<string> PostAsync(string url, string json);
        UniTask<AudioSource> GetAudioSource(string url, string text);
        UniTask<string> GetAsync(string url);
    }
}
