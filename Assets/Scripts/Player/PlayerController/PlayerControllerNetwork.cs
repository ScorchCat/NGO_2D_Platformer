using System.Runtime.InteropServices;
using Unity.Netcode;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Windows;

namespace ScorchSoft
{
    public class PlayerControllerNetwork : NetworkBehaviour
    {
        #region Refrences
        [field: SerializeField] public PlayerStats Stats { get; private set; }
        
        public PlayerInputManager inputManager; // Probs wont need this
        public PlayerInputHandler playerInputHandler;
        public PlayerMovementManager movementManager;
        public PlayerAnimationController animationController;
        
        public InputBuffer inputBuffer;
        public StateBuffer stateBuffer;

        private TickStatePayload latestServerState;
        private PlayerGraphicSmoother graphicSmoother;
        public PlayerControllerServer server;

        [Header("NetworkVariables")]
        [HideInInspector] public NetworkVariable<bool> facingLeft = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        [HideInInspector] public NetworkVariable<bool> isMovingHorizontally = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        [HideInInspector] public NetworkVariable<bool> isGrounded = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        [HideInInspector] public NetworkVariable<bool> isJumping = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        [HideInInspector] public NetworkVariable<bool> isAirborn = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        [HideInInspector] public NetworkVariable<bool> isTouchingWall = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        [HideInInspector] public NetworkVariable<bool> isTouchingCeiling = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        //[HideInInspector] public NetworkVariable<bool> isCrouching = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        #endregion


        #region Setup

        void Awake()
        {
            inputBuffer = new InputBuffer();
            stateBuffer = new StateBuffer();
            if (!TryGetComponent(out playerInputHandler)) playerInputHandler = gameObject.AddComponent<PlayerInputHandler>();
            if (!TryGetComponent(out movementManager)) movementManager = gameObject.AddComponent<PlayerMovementManager>();
            if (!TryGetComponent(out server)) server = gameObject.AddComponent<PlayerControllerServer>();
            if (!TryGetComponent(out graphicSmoother)) graphicSmoother = gameObject.AddComponent<PlayerGraphicSmoother>();
            if (!TryGetComponent(out animationController)) animationController = gameObject.AddComponent<PlayerAnimationController>();
        }

        private void Start()
        {
            SetupInputManager();
            SetupGraphicSmoother();
        }

        private void SetupInputManager()
        {
            if (!IsOwner) return;
            inputManager = PlayerInputManager.Instance;
        }

        private void SetupGraphicSmoother()
        {
            if (IsClient && IsOwner && IsServer)
            {
                graphicSmoother.Initialize(transform.Find("Graphics"), false);
            }
            else if (IsOwner && IsClient)
            {
                graphicSmoother.Initialize(transform.Find("Graphics"), true);
            }
        }

        #endregion

        #region Enable and Disable

        private void OnEnable()
        {
            TickManager.OnClientTick += HandleTick;
            TickManager.OnServerTick += HandleTick;
        }

        private void OnDisable()
        {
           TickManager.OnClientTick -= HandleTick;
           TickManager.OnServerTick -= HandleTick;
        }

        #endregion

        #region Loop

        private void HandleTick(int tick)
        {
            if (!IsOwner) return;

            // STORE INPUT
            TickInputPayload tickInput = new TickInputPayload
            {
                Tick = tick,
                tickFrameInput = playerInputHandler.GatherFrameInput(),
            };

            inputBuffer.StoreInput(tick, tickInput);

            // STORE PLAYER STATE
            TickStatePayload tickState = new TickStatePayload
            {
                Tick = tick,
                Position = transform.position,
                Velocity = movementManager.yVelocity,

                // Flags
                IsGrounded = movementManager.isGrounded,
                IsMovingHorizontally = movementManager.isMovingHorizontally,
                IsTouchingWall = movementManager.isTouchingWall,
                IsFacingLeft = movementManager.isFacingLeft,
                IsJumping = movementManager.isJumping,
                IsAirborn = movementManager.isAirborn,
            };

            stateBuffer.StoreState(tick, tickState);
            
            // APPLY INPUTS
            ApplyInputClient(tickInput);
            SendInputToServerRpc(tickInput);

            graphicSmoother?.TickSmoothing();
        }

        #endregion

        #region ClientSide

        private void ApplyInputClient(TickInputPayload input, bool force = false)
        {
            // If its the host, dont do this
            if (IsClient && IsOwner && !IsServer)
            {
                // Apply predicted movement
                movementManager.ApplyInput(input.tickFrameInput);
            }

                // Check if we need to reconcile
                // For simplicity, assume that the server sends us the state periodically
            if (!latestServerState.Equals(default(TickStatePayload)) && latestServerState.Tick < TickManager.ClientTick)
            {
                // Reconcile - rewind and reapply inputs
                ReconcileState();
            }
        }

        public void OnServerStateReceived(TickStatePayload serverState)
        {
            animationController.UpdateAnimatorMovementParameters();
            // Store the latest server state
            latestServerState = serverState;

            // Immediately apply the server state if the client is behind
            if (TickManager.ClientTick < serverState.Tick)
            {
                // The client was behind, update to the server's state
                //TODO: I THINK I NEED TO UPDATE THIS TO SMOOTH OUT INSTEAD OF SNAPPING TO A POSITION
                transform.position = serverState.Position;
                movementManager.yVelocity = serverState.Velocity;

                // SET STATES
                movementManager.isGrounded = serverState.IsGrounded;
                movementManager.isMovingHorizontally = serverState.IsMovingHorizontally;
                movementManager.isFacingLeft = serverState.IsFacingLeft;
                movementManager.isJumping = serverState.IsJumping;
                movementManager.isAirborn = serverState.IsAirborn;
                movementManager.isTouchingWall = serverState.IsTouchingWall;
                movementManager.isTouchingCeiling = serverState.IsTouchingCeiling;


                // SET NETWORK VARIABLES IF OWNER
                if (IsOwner)
                {
                    isGrounded.Value = serverState.IsGrounded;
                    facingLeft.Value = serverState.IsFacingLeft;
                    isJumping.Value = serverState.IsJumping;
                    isAirborn.Value = serverState.IsAirborn;
                    isTouchingCeiling.Value = serverState.IsTouchingCeiling;
                    isMovingHorizontally.Value = serverState.IsMovingHorizontally;
                    isTouchingWall.Value = serverState.IsTouchingWall;
                }
            }
            // Optionally, trigger the reconciliation if the client tick is ahead
            else if (TickManager.ClientTick > serverState.Tick)
            {
                // Handle client tick being ahead (rewind and reapply inputs)
                ReconcileState();
            }
        }

        private void ReconcileState()
        {
            // Rewind to the last known valid server state
            transform.position = latestServerState.Position;

            // Reapply inputs from the server tick onwards
            for (int tick = latestServerState.Tick + 1; tick <= TickManager.ClientTick; tick++)
            {
                // Apply input for each tick to simulate the state as it would have been
                TickInputPayload input = inputBuffer.GetInput(tick);

                if (!input.Equals(default(TickStatePayload)))
                {
                    ApplyInputClient(input, force: true);
                }
            }
        }

        #endregion

        #region ServerSide

        [ServerRpc]
        public void SendInputToServerRpc(TickInputPayload input)
        {
            server.ApplyInputServer(input);
        }

        #endregion
    }
}