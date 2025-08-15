using ScorchSoft;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;


public class TestServer : MonoBehaviour
{
    public static TestServer Instance;

    private const int BUFFER_SIZE = 1024;

    private StatePayload[] stateBuffer;
    private Queue<InputPayload> inputQueue;

    void Awake()
    {
        Instance = this;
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

    IEnumerator SendToClient(StatePayload statePayload)
    {
        yield return new WaitForSeconds(0.02f);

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
            StartCoroutine(SendToClient(stateBuffer[bufferIndex]));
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