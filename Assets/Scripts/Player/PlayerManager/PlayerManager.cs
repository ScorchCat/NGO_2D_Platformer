using Unity.Netcode;
using UnityEngine;

namespace ScorchSoft
{
    public class PlayerManager : NetworkBehaviour
    {
        #region Refrences

        public PlayerControllerNetwork playerController;
        public SpriteRenderer spriteRenderer;
        #endregion

        #region Setup
        private void Awake()
        {
            playerController = GetComponent<PlayerControllerNetwork>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnectedCallback;
            if (IsOwner)
            {
                PlayerCamera.Instance.SetPlayer(this);
            }
            playerController.facingLeft.OnValueChanged += OnFacingLeftChanged;
        }

        private void OnClientConnectedCallback(ulong clientID)
        {
            SessionManager.Instance.AddPlayerToActivePlayerList(this);
            // KEEP A LIST OF ACTIVE PLAYERS IN THE GAME

            // IF WE ARE THE SERVER, WE ARE THE HOST, SO WE DONT NEED TO LOAD PLAYERS TO SYNC THEM
            // ONLY NEED TO LOAD OTHER PLAYERS IF YOU JOIN THE GAME LATE
            if (!IsServer && IsOwner)
            {
                foreach (var player in SessionManager.Instance.players)
                {
                    if (player != this)
                    {
                        player.LoadOtherPlayerCharactersWhenJoiningServer();
                    }
                }
            }
        }

        public void LoadOtherPlayerCharactersWhenJoiningServer()
        {
            // SYNC DIRECTION
            OnFacingLeftChanged(false, playerController.facingLeft.Value);
        }

        #endregion

        #region Network Variable Handlers
        private void OnFacingLeftChanged(bool oldValue, bool newValue)
        {
            spriteRenderer.flipX = newValue;
        }
        #endregion
    }
}