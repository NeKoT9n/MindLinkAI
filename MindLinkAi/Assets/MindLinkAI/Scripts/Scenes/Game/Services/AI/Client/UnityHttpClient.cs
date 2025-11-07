using Cysharp.Threading.Tasks;
using System;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.AI.Clint
{
    public class UnityHttpClient : IHttpClient
    {
        public async UniTask<string> PostAsync(string url, string json)
        {
            using (var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                await request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError($"❌ HTTP Error: {request.error}\nURL: {url}");
                    return null;
                }

                return request.downloadHandler.text;
            }
        }

        public async UniTask<string> GetAsync(string url)
        {
            using (var request = UnityWebRequest.Get(url))
            {
                await request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError($"❌ HTTP Error: {request.error}\nURL: {url}");
                    return null;
                }

                return request.downloadHandler.text;
            }
        }

        public async UniTask<AudioSource> GetAudioSource(string url, string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                Debug.LogWarning("[AudioService] Empty text");
                return null;
            }

            try
            {
                string fullUrl = $"{url}?text={Uri.EscapeDataString(text)}";
                Debug.Log($"[AudioService] 🔊 Requesting TTS: {fullUrl}");

                using (UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(fullUrl, AudioType.MPEG))
                {
                    await req.SendWebRequest();

                    if (req.result != UnityWebRequest.Result.Success)
                    {
                        Debug.LogError($"[AudioService] ❌ TTS request failed: {req.error}");
                        return null;
                    }

                    var clip = DownloadHandlerAudioClip.GetContent(req);

                    GameObject go = new GameObject("TTS_AudioSource");
                    AudioSource audioSource = go.AddComponent<AudioSource>();
                    audioSource.clip = clip;

                    return audioSource;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Exception: {ex.Message}");
                return null;
            }
        }
    }
}
