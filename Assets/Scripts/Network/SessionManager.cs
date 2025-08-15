using ScorchSoft;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ScorchSoft
{
    public class SessionManager : MonoBehaviour
    {
        private static SessionManager instance;
        [Header("Active Players In Session")]
        public List<PlayerManager> players = new List<PlayerManager>();

        public static SessionManager Instance { get => instance; set => instance = value; }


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

        public void AddPlayerToActivePlayerList(PlayerManager player)
        {
            // CHECK THE LIST, IF IT DOES NOT ALREADLY CONTAIN A PLAYER ADD THEM
            if (!players.Contains(player))
            {
                players.Add(player);
            }

            // CHECK THE LIST FOR NULL SLOTS AND REMOVE THEM
            for (int i = players.Count - 1; i > -1; i--)
            {
                if (players[i] == null)
                {
                    players.RemoveAt(i);
                }
            }
        }

        public void RemovePlayerFromActivePlayersList(PlayerManager player)
        {
            // CHECK THE LIST, IF ALREADLY CONTAINS THE PLAYER, DELETE THEM
            if (players.Contains(player))
            {
                players.Remove(player);
            }

            // CHECK THE LIST FOR NULL SLOTS AND REMOVE THEM
            for (int i = players.Count - 1; i > -1; i--)
            {
                if (players[i] == null)
                {
                    players.RemoveAt(i);
                }
            }
        }
    }
}