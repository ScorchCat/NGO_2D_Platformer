using System;
using Unity.Netcode;
using UnityEngine;

namespace ScorchSoft
{
    public class RoomTeleporter : NetworkBehaviour
    {
        [SerializeField] private string targetRoomName;
        [SerializeField] private Transform targetPosition;
    }
}