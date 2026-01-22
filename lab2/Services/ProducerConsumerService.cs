using lab2.Models;
using System.Collections.Concurrent;

namespace lab2.Services
{
    /// <summary>
    /// Serviciu care gestionează simularea Producător-Consumator
    /// X = 2 producători, Y = 4 consumatori, Z = 47 obiecte, D = 7 capacitate depozit
    /// </summary>
    public class ProducerConsumerService
    {
        private const int X = 2;  // Număr producători
        private const int Y = 4;  // Număr consumatori
        private const int Z = 47; // Total obiecte de produs/consumat
        private const int D = 7;  // Capacitate depozit

        private CancellationTokenSource? _cts;
        private readonly ConcurrentQueue<string> _logs = new();
        private int _producedCount = 0;
        private int _consumedCount = 0;
        private bool _isRunning = false;
        private Deposit? _deposit;

        public bool IsRunning => _isRunning;

        private void Log(string message)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            _logs.Enqueue($"[{timestamp}] {message}");
        }

        public async Task StartAsync()
        {
            if (_isRunning) return;

            _isRunning = true;
            _producedCount = 0;
            _consumedCount = 0;
            _cts = new CancellationTokenSource();
            
            Producer.ResetOddCounter();

            while (_logs.TryDequeue(out _)) { }

            Log("========================================");
            Log("SIMULAREA A ÎNCEPUT");
            Log($"Parametri: X={X} producători, Y={Y} consumatori");
            Log($"Z={Z} obiecte total, D={D} capacitate depozit");
            Log($"Tip obiecte: Numere impare");
            Log($"Fiecare producător produce 2 obiecte");
            Log($"Fiecare consumator consumă 2 obiecte");
            Log("========================================");

            _deposit = new Deposit(D, Log, IncrementProduced, IncrementConsumed);

            var tasks = new List<Task>();

            for (int i = 1; i <= X; i++)
            {
                var producer = new Producer($"Producător-{i}", _deposit, Log);
                tasks.Add(Task.Run(() => RunProducerAsync(producer, _cts.Token)));
            }

            for (int i = 1; i <= Y; i++)
            {
                var consumer = new Consumer($"Consumator-{i}", _deposit, Log);
                tasks.Add(Task.Run(() => RunConsumerAsync(consumer, _cts.Token)));
            }

            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.WhenAll(tasks);
                }
                catch (OperationCanceledException)
                {
                    Log("Simularea a fost oprită manual.");
                }
                finally
                {
                    Log("========================================");
                    Log($"REZULTATE FINALE:");
                    Log($"Produse: {_producedCount} obiecte");
                    Log($"Consumate: {_consumedCount} obiecte");
                    Log("SIMULAREA S-A TERMINAT");
                    Log("========================================");
                    _isRunning = false;
                }
            });
        }

        private async Task RunProducerAsync(Producer producer, CancellationToken ct)
        {
            await producer.RunAsync(
                () => _producedCount,
                () => Z,
                ct
            );
        }

        private async Task RunConsumerAsync(Consumer consumer, CancellationToken ct)
        {
            await consumer.RunAsync(
                () => _consumedCount,
                () => Z,
                ct
            );
        }

        public void IncrementProduced(int count)
        {
            Interlocked.Add(ref _producedCount, count);
        }

        public void IncrementConsumed(int count)
        {
            Interlocked.Add(ref _consumedCount, count);
        }

        public void Stop()
        {
            _cts?.Cancel();
        }

        public List<string> GetLogs(int fromIndex = 0)
        {
            return _logs.Skip(fromIndex).ToList();
        }

        public int GetLogCount() => _logs.Count;

        public object GetStatus()
        {
            return new
            {
                isRunning = _isRunning,
                producedCount = _producedCount,
                consumedCount = _consumedCount,
                totalRequired = Z,
                depositCapacity = D,
                producersCount = X,
                consumersCount = Y
            };
        }
    }
}
