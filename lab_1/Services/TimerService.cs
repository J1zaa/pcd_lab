using System.Timers;
using Timer = System.Timers.Timer;

namespace lab_1.Services
{
    public class TimerService
    {
        private List<string> _messages = new List<string>();
        private readonly object _lock = new object();

        private Timer? _intervalTimer;

        private Timer? _specificTimeTimer;

        private Timer? _periodicTimer;

        private Timer? _anonymousTimer;

        public TimerService()
        {
            AddMessage("Serviciul de timere a fost inițializat.");
        }

        private void AddMessage(string message)
        {
            lock (_lock)
            {
                string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
                _messages.Add($"[{timestamp}] {message}");
                if (_messages.Count > 50)
                {
                    _messages.RemoveAt(0);
                }
            }
        }

        public List<string> GetMessages()
        {
            lock (_lock)
            {
                return new List<string>(_messages);
            }
        }

        public void ClearMessages()
        {
            lock (_lock)
            {
                _messages.Clear();
                AddMessage("Mesajele au fost șterse.");
            }
        }
        public void StartIntervalTimer(int milliseconds)
        {
            StopIntervalTimer();

            _intervalTimer = new Timer(milliseconds);
            _intervalTimer.AutoReset = false;
            _intervalTimer.Elapsed += IntervalTimer_Elapsed;
            _intervalTimer.Start();

            AddMessage($"TIMER INTERVAL: Pornit - va reacționa după {milliseconds}ms");
        }

        private void IntervalTimer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            AddMessage("TIMER INTERVAL: ✓ A reacționat după intervalul specificat!");
            _intervalTimer?.Dispose();
            _intervalTimer = null;
        }

        public void StopIntervalTimer()
        {
            if (_intervalTimer != null)
            {
                _intervalTimer.Stop();
                _intervalTimer.Dispose();
                _intervalTimer = null;
                AddMessage("TIMER INTERVAL: Oprit manual");
            }
        }

        public void StartSpecificTimeTimer(TimeSpan targetTime)
        {
            StopSpecificTimeTimer();

            DateTime now = DateTime.Now;
            DateTime targetDateTime = now.Date.Add(targetTime);

            if (targetDateTime <= now)
            {
                targetDateTime = targetDateTime.AddDays(1);
            }

            double interval = (targetDateTime - now).TotalMilliseconds;

            _specificTimeTimer = new Timer(interval);
            _specificTimeTimer.AutoReset = false;
            _specificTimeTimer.Elapsed += SpecificTimeTimer_Elapsed;
            _specificTimeTimer.Start();

            AddMessage($"TIMER TIMP SPECIFIC: Pornit - va reacționa la ora {targetTime:hh\\:mm\\:ss}");
        }

        private void SpecificTimeTimer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            AddMessage("TIMER TIMP SPECIFIC: ✓ A reacționat la timpul specificat!");
            _specificTimeTimer?.Dispose();
            _specificTimeTimer = null;
        }

        public void StopSpecificTimeTimer()
        {
            if (_specificTimeTimer != null)
            {
                _specificTimeTimer.Stop();
                _specificTimeTimer.Dispose();
                _specificTimeTimer = null;
                AddMessage("TIMER TIMP SPECIFIC: Oprit manual");
            }
        }
        public void StartPeriodicTimer(int periodMilliseconds)
        {
            StopPeriodicTimer();

            _periodicTimer = new Timer(periodMilliseconds);
            _periodicTimer.AutoReset = true;
            _periodicTimer.Elapsed += PeriodicTimer_Elapsed;
            _periodicTimer.Start();

            AddMessage($"TIMER PERIODIC: Pornit - va reacționa la fiecare {periodMilliseconds}ms");
        }

        private int _periodicCount = 0;
        private void PeriodicTimer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            _periodicCount++;
            AddMessage($"TIMER PERIODIC: ✓ Reacție #{_periodicCount}");
        }

        public void StopPeriodicTimer()
        {
            if (_periodicTimer != null)
            {
                _periodicTimer.Stop();
                _periodicTimer.Dispose();
                _periodicTimer = null;
                _periodicCount = 0;
                AddMessage("TIMER PERIODIC: Oprit manual");
            }
        }

        public void StartAnonymousTimer(int milliseconds)
        {
            StopAnonymousTimer();

            _anonymousTimer = new Timer(milliseconds);
            _anonymousTimer.AutoReset = true;
            int count = 0;
            _anonymousTimer.Elapsed += (sender, args) =>
            {
                count++;
                AddMessage($"TIMER ANONIM (lambda): Execuție #{count} - Folosind expresie lambda!");
            };

            _anonymousTimer.Start();
            AddMessage($"TIMER ANONIM: Pornit cu clasă anonimă (lambda) - perioadă {milliseconds}ms");
        }

        public void StopAnonymousTimer()
        {
            if (_anonymousTimer != null)
            {
                _anonymousTimer.Stop();
                _anonymousTimer.Dispose();
                _anonymousTimer = null;
                AddMessage("TIMER ANONIM: Oprit manual");
            }
        }

        public void StopAllTimers()
        {
            StopIntervalTimer();
            StopSpecificTimeTimer();
            StopPeriodicTimer();
            StopAnonymousTimer();
            AddMessage("=== Toate timerele au fost oprite ===");
        }
    }
}
