using System;
using System.Threading;

namespace lab4.Models
{

    public class Chopstick
    {
        public int Id { get; }
        private bool _isInUse;
        private readonly object _lockObject = new object();
        private int? _heldByPhilosopher;

        public Chopstick(int id)
        {
            Id = id;
            _isInUse = false;
            _heldByPhilosopher = null;
        }


        public bool PickUp(int philosopherId, CancellationToken cancellationToken)
        {
            lock (_lockObject)
            {
                while (_isInUse)
                {
                    if (cancellationToken.IsCancellationRequested)
                        return false;
                    
                    Monitor.Wait(_lockObject, 100);
                }

                if (cancellationToken.IsCancellationRequested)
                    return false;

                _isInUse = true;
                _heldByPhilosopher = philosopherId;
                return true;
            }
        }


        public bool TryPickUp(int philosopherId)
        {
            lock (_lockObject)
            {
                if (_isInUse)
                    return false;

                _isInUse = true;
                _heldByPhilosopher = philosopherId;
                return true;
            }
        }

        public void PutDown(int philosopherId)
        {
            lock (_lockObject)
            {
                if (_heldByPhilosopher == philosopherId)
                {
                    _isInUse = false;
                    _heldByPhilosopher = null;
                    Monitor.PulseAll(_lockObject);
                }
            }
        }


        public bool IsInUse
        {
            get
            {
                lock (_lockObject)
                {
                    return _isInUse;
                }
            }
        }


        public int? HeldByPhilosopher
        {
            get
            {
                lock (_lockObject)
                {
                    return _heldByPhilosopher;
                }
            }
        }

        public override string ToString()
        {
            return $"Chopstick[{Id}] - {(IsInUse ? $"folosit de Filozof {_heldByPhilosopher}" : "disponibil")}";
        }
    }
}
