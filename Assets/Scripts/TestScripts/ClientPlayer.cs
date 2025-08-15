using System.Runtime.InteropServices;
using Unity.Netcode;
using UnityEngine;

namespace ScorchSoft
{
    public class ClientPlayer : NetworkBehaviour
    {
        #region Refrences
        [field: SerializeField] public PlayerStats Stats { get; private set; }

        // Share
        private int currentTick;
        private const int BUFFER_SIZE = 1024;

        // Client specific
        private InputPayloadBuffer inputBuffer;
        private StatePayloadBuffer stateBuffer;

        private StatePayload latestServerState;
        private StatePayload lastProcessedState;

        private float horizontalInput;
        private float verticalInput;

        public ServerPlayer server;

        #endregion


        #region Setup

        void Awake()
        {
            if (!TryGetComponent(out server)) server = gameObject.AddComponent<ServerPlayer>();
        }

        void Start()
        {
            inputBuffer = new InputPayloadBuffer();
            stateBuffer = new StatePayloadBuffer();
        }

        void Update()
        {
            horizontalInput = Input.GetAxis("Horizontal");
            verticalInput = Input.GetAxis("Vertical");
        }

        #endregion

        #region Enable and Disable

        private void OnEnable()
        {
            TickManager.OnTick += HandleTick;
        }

        private void OnDisable()
        {
           TickManager.OnTick -= HandleTick;
        }

        #endregion

        public void OnServerMovementState(StatePayload serverState)
        {
            latestServerState = serverState;
        }

        [ServerRpc]
        public void SendToServerRpc(InputPayload inputPayload)
        {
            server.OnClientInput(inputPayload);
        }

        void HandleTick(int CurrentTick)
        {

            currentTick = CurrentTick;
            if (!latestServerState.Equals(default(StatePayload)) &&
                (lastProcessedState.Equals(default(StatePayload)) ||
                !latestServerState.Equals(lastProcessedState)))
            {
                HandleServerReconciliation();
            }


            int bufferIndex = currentTick % BUFFER_SIZE;

            InputPayload inputPayload = new InputPayload
            {
                tick = currentTick,
                inputVector = new Vector3(horizontalInput, 0, verticalInput)
            };
            inputBuffer.Store(currentTick, inputPayload);

            StatePayload statePayload = ProcessMovement(inputPayload);
            stateBuffer.Store(currentTick, statePayload);

            SendToServerRpc(inputPayload);
        }

        StatePayload ProcessMovement(InputPayload input)
        {
            // Should always be in sync with same function on Server
            transform.position += input.inputVector * 5f * TestTickManager.TickDeltaTime;

            return new StatePayload()
            {
                tick = input.tick,
                position = transform.position,
            };
        }

        void HandleServerReconciliation()
        {
            lastProcessedState = latestServerState;

            if (stateBuffer.TryGet(latestServerState.tick, out StatePayload predictedState))
            {
                float error = Vector3.Distance(predictedState.position, latestServerState.position);

                if (error > 0.001f)
                {
                    Debug.Log("Reconciliation required");
                    transform.position = latestServerState.position;
                    stateBuffer.ForceSet(latestServerState.tick, latestServerState);

                    int tickToProcess = latestServerState.tick + 1;
                    while (tickToProcess < currentTick)
                    {
                        if (inputBuffer.TryGet(tickToProcess, out InputPayload replayInput))
                        {
                            StatePayload replayedState = ProcessMovement(replayInput);
                            stateBuffer.Store(tickToProcess, replayedState);
                        }

                        tickToProcess++;
                    }
                }
            }
        }
    }
}