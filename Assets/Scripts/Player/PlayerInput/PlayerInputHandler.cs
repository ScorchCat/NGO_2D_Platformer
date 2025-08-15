using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

namespace ScorchSoft
{
    public class PlayerInputHandler : MonoBehaviour
    {

        [Header("Flags for button presses")]
        [SerializeField] public bool jumpPressedThisTick;

        [SerializeField] public InputBuffer inputBuffer;
        [SerializeField] public FrameInput frameInput;
        private PlayerInputManager _inputManager;


        // This will hold all the values the inputmanager gives and will have the player read them
        [Header("Movement Values")]
        [SerializeField] Vector2 movementInput
        {
            set
            {
                movementInputX = value.x;
                movementInputY = value.y;
            }

            get { return movementInput; }
        }

        [SerializeField] public float movementInputX;
        [SerializeField] public float movementInputY;

        [Header("Action Flags")]
        [SerializeField] public bool jumpInput = false;
        [SerializeField] public bool jumpHold = false;
        [SerializeField] public bool fallThrough = false;


        private float _delta, _time;

        public void Awake()
        {
            _inputManager = PlayerInputManager.Instance;
        }

        public void Update()
        {
            if (_inputManager != null) 
            { 
                GatherInput();
            }
        }

        // For when I get into frame stuff
        public void TickUpdate(float delta, float time)
        {
            _delta = delta;
            _time = time;

            GatherInput();
        }

        private void GatherInput()
        {
            frameInput = _inputManager.Gather();
            if (!jumpPressedThisTick) 
            {
                jumpPressedThisTick = frameInput.JumpDown;
            }
        }
        
        private void ResetInputFlags()
        {
            jumpPressedThisTick = false;
        }

        public TickFrameInput GatherFrameInput()
        {
            TickFrameInput tickFrameInput =  new TickFrameInput
            {
                frameInput = frameInput,
                JumpPressedThisTick = jumpPressedThisTick,
            };
            ResetInputFlags();
            return tickFrameInput;
        }
    }
}
