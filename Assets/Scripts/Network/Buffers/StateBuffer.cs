using System.Collections.Generic;
using System.Linq;


namespace ScorchSoft { 
    public class StateBuffer
    {
        private Dictionary<int, TickStatePayload> stateBuffer = new();
        private readonly Queue<int> tickQueue = new();
        private int maxSize = 200;

        public void StoreState(int tick, TickStatePayload state)
        {
            if (!stateBuffer.ContainsKey(tick))
            {
                tickQueue.Enqueue(tick);
            }
            stateBuffer[tick] = state;

            // Remove old states if buffer exceeds size
            while (tickQueue.Count > maxSize)
            {
                int oldestTick = tickQueue.Dequeue();
                stateBuffer.Remove(oldestTick);
            }
        }

        public TickStatePayload GetState(int tick)
        {
            return stateBuffer.TryGetValue(tick, out var state) ? state : default;
        }

        public void ClearBefore(int tick)
        {
            foreach (var key in stateBuffer.Keys.Where(k => k < tick).ToList())
            {
                stateBuffer.Remove(key);
            }
        }
    }
}