namespace lab2.Models
{

    public class Consumer
    {
        private readonly string _name;
        private readonly Deposit _deposit;
        private readonly Action<string> _logAction;
        private readonly Random _random;

        public Consumer(string name, Deposit deposit, Action<string> logAction)
        {
            _name = name;
            _deposit = deposit;
            _logAction = logAction;
            _random = new Random();
        }


        public async Task RunAsync(Func<int> getConsumedCount, Func<int> getTotalToProcess, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                if (getConsumedCount() >= getTotalToProcess())
                {
                    _logAction($"[{_name}] Oprire - s-au consumat toate obiectele necesare.");
                    break;
                }

                int[]? items = await _deposit.ConsumeAsync(2, _name, ct);

                if (items != null)
                {
                    await Task.Delay(_random.Next(150, 400), ct);
                }
                else
                {
 
                    await Task.Delay(50, ct);
                }
            }
        }
    }
}
