namespace lab2.Models
{
    public class Producer
    {
        private readonly string _name;
        private readonly Deposit _deposit;
        private readonly Action<string> _logAction;
        private readonly Random _random;
        private static int _currentOddNumber = 1;
        private static readonly object _oddLock = new object();

        public Producer(string name, Deposit deposit, Action<string> logAction)
        {
            _name = name;
            _deposit = deposit;
            _logAction = logAction;
            _random = new Random();
        }

        private int[] GenerateOddNumbers()
        {
            lock (_oddLock)
            {
                int[] numbers = new int[2];
                numbers[0] = _currentOddNumber;
                _currentOddNumber += 2;
                numbers[1] = _currentOddNumber;
                _currentOddNumber += 2;
                return numbers;
            }
        }


        public async Task RunAsync(Func<int> getProducedCount, Func<int> getTotalToProcess, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                if (getProducedCount() >= getTotalToProcess())
                {
                    _logAction($"[{_name}] Oprire - s-au produs toate obiectele necesare.");
                    break;
                }

                int[] items = GenerateOddNumbers();
                bool success = await _deposit.ProduceAsync(items, _name, ct);

                if (success)
                {
                    await Task.Delay(_random.Next(100, 300), ct);
                }
                else
                {
                    await Task.Delay(50, ct);
                }
            }
        }

        public static void ResetOddCounter()
        {
            lock (_oddLock)
            {
                _currentOddNumber = 1;
            }
        }
    }
}
