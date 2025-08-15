using UnityEngine;
using System;
using UnityEngine.InputSystem;
using Unity.Netcode;

namespace ScorchSoft
{
    public class PlayerInputManager : MonoBehaviour
    {
        private static PlayerInputManager instance;
        
        private PlayerControls _playerControls;
        private InputAction _move, _jump;

        public static PlayerInputManager Instance { get => instance; set => instance = value; }

        private void Awake()
        {
            if (Instance == null)
            {
                _playerControls = new PlayerControls();
                _move = _playerControls.Player.Move;
                _jump = _playerControls.Player.Jump;
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }

        }

        private void Start()
        {
            DontDestroyOnLoad(gameObject);
        }


        private void OnApplicationFocus(bool focus)
        {
            if (_playerControls != null)
            {
                if (enabled)
                {
                    if (focus)
                    {
                        _playerControls.Enable();
                    }
                    else
                    {
                        _playerControls.Disable();
                    }
                }
            }
        }

        public FrameInput Gather()
        {
            return new FrameInput
            {
                JumpDown = _jump.WasPressedThisFrame(),
                JumpHeld = _jump.IsPressed(),
                Move = _move.ReadValue<Vector2>()
            };
        }

        #region Enable and Disable
        private void OnEnable()
        {
            if (_playerControls != null)
            {
                _playerControls.Enable();
            }
        }

        private void OnDisable() 
        {
            if (_playerControls != null)
            {
                _playerControls.Disable();
            }
        }
        #endregion
    }
}