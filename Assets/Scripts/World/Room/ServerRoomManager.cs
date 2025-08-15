using System.Collections.Generic;
using UnityEngine;

namespace ScorchSoft
{
    public class ServerRoomManager : MonoBehaviour
    {
        public static ServerRoomManager Instance;

        private Dictionary<ulong, string> playerRooms = new();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void SetPlayerRoom(ulong clientId, string roomName)
        {
            playerRooms[clientId] = roomName;
        }

        public string GetPlayerRoom(ulong clientId)
        {
            return playerRooms.TryGetValue(clientId, out var room) ? room : null;
        }
    }
}