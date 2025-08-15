using UnityEngine;
using System;
using ScorchSoft;
using Unity.Netcode;

namespace ScorchSoft
{
    public class TickManager : NetworkBehaviour
    {
        public static TickManager Instance { get; private set; }

        public const int TICK_RATE = 60; // 60 ticks per second
        public static float TickDeltaTime => 1f / TICK_RATE;
        public float TickInterval => 1f / TICK_RATE;
        private float tickTimer = 0f;
        
        public static event Action<int> OnTick;
        public static event Action<int> OnServerTick;
        public static event Action<int> OnClientTick;
        public static int CurrentTick { get; private set; } = 0;
        public static int ServerTick { get; private set; } = 0;
        public static int ClientTick { get; private set; } = 0;


        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            tickTimer += Time.deltaTime;

            while (tickTimer >= TickInterval)
            {
                tickTimer -= TickInterval;
                OnTick?.Invoke(CurrentTick);
                CurrentTick++;

                if (IsServer)
                {
                    TickServer();
                }

                if (IsClient && !IsServer) 
                {
                    TickClient();
                }
            }
        }

        private void TickClient()
        {
            OnClientTick?.Invoke(ClientTick);
            //Debug.Log($"Client Tick: {ClientTick}");
            ClientTick++;
        }

        private void TickServer()
        {
            OnServerTick?.Invoke(ServerTick);
            //Debug.Log($"Server Tick: {ServerTick}");
            ServerTick++;
        }
    }
}