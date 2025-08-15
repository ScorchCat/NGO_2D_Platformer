using Unity.Netcode;
using UnityEngine;

namespace ScorchSoft
{
    public class NetworkInteractableBase : NetworkBehaviour
    {
        public GameObject prefab;

        protected virtual void OnTriggerEnter2D(Collider2D col)
        {
            if (!col.CompareTag("Player")) return; // Make sure its a player that collided with the food

            if (!NetworkManager.Singleton.IsServer) return; // Server will control this trigger

            HandlePlayerEnter();
        }   

        
        protected virtual void HandlePlayerEnter()
        {
            Debug.Log("Object Collided");
        }
    }
}
