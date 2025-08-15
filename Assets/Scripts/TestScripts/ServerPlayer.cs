using System;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEditor.PackageManager;
using UnityEngine;

namespace ScorchSoft
{
    public class ServerPlayer : NetworkBehaviour
    {
        private const int BUFFER_SIZE = 1024;

        private StatePayload[] stateBuffer;
        private Queue<InputPayload> inputQueue;

        private ClientPlayer client;

        void Awake()
        {
            client = GetComponent<ClientPlayer>();
        }

        void Start()
        {
            stateBuffer = new StatePayload[BUFFER_SIZE];
            inputQueue = new Queue<InputPayload>();
        }
        private void OnEnable()
        {
            TestTickManager.OnTick += HandleTick;
        }

        private void OnDisable()
        {
            TestTickManager.OnTick -= HandleTick;
        }

        public void OnClientInput(InputPayload inputPayload)
        {
            inputQueue.Enqueue(inputPayload);
        }

        [ClientRpc]
        public void SendToClientRpc(StatePayload statePayload)
        { 
            TestClient.Instance.OnServerMovementState(statePayload);
        }

        void HandleTick(int CurrentTick)
        {
            // Process the input queue
            int bufferIndex = -1;
            while (inputQueue.Count > 0)
            {
                InputPayload inputPayload = inputQueue.Dequeue();

                bufferIndex = inputPayload.tick % BUFFER_SIZE;

                StatePayload statePayload = ProcessMovement(inputPayload);
                stateBuffer[bufferIndex] = statePayload;
            }

            if (bufferIndex != -1)
            {
                SendToClientRpc(stateBuffer[bufferIndex]);
            }
        }

        StatePayload ProcessMovement(InputPayload input)
        {
            // Should always be in sync with same function on Client
            transform.position += input.inputVector * 5f * TestTickManager.TickDeltaTime;

            return new StatePayload()
            {
                tick = input.tick,
                position = transform.position,
            };
        }
    }
}
