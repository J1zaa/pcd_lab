using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace lab4.Models
{

    public class DiningPhilosophersTests
    {
        private readonly List<string> _testResults;
        private readonly string _testLogPath;

        public DiningPhilosophersTests()
        {
            _testResults = new List<string>();
            string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            Directory.CreateDirectory(logDirectory);
            _testLogPath = Path.Combine(logDirectory, $"tests_{DateTime.Now:yyyyMMdd_HHmmss}.log");
        }


        public async Task<TestReport> RunAllTestsAsync()
        {
            _testResults.Clear();
            var report = new TestReport { StartTime = DateTime.Now };

            Log("=== ÎNCEPERE SUITE DE TESTE ===");
            Log($"Data: {DateTime.Now}");
            Log("");

            await RunChopstickTestsAsync(report);

            await RunPhilosopherTestsAsync(report);

            await RunIntegrationTestAsync(report);

            report.EndTime = DateTime.Now;
            report.LogFilePath = _testLogPath;

            Log("");
            Log("=== SUMAR TESTE ===");
            Log($"Total: {report.TotalTests}, Trecute: {report.PassedTests}, Eșuate: {report.FailedTests}");
            Log($"Durată: {(report.EndTime - report.StartTime).TotalMilliseconds:F0}ms");

            await File.WriteAllLinesAsync(_testLogPath, _testResults, Encoding.UTF8);

            return report;
        }

        private async Task RunChopstickTestsAsync(TestReport report)
        {
            Log("--- TESTE CHOPSTICK ---");

            await RunTestAsync("Chopstick_Create", () =>
            {
                var chopstick = new Chopstick(5);
                Assert(chopstick.Id == 5, "ID-ul trebuie să fie 5");
                Assert(!chopstick.IsInUse, "Bețișorul trebuie să fie disponibil inițial");
                Assert(chopstick.HeldByPhilosopher == null, "Nimeni nu trebuie să țină bețișorul inițial");
                return true;
            }, report);

            await RunTestAsync("Chopstick_TryPickUp", () =>
            {
                var chopstick = new Chopstick(1);
                bool result = chopstick.TryPickUp(10);
                Assert(result, "Trebuie să poată lua bețișorul");
                Assert(chopstick.IsInUse, "Bețișorul trebuie să fie în folosință");
                Assert(chopstick.HeldByPhilosopher == 10, "Bețișorul trebuie să fie ținut de filozoful 10");
                return true;
            }, report);

            await RunTestAsync("Chopstick_TryPickUp_WhenOccupied", () =>
            {
                var chopstick = new Chopstick(1);
                chopstick.TryPickUp(10);
                bool result = chopstick.TryPickUp(20);
                Assert(!result, "Nu trebuie să poată lua bețișorul ocupat");
                Assert(chopstick.HeldByPhilosopher == 10, "Bețișorul trebuie să fie încă ținut de filozoful 10");
                return true;
            }, report);

            await RunTestAsync("Chopstick_PutDown", () =>
            {
                var chopstick = new Chopstick(1);
                chopstick.TryPickUp(10);
                chopstick.PutDown(10);
                Assert(!chopstick.IsInUse, "Bețișorul trebuie să fie disponibil după PutDown");
                Assert(chopstick.HeldByPhilosopher == null, "Nimeni nu trebuie să țină bețișorul");
                return true;
            }, report);

            await RunTestAsync("Chopstick_PutDown_WrongPhilosopher", () =>
            {
                var chopstick = new Chopstick(1);
                chopstick.TryPickUp(10);
                chopstick.PutDown(20);
                Assert(chopstick.IsInUse, "Bețișorul trebuie să fie încă în folosință");
                Assert(chopstick.HeldByPhilosopher == 10, "Bețișorul trebuie să fie încă ținut de filozoful 10");
                return true;
            }, report);

            await RunTestAsync("Chopstick_Concurrency", async () =>
            {
                var chopstick = new Chopstick(1);
                int successCount = 0;
                var tasks = new List<Task>();

                for (int i = 0; i < 10; i++)
                {
                    int philosopherId = i;
                    tasks.Add(Task.Run(() =>
                    {
                        if (chopstick.TryPickUp(philosopherId))
                        {
                            Interlocked.Increment(ref successCount);
                            Thread.Sleep(10);
                            chopstick.PutDown(philosopherId);
                        }
                    }));
                }

                await Task.WhenAll(tasks);
                
                Assert(!chopstick.IsInUse, "Bețișorul trebuie să fie disponibil la final");
                return true;
            }, report);
        }


        private async Task RunPhilosopherTestsAsync(TestReport report)
        {
            Log("--- TESTE PHILOSOPHER ---");

            await RunTestAsync("Philosopher_Create", () =>
            {
                var left = new Chopstick(0);
                var right = new Chopstick(1);
                var philosopher = new Philosopher(5, left, right, msg => { });

                Assert(philosopher.Id == 5, "ID-ul trebuie să fie 5");
                Assert(philosopher.Name == "Filozof_5", "Numele trebuie să fie Filozof_5");
                Assert(philosopher.State == PhilosopherState.Thinking, "Starea inițială trebuie să fie Thinking");
                Assert(philosopher.MealsEaten == 0, "Nu trebuie să fi mâncat încă");
                return true;
            }, report);

            await RunTestAsync("Philosopher_StartStop", async () =>
            {
                var left = new Chopstick(0);
                var right = new Chopstick(1);
                var logs = new List<string>();
                var philosopher = new Philosopher(0, left, right, msg => logs.Add(msg));

                philosopher.Start();
                await Task.Delay(500); // Lasă-l să ruleze puțin
                await philosopher.StopAsync();

                Assert(logs.Count > 0, "Trebuie să existe log-uri");
                return true;
            }, report);

            await RunTestAsync("Philosopher_Eats", async () =>
            {
                var left = new Chopstick(0);
                var right = new Chopstick(1);
                var philosopher = new Philosopher(0, left, right, msg => { });

                philosopher.Start();
                await Task.Delay(2000); 
                await philosopher.StopAsync();

                Assert(philosopher.MealsEaten > 0, $"Trebuie să fi mâncat cel puțin o dată, dar a mâncat {philosopher.MealsEaten}");
                return true;
            }, report);

            await RunTestAsync("Philosopher_MutualExclusion", async () =>
            {
                var chopstick0 = new Chopstick(0);
                var chopstick1 = new Chopstick(1);
                var chopstick2 = new Chopstick(2);
                
                var philosopher0 = new Philosopher(0, chopstick0, chopstick1, msg => { });
                var philosopher1 = new Philosopher(1, chopstick1, chopstick2, msg => { });

                philosopher0.Start();
                philosopher1.Start();

                int violations = 0;
                for (int i = 0; i < 50; i++)
                {
                    if (philosopher0.State == PhilosopherState.Eating && 
                        philosopher1.State == PhilosopherState.Eating)
                    {
                        if (chopstick1.IsInUse)
                        {
                            violations++;
                        }
                    }
                    await Task.Delay(20);
                }

                await philosopher0.StopAsync();
                await philosopher1.StopAsync();

                Assert(violations == 0, $"Nu trebuie să fie violări de excludere mutuală, dar s-au găsit {violations}");
                return true;
            }, report);
        }

        private async Task RunIntegrationTestAsync(TestReport report)
        {
            Log("--- TEST INTEGRARE ---");

            await RunTestAsync("Integration_MultiplePhilosophers", async () =>
            {
                const int numPhilosophers = 5;
                var table = new DiningTable(numPhilosophers);

                table.Start();
                await Task.Delay(3000);
                await table.StopAsync();

                int totalMeals = 0;
                foreach (var p in table.Philosophers)
                {
                    Assert(p.MealsEaten > 0, $"{p.Name} trebuie să fi mâncat cel puțin o dată");
                    totalMeals += p.MealsEaten;
                }

                Assert(totalMeals > numPhilosophers, $"Total mese ({totalMeals}) trebuie să fie > {numPhilosophers}");
                Assert(File.Exists(table.LogFilePath), "Fișierul de log trebuie să existe");
                
                return true;
            }, report);

            await RunTestAsync("Integration_NoDeadlock", async () =>
            {
                const int numPhilosophers = 10;
                var table = new DiningTable(numPhilosophers);

                table.Start();
                
                int initialMeals = 0;
                foreach (var p in table.Philosophers)
                {
                    initialMeals += p.MealsEaten;
                }

                await Task.Delay(2000);

                int finalMeals = 0;
                foreach (var p in table.Philosophers)
                {
                    finalMeals += p.MealsEaten;
                }

                await table.StopAsync();

                Assert(finalMeals > initialMeals, $"Trebuie să fi progresat (inițial: {initialMeals}, final: {finalMeals})");
                return true;
            }, report);
        }

        private async Task RunTestAsync(string testName, Func<bool> testFunc, TestReport report)
        {
            await RunTestAsync(testName, () => Task.FromResult(testFunc()), report);
        }

        private async Task RunTestAsync(string testName, Func<Task<bool>> testFunc, TestReport report)
        {
            report.TotalTests++;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            
            try
            {
                bool result = await testFunc();
                sw.Stop();
                
                if (result)
                {
                    report.PassedTests++;
                    Log($"{testName} - TRECUT ({sw.ElapsedMilliseconds}ms)");
                }
                else
                {
                    report.FailedTests++;
                    Log($"{testName} - EȘUAT ({sw.ElapsedMilliseconds}ms)");
                }
            }
            catch (Exception ex)
            {
                sw.Stop();
                report.FailedTests++;
                Log($"{testName} - EXCEPȚIE: {ex.Message} ({sw.ElapsedMilliseconds}ms)");
            }
        }

        private void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception($"Asertiune eșuată: {message}");
            }
        }

        private void Log(string message)
        {
            _testResults.Add(message);
        }
    }


    public class TestReport
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int TotalTests { get; set; }
        public int PassedTests { get; set; }
        public int FailedTests { get; set; }
        public string LogFilePath { get; set; } = "";

        public List<string> GetSummary()
        {
            return new List<string>
            {
                $"Total Teste: {TotalTests}",
                $"Trecute: {PassedTests}",
                $"Eșuate: {FailedTests}",
                $"Durată: {(EndTime - StartTime).TotalMilliseconds:F0}ms",
                $"Log: {LogFilePath}"
            };
        }
    }
}
