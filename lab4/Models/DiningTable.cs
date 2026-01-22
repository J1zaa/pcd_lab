using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace lab4.Models
{

    public class DiningTable
    {
        private readonly int _numberOfPhilosophers;
        private readonly List<Philosopher> _philosophers;
        private readonly List<Chopstick> _chopsticks;
        private readonly ConcurrentQueue<string> _logQueue;
        private readonly object _logLock = new object();
        private readonly string _logFilePath;
        
        private bool _isRunning;
        private StreamWriter? _logWriter;
        private DateTime _startTime;
        private Task? _logTask;
        private CancellationTokenSource? _logCancellation;

        public int NumberOfPhilosophers => _numberOfPhilosophers;
        public bool IsRunning => _isRunning;
        public IReadOnlyList<Philosopher> Philosophers => _philosophers.AsReadOnly();
        public IReadOnlyList<Chopstick> Chopsticks => _chopsticks.AsReadOnly();

        public DiningTable(int numberOfPhilosophers)
        {
            _numberOfPhilosophers = numberOfPhilosophers;
            _philosophers = new List<Philosopher>(numberOfPhilosophers);
            _chopsticks = new List<Chopstick>(numberOfPhilosophers);
            _logQueue = new ConcurrentQueue<string>();
            _isRunning = false;

            string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            Directory.CreateDirectory(logDirectory);
            _logFilePath = Path.Combine(logDirectory, $"dining_philosophers_{DateTime.Now:yyyyMMdd_HHmmss}.log");

            InitializeTable();
        }


        private void InitializeTable()
        {
            for (int i = 0; i < _numberOfPhilosophers; i++)
            {
                _chopsticks.Add(new Chopstick(i));
            }

            for (int i = 0; i < _numberOfPhilosophers; i++)
            {
                var leftChopstick = _chopsticks[i];
                var rightChopstick = _chopsticks[(i + 1) % _numberOfPhilosophers];
                
                var philosopher = new Philosopher(i, leftChopstick, rightChopstick, Log);
                _philosophers.Add(philosopher);
            }

            Log($"Masa a fost inițializată cu {_numberOfPhilosophers} filozofi și {_numberOfPhilosophers} bețișoare");
        }

        public void Start()
        {
            if (_isRunning) return;

            _isRunning = true;
            _startTime = DateTime.Now;

            _logWriter = new StreamWriter(_logFilePath, append: true, encoding: Encoding.UTF8);
            _logWriter.AutoFlush = true;

            Log($"=== SIMULARE PORNITĂ: {_numberOfPhilosophers} filozofi ===");
            Log($"Fișier log: {_logFilePath}");

            _logCancellation = new CancellationTokenSource();
            _logTask = Task.Run(() => ProcessLogQueue(_logCancellation.Token));

            foreach (var philosopher in _philosophers)
            {
                philosopher.Start();
            }
        }


        public async Task StopAsync()
        {
            if (!_isRunning) return;

            Log("=== OPRIRE SIMULARE ===");

            var stopTasks = _philosophers.Select(p => p.StopAsync()).ToArray();
            await Task.WhenAll(stopTasks);

            var duration = DateTime.Now - _startTime;
            Log($"Durată totală: {duration.TotalSeconds:F2} secunde");

            LogStatistics();

            _isRunning = false;

            if (_logCancellation != null)
            {
                _logCancellation.Cancel();
                if (_logTask != null)
                {
                    try { await _logTask; } catch { }
                }
            }

            ProcessRemainingLogs();
            _logWriter?.Close();
            _logWriter = null;
        }

        private void Log(string message)
        {
            _logQueue.Enqueue(message);
        }


        private void ProcessLogQueue(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                while (_logQueue.TryDequeue(out string? message))
                {
                    lock (_logLock)
                    {
                        _logWriter?.WriteLine(message);
                    }
                }
                Thread.Sleep(50);
            }
        }


        private void ProcessRemainingLogs()
        {
            while (_logQueue.TryDequeue(out string? message))
            {
                _logWriter?.WriteLine(message);
            }
        }


        private void LogStatistics()
        {
            Log("=== STATISTICI FINALE ===");
            
            int totalMeals = 0;
            int minMeals = int.MaxValue;
            int maxMeals = 0;
            
            foreach (var philosopher in _philosophers)
            {
                totalMeals += philosopher.MealsEaten;
                minMeals = Math.Min(minMeals, philosopher.MealsEaten);
                maxMeals = Math.Max(maxMeals, philosopher.MealsEaten);
            }

            double avgMeals = (double)totalMeals / _numberOfPhilosophers;

            Log($"Total mese servite: {totalMeals}");
            Log($"Media meselor per filozof: {avgMeals:F2}");
            Log($"Min mese: {minMeals}, Max mese: {maxMeals}");
            Log($"Diferența (max-min): {maxMeals - minMeals} (indicator de echitate)");
        }


        public List<string> GetRecentLogs(int count = 100)
        {
            var logs = new List<string>();
            
            if (File.Exists(_logFilePath))
            {
                try
                {
                    var allLines = File.ReadAllLines(_logFilePath);
                    logs = allLines.TakeLast(count).ToList();
                }
                catch
                {
                }
            }
            
            return logs;
        }


        public List<PhilosopherStatus> GetPhilosophersStatus()
        {
            return _philosophers.Select(p => new PhilosopherStatus
            {
                Id = p.Id,
                Name = p.Name,
                State = p.State.ToString(),
                MealsEaten = p.MealsEaten,
                ThinkingCount = p.ThinkingCount
            }).ToList();
        }

        public List<ChopstickStatus> GetChopsticksStatus()
        {
            return _chopsticks.Select(c => new ChopstickStatus
            {
                Id = c.Id,
                IsInUse = c.IsInUse,
                HeldByPhilosopher = c.HeldByPhilosopher
            }).ToList();
        }

        public string LogFilePath => _logFilePath;
    }


    public class PhilosopherStatus
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string State { get; set; } = "";
        public int MealsEaten { get; set; }
        public int ThinkingCount { get; set; }
    }

    public class ChopstickStatus
    {
        public int Id { get; set; }
        public bool IsInUse { get; set; }
        public int? HeldByPhilosopher { get; set; }
    }
}
