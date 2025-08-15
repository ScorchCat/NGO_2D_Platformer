using System;
using Unity.Netcode;
using UnityEngine;

namespace ScorchSoft
{
    public class ConnectionApprovalHandler : MonoBehaviour
    {
        private const int MAX_PLAYERS = 10;

        private void Start()
        {
            NetworkManager.Singleton.ConnectionApprovalCallback = ApprovalCheck;
        }

        private void ApprovalCheck(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            Debug.Log("Connection Approval");
            response.Approved = true;
            response.CreatePlayerObject = true;
            response.PlayerPrefabHash = null;
            if (NetworkManager.Singleton.ConnectedClients.Count >= MAX_PLAYERS)
            {
                response.Approved = false;
                response.Reason = "Server is Full";
            }

            response.Pending = false;
        }
    }
}