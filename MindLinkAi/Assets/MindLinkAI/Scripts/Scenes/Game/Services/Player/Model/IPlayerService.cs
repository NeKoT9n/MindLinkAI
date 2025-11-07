using UniRx;
using UnityEngine;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.Player.Model
{
    public interface IPlayerService
    {
        public IReadOnlyReactiveProperty<float> MoveSpeed { get; }
    }
}
