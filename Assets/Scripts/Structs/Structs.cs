using Unity.Netcode;
using UnityEngine;

namespace ScorchSoft
{

    #region Tick Payloads
    [System.Serializable]
    public struct TickInputPayload : INetworkSerializable
    {
        public int Tick;
        public TickFrameInput tickFrameInput;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Tick);
            tickFrameInput.NetworkSerialize(serializer);  // Serialize the FrameInput
        }
    }

    [System.Serializable]
    public struct TickStatePayload : INetworkSerializable
    {
        public int Tick;
        public Vector2 Position;
        public Vector2 Velocity;

        // Action states
        public bool IsJumping;
        public bool IsGrounded;
        public bool IsTouchingWall;
        public bool IsCrouching;
        public bool IsMovingHorizontally;
        public bool IsFacingLeft;
        public bool IsAirborn;
        public bool IsTouchingCeiling;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Tick);
            serializer.SerializeValue(ref Position);
            serializer.SerializeValue(ref Velocity);
            serializer.SerializeValue(ref IsTouchingWall);
            serializer.SerializeValue(ref IsGrounded);
            serializer.SerializeValue(ref IsJumping);
            serializer.SerializeValue(ref IsCrouching);
            serializer.SerializeValue(ref IsMovingHorizontally);
            serializer.SerializeValue(ref IsFacingLeft);
            serializer.SerializeValue(ref IsAirborn);
            serializer.SerializeValue(ref IsTouchingCeiling);
        }
    }


    [System.Serializable]
    public struct TickFrameInput : INetworkSerializable
    {
        public FrameInput frameInput;
        public bool JumpPressedThisTick;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref frameInput);
            serializer.SerializeValue(ref JumpPressedThisTick);
        }
    }
    #endregion

    #region Controls
    [System.Serializable]
    public struct FrameInput : INetworkSerializable
    {
        public Vector2 Move;
        public bool JumpDown;
        public bool JumpHeld;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Move);
            serializer.SerializeValue(ref JumpHeld);
            serializer.SerializeValue(ref JumpDown);
        }
    }
    #endregion
}
