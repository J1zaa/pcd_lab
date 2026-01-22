using System;
using System.Threading;
using System.Threading.Tasks;

namespace lab4.Models
{

    public enum PhilosopherState
    {
        Thinking,
        Hungry, 
        Eating
    }

    public class Philosopher
    {
        public int Id { get; }
        public string Name => $"Filozof_{Id}";
        
        private PhilosopherState _state;
        private readonly object _stateLock = new object();
        
        private readonly Chopstick _leftChopstick;
        private readonly Chopstick _rightChopstick;
        
        private Task? _lifeTask;
        private CancellationTokenSource? _cancellationTokenSource;
        
        private int _mealsEaten;
        private int _thinkingCount;
        
        private readonly Action<string> _logAction;
        private readonly Random _random;


        public int MealsEaten => _mealsEaten;
        public int ThinkingCount => _thinkingCount;

        public PhilosopherState State
        {
            get
            {
                lock (_stateLock)
                {
                    return _state;
                }
            }
            private set
            {
                lock (_stateLock)
                {
                    _state = value;
                }
            }
        }

        public Philosopher(int id, Chopstick leftChopstick, Chopstick rightChopstick, Action<string> logAction)
        {
            Id = id;
            _leftChopstick = leftChopstick;
            _rightChopstick = rightChopstick;
            _logAction = logAction;
            _state = PhilosopherState.Thinking;
            _mealsEaten = 0;
            _thinkingCount = 0;
            _random = new Random(id);
        }

        public void Start()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            _lifeTask = Task.Run(() => Live(_cancellationTokenSource.Token));
            Log($"{Name} a început să trăiască (gândește)");
        }


        public async Task StopAsync()
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                
                if (_lifeTask != null)
                {
                    try
                    {
                        await _lifeTask;
                    }
                    catch (OperationCanceledException)
                    {
                    }
                }
                
                _leftChopstick.PutDown(Id);
                _rightChopstick.PutDown(Id);
                
                Log($"{Name} a terminat");
            }
        }

        private void Live(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    Think(cancellationToken);
                    
                    if (cancellationToken.IsCancellationRequested) break;
                    
                    TryToEat(cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        private void Think(CancellationToken cancellationToken)
        {
            State = PhilosopherState.Thinking;
            Interlocked.Increment(ref _thinkingCount);
            Log($"{Name} gândește...");

            int thinkTime = _random.Next(100, 500);
            try
            {
                Task.Delay(thinkTime, cancellationToken).Wait(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (AggregateException ex) when (ex.InnerException is TaskCanceledException)
            {
                throw new OperationCanceledException(cancellationToken);
            }
        }

        private void TryToEat(CancellationToken cancellationToken)
        {
            State = PhilosopherState.Hungry;
            Log($"{Name} e înfometat, încearcă să ia bețișoarele...");

            Chopstick firstChopstick;
            Chopstick secondChopstick;

            if (Id % 2 == 0)
            {
                firstChopstick = _leftChopstick;
                secondChopstick = _rightChopstick;
            }
            else
            {
                firstChopstick = _rightChopstick;
                secondChopstick = _leftChopstick;
            }

            if (!firstChopstick.PickUp(Id, cancellationToken))
                return;
            
            Log($"{Name} a luat bețișorul {firstChopstick.Id}");

            if (!secondChopstick.PickUp(Id, cancellationToken))
            {
                firstChopstick.PutDown(Id);
                Log($"{Name} a pus jos bețișorul {firstChopstick.Id} (nu a putut lua al doilea)");
                return;
            }
            
            Log($"{Name} a luat bețișorul {secondChopstick.Id}");

            Eat(cancellationToken);

            secondChopstick.PutDown(Id);
            firstChopstick.PutDown(Id);
            Log($"{Name} a pus jos bețișoarele {firstChopstick.Id} și {secondChopstick.Id}");
        }


        private void Eat(CancellationToken cancellationToken)
        {
            State = PhilosopherState.Eating;
            Interlocked.Increment(ref _mealsEaten);
            Log($"{Name} MĂNÂNCĂ (masă #{_mealsEaten})");
            

            int eatTime = _random.Next(100, 300);
            try
            {
                Task.Delay(eatTime, cancellationToken).Wait(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (AggregateException ex) when (ex.InnerException is TaskCanceledException)
            {
                throw new OperationCanceledException(cancellationToken);
            }
        }

        private void Log(string message)
        {
            _logAction?.Invoke($"[{DateTime.Now:HH:mm:ss.fff}] {message}");
        }

        public override string ToString()
        {
            return $"{Name}: Stare={State}, Mese={MealsEaten}, Gândiri={ThinkingCount}";
        }
    }
}
