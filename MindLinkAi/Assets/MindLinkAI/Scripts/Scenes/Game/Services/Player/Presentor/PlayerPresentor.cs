using Assets.MindLinkAI.Scripts.Scenes.Game.Services;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Player.Model;
using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Player.View;
using System;
using UniRx;
using UnityEngine;
using Zenject;

public class PlayerPresentor : IInitializable, IDisposable
{
    private readonly IPlayerService _playerService;
    private readonly IInputService _inputService;
    private readonly PlayerView _playerView;

    private readonly CompositeDisposable _disposables = new();

    public PlayerPresentor(
        IPlayerService playerService,
        IInputService inputService,
        PlayerView playerView)
    {
        _playerService = playerService;
        _inputService = inputService;
        _playerView = playerView;
    }

    public void Initialize()
    {
        _playerView.Initialize();

        Observable.EveryUpdate()
            .Subscribe(_=>
            {
                var direction = new Vector3(
                    _inputService.MoveDirection.Value.x, 0,
                    _inputService.MoveDirection.Value.y);

                var move = direction.normalized * _playerService.MoveSpeed.Value * Time.deltaTime; 
                _playerView.Move(move);
            })
            .AddTo(_disposables);

    }
    public void Dispose()
    {
        _disposables.Dispose();
    }

}
