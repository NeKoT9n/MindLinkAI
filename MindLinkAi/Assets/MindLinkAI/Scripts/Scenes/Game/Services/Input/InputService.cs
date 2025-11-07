using Assets.MindLinkAI.Scripts.Constant;
using System;
using UniRx;
using UnityEngine;
using Zenject;
using static UnityEngine.InputSystem.InputAction;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services
{
    public class InputService : IInputService, IInitializable, IDisposable
    {
        public IReadOnlyReactiveProperty<Vector2> MoveDirection => _moveDirection;

        private readonly ReactiveProperty<Vector2> _moveDirection = new(Vector3.zero);
        private readonly InputSystem_Actions _actions;

        public InputService()
        {
            _actions = new();
        }

        private readonly CompositeDisposable _disposables = new();

        public void Initialize()
        {
            _actions.Player.Enable();

            _actions.Player.Move.performed += OnMovePerformed;
            _actions.Player.Move.canceled += OnMoveCanceled;
        }
        private void OnMovePerformed(CallbackContext context)
        {
            _moveDirection.Value = context.ReadValue<Vector2>();
        }

        private void OnMoveCanceled(CallbackContext context)
        {
            _moveDirection.Value = Vector2.zero;
        }

        public void Dispose()
        {
            _disposables.Dispose();
            _actions.Player.Move.performed -= OnMovePerformed;
            _actions.Player.Move.canceled -= OnMoveCanceled;

        }
    }
}
