using System;

public abstract class TickBuffer<T>
{
    private readonly T[] buffer;
    private readonly int[] tickBuffer;

    protected readonly int BufferSize;

    protected TickBuffer(int bufferSize = 1024)
    {
        BufferSize = bufferSize;
        buffer = new T[BufferSize];
        tickBuffer = new int[BufferSize];
    }

    public void Store(int tick, T data)
    {
        int index = tick % BufferSize;
        tickBuffer[index] = tick;
        buffer[index] = data;
    }

    public bool TryGet(int tick, out T data)
    {
        int index = tick % BufferSize;
        if (tickBuffer[index] == tick)
        {
            data = buffer[index];
            return true;
        }

        data = default;
        return false;
    }

    public void ForceSet(int tick, T data)
    {
        Store(tick, data);
    }

}
