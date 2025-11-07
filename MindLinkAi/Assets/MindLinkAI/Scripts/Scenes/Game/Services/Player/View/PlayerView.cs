using UnityEngine;

namespace Assets.MindLinkAI.Scripts.Scenes.Game.Services.Player.View
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerView : MonoBehaviour
    {

        private CharacterController _characterController;

        public void Initialize()
        {
            _characterController = GetComponent<CharacterController>();
        }

        public void Move(Vector3 move)
        {
            _characterController.Move(move);
        }
    }
}
