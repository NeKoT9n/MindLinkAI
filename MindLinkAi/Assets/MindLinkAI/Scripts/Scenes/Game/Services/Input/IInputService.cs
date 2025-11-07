using UniRx;
using UnityEngine;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services
{
    public interface IInputService
    {
        public IReadOnlyReactiveProperty<Vector2> MoveDirection { get; }
    }
}
