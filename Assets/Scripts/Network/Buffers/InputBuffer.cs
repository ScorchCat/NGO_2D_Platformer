using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ScorchSoft {
    public class InputBuffer
    {
        private Dictionary<int, TickInputPayload> buffer = new();
        private readonly Queue<int> tickQueue = new();
        private int maxSize = 200;

        public void StoreInput(int tick, TickInputPayload input)
        {
            if (!buffer.ContainsKey(input.Tick))
            {
                tickQueue.Enqueue(input.Tick);
            }
            buffer[tick] = input;

            // GET RID IF WE HAVE TO MANY
            while (tickQueue.Count > maxSize)
            {
                int oldestTick = tickQueue.Dequeue();
                buffer.Remove(oldestTick);
            }
        }

        public TickInputPayload GetInput(int tick)
        {
            return buffer.TryGetValue(tick, out var input) ? input : default;
        }

        public void ClearBefore(int tick)
        {
            // Optional: cleanup old ticks to prevent memory buildup
            foreach (var key in buffer.Keys.Where(k => k < tick).ToList())
            {
                buffer.Remove(key);
            }
        }
    }
}
