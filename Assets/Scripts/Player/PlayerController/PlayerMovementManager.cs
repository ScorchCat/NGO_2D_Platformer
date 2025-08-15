using System.Collections;
using System.Runtime.InteropServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;

namespace ScorchSoft
{
    public class PlayerMovementManager : MonoBehaviour
    {
        #region Refrences

        PlayerControllerNetwork playerController;
        private Rigidbody2D _rb;
        private Collider2D _collider;

        [Header("Movement")]
        [HideInInspector] public float horizontalMovement;
        [SerializeField] float _horizontalMoveSpeed = 5f;
        [SerializeField] Vector2 _direction = Vector2.zero;

        [Header("Physics")]
        [SerializeField] public float _gravityForce = -20f;
        [SerializeField] float _jumpForce = 15f;
        [SerializeField] float _maxFallingVelocity = -15;
        [SerializeField] public Vector2 yVelocity; // FORCE AT WHICH CHARACTER IS PULLED UP OR DOWN

        [Header("Flags")]
        [SerializeField] public bool isGrounded;
        [SerializeField] public bool isFacingLeft;
        [SerializeField] public bool isJumping;
        [SerializeField] public bool isAirborn;
        [SerializeField] public bool isMovingHorizontally;
        [SerializeField] public bool isTouchingWall;
        [SerializeField] public bool isTouchingCeiling;

        [Header("Raycast Settings")]
        [Header("Ground")]
        [SerializeField] float _groundCheckDistance = 0.49f;
        [SerializeField] float _groundCheckWidth = 0.75f;
        [SerializeField] LayerMask _groundLayer;
        [SerializeField] public bool fallThrough = false;

        [Header("Wall")]
        [SerializeField] float _wallCheckDistance = 0.49f; // Distance from center to side rays
        [SerializeField] float _wallCheckWidth = 0.99f;
        [SerializeField] LayerMask _wallLayer;

        [Header("Ceiling")]
        [SerializeField] float _ceilingCheckDistance = 0.49f;
        [SerializeField] float _ceilingCheckWidth = 0.9f;
        [SerializeField] LayerMask _ceilingLayer;
        [SerializeField] Vector2 _rayOffset = new Vector2(0f, -0.5f);

        [Header("One Way Platforms")]
        [SerializeField] LayerMask _oneWayPlatformLayer;

        bool stillPassingThrough;


        #endregion

        #region Setup
        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
            playerController = GetComponent<PlayerControllerNetwork>();

            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.simulated = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        void Start()
        {
            SetUpCharacterStats();
        }

        private void SetUpCharacterStats()
        {
            if (playerController.Stats)
            {
                _groundLayer = playerController.Stats.GroundLayer;
                _oneWayPlatformLayer = playerController.Stats.OneWayPlatformLayer;
                _ceilingLayer = playerController.Stats.GroundLayer;
                _wallLayer = playerController.Stats.WallLayer;
            }
        }
        #endregion

        #region Movement

        public void ApplyInput(TickFrameInput input)
        {
            CheckGrounded();
            CheckCeiling();

            HandleJump(input);

            HandleVerticalVelocity();
            HandleMovement(input);

            UpdateMovementFlags();
        }

        private void HandleMovement(TickFrameInput input)
        {
            Vector2 currentPosition = _rb.position;

            // Horizontal Input
            float horizontalInput = input.frameInput.Move.x;
            horizontalMovement = horizontalInput;

            // Horizontal movement
            float horizontalDelta = horizontalInput * _horizontalMoveSpeed * TickManager.TickDeltaTime;

            // Vertical movement — already handled in yVelocity.y (updated in base.Update())
            float verticalDelta = yVelocity.y * TickManager.TickDeltaTime;


            // Combine both
            Vector2 targetPosition = currentPosition;


            if (horizontalInput != 0)
            {
                _direction = new Vector2(Mathf.Sign(horizontalInput), 0);
                if (!CheckIsTouchingWall(_direction, out _))
                {
                    targetPosition.x += horizontalDelta;
                    isTouchingWall = false; // NOT USING THIS YET
                }
                else
                {
                    // Optional: zero horizontal velocity if you use one
                    isTouchingWall = true; // NOT USING THIS YET
                }
            }

            targetPosition.y += verticalDelta;

            _rb.MovePosition(targetPosition);
        }

        private void HandleJump(TickFrameInput input)
        {
            if (fallThrough) return;
            // CHECK FOR GROUNDEDNESS AND HOLD, BUT DONT DO HOLD CAUSE ITS EXTRA AND THIS IS BULLSHIT
            if (input.JumpPressedThisTick)
            {
                //_jumpPressedThisFrame = false;
                // ATTEMPT TO DO JUMP 
                if (isGrounded)
                {
                    // JUMP
                    // When the play is jumping, they should go up until a certain point and then fall back down
                    yVelocity.y = _jumpForce;
                    isGrounded = false;
                    isJumping = true;
                    isAirborn = true;
                }
            }
        }

