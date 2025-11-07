using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;


namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.Audio
{
    public class AudioService : IAudioService
    {
        public void Play(AudioSource audio)
        {
            audio.Play();
        }
    }
}
