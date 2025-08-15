using UnityEngine;

namespace ScorchSoft
{
    [CreateAssetMenu]
    public class PlayerStats : ScriptableObject
    {
        // Setup
        [Header("Setup")] 
        public LayerMask PlayerLayer;
        public LayerMask GroundLayer;
        public LayerMask WallLayer;
        public LayerMask OneWayPlatformLayer;
        public LayerMask SlopeLayer;

        //// Movement
        //[Header("Movement"), Space]
        //public float BaseSpeed = 9;
        //public float Acceleration = 50;
        //public float Friction = 30;
        //public float AirFrictionMultiplier = 0.5f;
        //public float DirectionCorrectionMultiplier = 3f;
        //public float MaxWalkableSlope = 50;

        //// Jump
        //[Header("Jump"), Space] 
        //public float ExtraConstantGravity = 40;
        //public float BufferedJumpTime = 0.15f;
        //public float CoyoteTime = 0.15f;
        //public float JumpPower = 20;
        //public float EndJumpEarlyExtraForceMultiplier = 3;
        //public int MaxAirJumps = 1;

        //// Dash
        //[Header("Dash"), Space] 
        //public bool AllowDash = true;
        //public float DashVelocity = 50;
        //public float DashDuration = 0.2f;
        //public float DashCooldown = 1.5f;
        //public float DashEndHorizontalMultiplier = 0.5f;


        //[Header("Crouch"), Space]
        //public bool AllowCrouching;
        //public float CrouchSlowDownTime = 0.5f;
        //public float CrouchSpeedModifier = 0.5f;

        // Walls
        //[Header("Walls"), Space] public bool AllowWalls;
        //public LayerMask ClimbableLayer;
        //public float WallJumpTotalInputLossTime = 0.2f;
        //public float WallJumpInputLossReturnTime = 0.5f;
        //public bool RequireInputPush;
        //public Vector2 WallJumpPower = new(25, 15);
        //public Vector2 WallPushPower = new(15, 10);
        //public float WallClimbSpeed = 5;
        //public float WallFallAcceleration = 20;
        //public float WallPopForce = 10;
        //public float WallCoyoteTime = 0.3f;
        //public float WallDetectorRange = 0.1f;
    }
}