using System.Runtime.InteropServices;
using Unity.Netcode;
using UnityEngine;

namespace ScorchSoft
{
    public class PlayerControllerClient : NetworkBehaviour
    {
        private PlayerControllerNetwork _networkController;
        private PlayerMovementManager _movementManager;

        private TickStatePayload latestServerState;
        private TickStatePayload lastProcessedState;

        public void Awake()
        {
            _networkController = GetComponent<PlayerControllerNetwork>();
            _movementManager = GetComponent<PlayerMovementManager>();
        }

        public void ApplyInputClient(TickInputPayload input)
        {
            _movementManager.ApplyInput(input.tickFrameInput);
        }

        public void ReconcileFromServer(int serverTick, TickStatePayload serverState)
        {

        }

    }
}
