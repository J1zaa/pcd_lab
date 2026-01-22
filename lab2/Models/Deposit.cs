using System.Collections.Concurrent;

namespace lab2.Models
{
    public class Deposit
    {
        private readonly Queue<int> _buffer;
        private readonly int _capacity;
        private readonly object _lock = new object();
        
        private readonly SemaphoreSlim _emptySlots;
        private readonly SemaphoreSlim _filledSlots;
        
        private readonly Action<string> _logAction;
        private readonly Action<int>? _onProduced;
        private readonly Action<int>? _onConsumed;

        public Deposit(int capacity, Action<string> logAction, Action<int>? onProduced = null, Action<int>? onConsumed = null)
        {
            _capacity = capacity;
            _buffer = new Queue<int>();
            _emptySlots = new SemaphoreSlim(capacity, capacity);
            _filledSlots = new SemaphoreSlim(0, capacity);
            _logAction = logAction;
            _onProduced = onProduced;
            _onConsumed = onConsumed;
        }

        public async Task<bool> ProduceAsync(int[] items, string producerName, CancellationToken ct)
        {
            try
            {
                for (int i = 0; i < items.Length; i++)
                {
                    bool acquired = await _emptySlots.WaitAsync(100, ct);
                    if (!acquired)
                    {
                        for (int j = 0; j < i; j++)
                        {
                            _emptySlots.Release();
                        }
                        _logAction($"[{producerName}] DEPOZITUL E PLIN! Nu pot produce {items.Length} obiecte.");
                        return false;
                    }
                }

                lock (_lock)
                {
                    foreach (var item in items)
                    {
                        _buffer.Enqueue(item);
                    }
                    _logAction($"[{producerName}] Produs: [{string.Join(", ", items)}] | Depozit: [{string.Join(", ", _buffer)}] ({_buffer.Count}/{_capacity})");
                }

                for (int i = 0; i < items.Length; i++)
                {
                    _filledSlots.Release();
                }

                _onProduced?.Invoke(items.Length);
                return true;
            }
            catch (OperationCanceledException)
            {
                return false;
            }
        }

        public async Task<int[]?> ConsumeAsync(int count, string consumerName, CancellationToken ct)
        {
            try
            {
                for (int i = 0; i < count; i++)
                {
                    bool acquired = await _filledSlots.WaitAsync(100, ct);
                    if (!acquired)
                    {
                        for (int j = 0; j < i; j++)
                        {
                            _filledSlots.Release();
                        }
                        _logAction($"[{consumerName}] DEPOZITUL E GOL! Nu pot consuma {count} obiecte.");
                        return null;
                    }
                }

                int[] items = new int[count];
                lock (_lock)
                {
                    for (int i = 0; i < count; i++)
                    {
                        items[i] = _buffer.Dequeue();
                    }
                    _logAction($"[{consumerName}] Consumat: [{string.Join(", ", items)}] | Depozit: [{string.Join(", ", _buffer)}] ({_buffer.Count}/{_capacity})");
                }

                for (int i = 0; i < count; i++)
                {
                    _emptySlots.Release();
                }

                _onConsumed?.Invoke(count);
                return items;
            }
            catch (OperationCanceledException)
            {
                return null;
            }
        }

        public int Count
        {
            get
            {
                lock (_lock)
                {
                    return _buffer.Count;
                }
            }
        }
    }
}