        private void UpdateMovementFlags()
        {
            isMovingHorizontally = horizontalMovement != 0;
            // Flip sprite locally
            if (horizontalMovement > 0)
            {
                isFacingLeft = false;  // Facing right
            }
            else if (horizontalMovement < 0)
            {
                isFacingLeft = true;  // Facing left
            }
        }

        #endregion

        #region Collisions

        // NEED TO MAKE COLLISION CHECKS FOR BOTH GROUND AND WALL

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (stillPassingThrough && collision.gameObject.layer == _oneWayPlatformLayer)
            {
                // Re-enable collision with platforms
                stillPassingThrough = false;
            }
        }

        private void CheckGrounded()
        {
            Vector2 origin = _collider.bounds.center;
            Vector2 size = new Vector2(_collider.bounds.size.x * _groundCheckWidth, 0.05f);
            Vector2 direction = Vector2.down;

            RaycastHit2D groundHit = Physics2D.BoxCast(origin, size, 0f, direction, _groundCheckDistance, _groundLayer);
            RaycastHit2D oneWayPlatformHit = Physics2D.BoxCast(origin, size, 0f, direction, _groundCheckDistance, _oneWayPlatformLayer);

            RaycastHit2D hit = groundHit.collider != null ? groundHit : oneWayPlatformHit;


            // THIS IS TO FALL THROUGH ONE WAY PLATFORMS, THERE IS NO WAY TO CALL THIS YET AND IT NEEDS TO BE RESET
            if (oneWayPlatformHit.collider != null)
            {
                if (fallThrough)
                {
                    isGrounded = false;
                    isAirborn = true;
                    stillPassingThrough = true;
                    return;
                }
            }

            if (hit.collider != null)
            {
                float surfaceAngle = Vector2.Angle(hit.normal, Vector2.up);

                if (surfaceAngle < 45f && yVelocity.y <= 0f) // Only ground if falling or not moving up
                {
                    isGrounded = true;
                    isJumping = false;
                    isAirborn = false;

                    // Cancel downward velocity when grounded
                    if (yVelocity.y < 0f)
                    {
                        yVelocity.y = 0f;
                    }

                    // The hard snap helps but makes ugly stuff happen
                    Vector2 pos = _rb.position;
                    pos.y = hit.point.y + (_collider.bounds.extents.y);
                    _rb.position = pos;  // Hard snap to correct position
                }
            }
            else
            {
                isGrounded = false;
                isAirborn = true;
            }
        }

        private void CheckCeiling()
        {
            Vector2 origin = _collider.bounds.center;
            Vector2 size = new Vector2(_collider.bounds.size.x * _ceilingCheckWidth, 0.05f);
            Vector2 direction = Vector2.up;

            RaycastHit2D hit = Physics2D.BoxCast(origin, size, 0f, direction, _ceilingCheckDistance, _ceilingLayer);

            isTouchingCeiling = hit.collider != null;

            // Optional: stop upward motion when hitting ceiling
            if (isTouchingCeiling && yVelocity.y > 0f)
            {
                yVelocity.y = 0f;
            }
        }

        private bool CheckIsTouchingWall(Vector2 direction, out RaycastHit2D hitInfo)
        {
            Vector2 origin = _collider.bounds.center;
            Vector2 size = new Vector2(0.05f, _collider.bounds.size.y * _wallCheckWidth);
            hitInfo = Physics2D.BoxCast(origin, size, 0f, direction, _wallCheckDistance, _wallLayer);
            return hitInfo.collider != null;
        }

        #endregion

        #region Physics
        protected void HandleVerticalVelocity()
        {
            if (isGrounded)
            {
                yVelocity.y = 0f;
            }
            else
            {
                if (yVelocity.y < 0f)
                {
                    isJumping = false;
                }

                if (yVelocity.y <= _maxFallingVelocity)
                {
                    yVelocity.y = _maxFallingVelocity;
                }
                else
                {
                    yVelocity.y += _gravityForce * TickManager.TickDeltaTime;
                }
            }
        }
        #endregion

        #region Gizmos
        private void OnDrawGizmosSelected()
        {
            if (_collider == null) return;

            Gizmos.color = Color.green;
            Vector2 origin = _collider.bounds.center;
            Vector2 size = new Vector2(_collider.bounds.size.x * _groundCheckWidth, 0.05f);
            Gizmos.DrawWireCube(origin + Vector2.down * _groundCheckDistance, size);
            Gizmos.DrawWireCube(origin + Vector2.up * _ceilingCheckDistance, size);


            Gizmos.color = Color.red;
            Vector2 wallCheckOrigin = _collider.bounds.center;
            Vector2 wallCheckSize = new Vector2(0.05f, _collider.bounds.size.y * _wallCheckWidth);
            Gizmos.DrawWireCube(wallCheckOrigin + Vector2.right * _wallCheckDistance, wallCheckSize);
            Gizmos.DrawWireCube(wallCheckOrigin + Vector2.left * _wallCheckDistance, wallCheckSize);

        }
        #endregion
    }
}