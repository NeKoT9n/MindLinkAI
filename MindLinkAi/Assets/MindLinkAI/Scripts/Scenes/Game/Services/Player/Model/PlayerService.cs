using Assets.MindLinkAI.Scripts.Scenes.Game.Services.Player.Model;
using UniRx;
using UnityEngine;

public class PlayerService : IPlayerService
{
    public string LastActionDescription => "Игрок почти прошел уровень";
    public IReadOnlyReactiveProperty<float> MoveSpeed => _speed;

    private readonly ReactiveProperty<float> _speed = new(5f);

}
