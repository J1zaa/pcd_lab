using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SoLi.Models
{

    public class SyncManager
    {
        private readonly object _lockObject = new object();
        private readonly SemaphoreSlim _semaphore;
        private readonly ConcurrentQueue<string> _logMessages;
        private readonly int[] _available;
        private readonly int[,] _allocation;
        private readonly int[,] _max;
        private readonly int[,] _need;
        private readonly bool[] _finished;
        private readonly int _processCount;
        private readonly int _resourceCount;
        private bool _isRunning;
        private CancellationTokenSource _cts;

        public event Action<string> OnLogMessage;
        public event Action<int, string> OnProcessStateChanged;
        public event Action<bool, List<int>> OnSimulationComplete;

        public SyncManager(BankerBase bankerState)
        {
            _processCount = BankerBase.ProcessCount;
            _resourceCount = BankerBase.ResourceCount;
            _semaphore = new SemaphoreSlim(1, 1);
            _logMessages = new ConcurrentQueue<string>();

            // Copiem matricele
            _available = new int[_resourceCount];
            _allocation = new int[_processCount, _resourceCount];
            _max = new int[_processCount, _resourceCount];
            _need = new int[_processCount, _resourceCount];
            _finished = new bool[_processCount];

            Array.Copy(bankerState.Available, _available, _resourceCount);
            Array.Copy(bankerState.Allocation, _allocation, _processCount * _resourceCount);
            Array.Copy(bankerState.Max, _max, _processCount * _resourceCount);
            Array.Copy(bankerState.Need, _need, _processCount * _resourceCount);
        }

        public List<string> GetLogs()
        {
            return new List<string>(_logMessages);
        }

        private void Log(string message)
        {
            var timestampedMessage = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
            _logMessages.Enqueue(timestampedMessage);
            OnLogMessage?.Invoke(timestampedMessage);
        }


        public async Task<(bool Success, List<int> Sequence, List<string> Logs)> RunSimulationAsync(int delayMs = 500)
        {
            if (_isRunning)
            {
                return (false, new List<int>(), new List<string> { "Simularea este deja în execuție!" });
            }

            _isRunning = true;
            _cts = new CancellationTokenSource();
            var safeSequence = new List<int>();

            Log($"=== ÎNCEPE SIMULAREA CU FIRE DE EXECUȚIE ===");
            Log($"Procese: {_processCount}, Resurse: {_resourceCount}");
            Log($"Available inițial: [{string.Join(", ", _available)}]");
            Log($"Delay între pași: {delayMs}ms");

            try
            {
                var tasks = new List<Task>();

                // Creăm un task pentru fiecare proces
                for (int i = 0; i < _processCount; i++)
                {
                    int processId = i;
                    var task = Task.Run(async () =>
                    {
                        await ProcessThread(processId, safeSequence, delayMs, _cts.Token);
                    }, _cts.Token);
                    tasks.Add(task);
                }

                // Așteptăm finalizarea tuturor proceselor sau timeout
                var timeoutTask = Task.Delay(TimeSpan.FromSeconds(30), _cts.Token);
                var allTasks = Task.WhenAll(tasks);

                var completedTask = await Task.WhenAny(allTasks, timeoutTask);

                if (completedTask == timeoutTask)
                {
                    Log("TIMEOUT! Simularea a fost oprită.");
                    _cts.Cancel();
                }
            }
            catch (OperationCanceledException)
            {
                Log("Simularea a fost anulată.");
            }
            catch (Exception ex)
            {
                Log($"Eroare: {ex.Message}");
            }
            finally
            {
                _isRunning = false;
            }

            bool allFinished = Array.TrueForAll(_finished, f => f);
            
            if (allFinished)
            {
                Log($"=== SIMULARE COMPLETĂ - STARE SIGURĂ ===");
                Log($"Secvența safe: <{string.Join(", ", safeSequence.ConvertAll(p => $"P{p}"))}>");
            }
            else
            {
                Log($"=== SIMULARE COMPLETĂ - STARE NESIGURĂ (DEADLOCK) ===");
                var unfinished = new List<int>();
                for (int i = 0; i < _processCount; i++)
                {
                    if (!_finished[i]) unfinished.Add(i);
                }
                Log($"Procese blocate: {string.Join(", ", unfinished.ConvertAll(p => $"P{p}"))}");
            }

            OnSimulationComplete?.Invoke(allFinished, safeSequence);
            return (allFinished, safeSequence, GetLogs());
        }

        private async Task ProcessThread(int processId, List<int> safeSequence, int delayMs, CancellationToken token)
        {
            Log($"P{processId}: Thread pornit (ThreadId: {Thread.CurrentThread.ManagedThreadId})");
            OnProcessStateChanged?.Invoke(processId, "WAITING");

            int attempts = 0;
            const int maxAttempts = 50;

            while (!_finished[processId] && attempts < maxAttempts && !token.IsCancellationRequested)
            {
                attempts++;
                
                // Încearcă să obțină lock-ul
                await _semaphore.WaitAsync(token);
                try
                {
                    // Verifică dacă poate fi executat
                    bool canExecute = true;
                    var needStr = new List<string>();
                    var availStr = new List<string>();

                    for (int j = 0; j < _resourceCount; j++)
                    {
                        needStr.Add(_need[processId, j].ToString());
                        availStr.Add(_available[j].ToString());
                        
                        if (_need[processId, j] > _available[j])
                        {
                            canExecute = false;
                        }
                    }

                    if (canExecute)
                    {
                        Log($"P{processId}: Need[{string.Join(",", needStr)}] <= Available[{string.Join(",", availStr)}] → EXECUȚIE");
                        OnProcessStateChanged?.Invoke(processId, "RUNNING");

                        // Simulează timpul de execuție
                        await Task.Delay(delayMs, token);

                        // Eliberează resursele
                        for (int j = 0; j < _resourceCount; j++)
                        {
                            _available[j] += _allocation[processId, j];
                        }

                        _finished[processId] = true;
                        lock (safeSequence)
                        {
                            safeSequence.Add(processId);
                        }

                        Log($"P{processId}: TERMINAT. Available = [{string.Join(", ", _available)}]");
                        OnProcessStateChanged?.Invoke(processId, "FINISHED");
                    }
                    else
                    {
                        Log($"P{processId}: Need[{string.Join(",", needStr)}] > Available[{string.Join(",", availStr)}] → AȘTEAPTĂ (încercare {attempts})");
                    }
                }
                finally
                {
                    _semaphore.Release();
                }

                if (!_finished[processId])
                {
                    // Așteaptă înainte de următoarea încercare
                    await Task.Delay(delayMs / 2, token);
                }
            }

            if (!_finished[processId])
            {
                Log($"P{processId}: BLOCAT - nu poate fi executat (deadlock)");
                OnProcessStateChanged?.Invoke(processId, "BLOCKED");
            }
        }

        public void StopSimulation()
        {
            _cts?.Cancel();
            Log("Simularea oprită de utilizator.");
        }

        public static async Task<(bool Passed, string Message)> RunTestAsync()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("=== TEST SYNC MANAGER ===\n");

            // Test cu stare stabilă
            sb.AppendLine("--- Test 1: Stare Stabilă ---");
            var stableState = new StableState();
            var syncManager1 = new SyncManager(stableState);
            var (success1, sequence1, logs1) = await syncManager1.RunSimulationAsync(100);
            
            foreach (var log in logs1)
            {
                sb.AppendLine(log);
            }

            if (success1)
            {
                sb.AppendLine("\n✓ Test 1 PASSED: Simularea cu stare stabilă a reușit");
            }
            else
            {
                sb.AppendLine("\n✗ Test 1 FAILED: Simularea cu stare stabilă ar trebui să reușească");
                return (false, sb.ToString());
            }

            sb.AppendLine("\n--- Test 2: Stare Nestabilă ---");
            var unstableState = new UnstableState();
            var syncManager2 = new SyncManager(unstableState);
            var (success2, sequence2, logs2) = await syncManager2.RunSimulationAsync(100);

            foreach (var log in logs2)
            {
                sb.AppendLine(log);
            }

            if (!success2)
            {
                sb.AppendLine("\n✓ Test 2 PASSED: Simularea cu stare nestabilă a detectat deadlock");
            }
            else
            {
                sb.AppendLine("\n✗ Test 2 FAILED: Simularea ar trebui să detecteze deadlock");
                return (false, sb.ToString());
            }

            sb.AppendLine("\n=== TOATE TESTELE AU TRECUT ===");
            return (true, sb.ToString());
        }
    }
}
