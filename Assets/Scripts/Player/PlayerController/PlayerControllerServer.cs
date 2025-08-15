using System;
using System.Globalization;
using Unity.Netcode;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

namespace ScorchSoft
{
    public class PlayerControllerServer : NetworkBehaviour
    {
        private PlayerMovementManager _movementManager;
        private PlayerControllerNetwork _networkController;

        private StateBuffer serverStateBuffer;

        public void Awake()
        {
            serverStateBuffer = new StateBuffer();
            _movementManager = GetComponent<PlayerMovementManager>();
            _networkController = GetComponent<PlayerControllerNetwork>();
        }

        public void ApplyInputServer(TickInputPayload input)
        {
            _movementManager.ApplyInput(input.tickFrameInput);

            Vector3 newPosition = transform.position;
            TickStatePayload serverState = new TickStatePayload
            {
                Tick = TickManager.ServerTick,
                Position = newPosition,
                Velocity = _movementManager.yVelocity,

                // Flags
                IsGrounded = _movementManager.isGrounded,
                IsTouchingWall = _movementManager.isTouchingWall,
                IsMovingHorizontally = _movementManager.isMovingHorizontally,
                IsFacingLeft = _movementManager.isFacingLeft,
                IsJumping = _movementManager.isJumping,
                IsAirborn = _movementManager.isAirborn,
                IsTouchingCeiling = _movementManager.isTouchingCeiling,
            };

            // Send state to client
            SendServerStateToClientRpc(serverState);
        }

        [ClientRpc]
        public void SendServerStateToClientRpc(TickStatePayload state)
        {
            // The server sends the authoritative state to the client
            _networkController.OnServerStateReceived(state);
        }

    }
}
