using ScorchSoft;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

public class InputPayloadBuffer : TickBuffer<InputPayload>
{
    public InputPayloadBuffer(int bufferSize = 1024) : base(bufferSize) { }
}

public class StatePayloadBuffer : TickBuffer<StatePayload>
{
    public StatePayloadBuffer(int bufferSize = 1024) : base(bufferSize) { }
}


public struct InputPayload : INetworkSerializable
{
    public int tick;
    public Vector3 inputVector;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref tick);
        serializer.SerializeValue(ref inputVector);
    }
}

public struct StatePayload : INetworkSerializable
{
    public int tick;
    public Vector3 position;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref tick);
        serializer.SerializeValue(ref position);
    }
}

public class TestClient : MonoBehaviour
{
    public static TestClient Instance;

    // Share
    private int currentTick;
    private const int BUFFER_SIZE = 1024;

    // Client specific
    private InputPayloadBuffer inputBuffer;
    private StatePayloadBuffer stateBuffer;

    private StatePayload latestServerState;
    private StatePayload lastProcessedState;

    private float horizontalInput;
    private float verticalInput;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        inputBuffer = new InputPayloadBuffer();
        stateBuffer = new StatePayloadBuffer();
    }

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
    }


    private void OnEnable()
    {
        TestTickManager.OnTick += HandleTick;
    }

    private void OnDisable()
    {
        TestTickManager.OnTick -= HandleTick;
    }

    public void OnServerMovementState(StatePayload serverState)
    {
        latestServerState = serverState;
    }

    IEnumerator SendToServer(InputPayload inputPayload)
    {
        yield return new WaitForSeconds(0.02f);

        TestServer.Instance.OnClientInput(inputPayload);
    }

    void HandleTick(int CurrentTick)
    {
        currentTick = CurrentTick;
        if (!latestServerState.Equals(default(StatePayload)) &&
            (lastProcessedState.Equals(default(StatePayload)) ||
            !latestServerState.Equals(lastProcessedState)))
        {
            HandleServerReconciliation();
        }

        int bufferIndex = currentTick % BUFFER_SIZE;

        InputPayload inputPayload = new InputPayload
        {
            tick = currentTick,
            inputVector = new Vector3(horizontalInput, 0, verticalInput)
        };
        inputBuffer.Store(currentTick, inputPayload);

        StatePayload statePayload = ProcessMovement(inputPayload);
        stateBuffer.Store(currentTick, statePayload);

        StartCoroutine(SendToServer(inputPayload));
    }

    StatePayload ProcessMovement(InputPayload input)
    {
        // Should always be in sync with same function on Server
        transform.position += input.inputVector * 5f * TestTickManager.TickDeltaTime;

        return new StatePayload()
        {
            tick = input.tick,
            position = transform.position,
        };
    }

    void HandleServerReconciliation()
    {
        lastProcessedState = latestServerState;

        if (stateBuffer.TryGet(latestServerState.tick, out StatePayload predictedState))
        {
            float error = Vector3.Distance(predictedState.position, latestServerState.position);

            if (error > 0.001f)
            {
                Debug.Log("Reconciliation required");
                transform.position = latestServerState.position;
                stateBuffer.ForceSet(latestServerState.tick, latestServerState);

                int tickToProcess = latestServerState.tick + 1;
                while (tickToProcess < currentTick)
                {
                    if (inputBuffer.TryGet(tickToProcess, out InputPayload replayInput))
                    {
                        StatePayload replayedState = ProcessMovement(replayInput);
                        stateBuffer.Store(tickToProcess, replayedState);
                    }

                    tickToProcess++;
                }
            }
        }
    }
}