using lab4.Models;
using Microsoft.AspNetCore.Mvc;

namespace lab4.Controllers
{
    /// <summary>
    /// Controller API pentru simularea Cinei Filozofilor.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PhilosophersController : ControllerBase
    {
        // Singleton pentru masa de cină - simplu, fără SignalR
        private static DiningTable? _diningTable;
        private static readonly object _lock = new object();
        private static DiningPhilosophersTests? _tests;

        /// <summary>
        /// Pornește simularea cu n filozofi.
        /// POST: api/philosophers/start?count=227
        /// </summary>
        [HttpPost("start")]
        public IActionResult Start([FromQuery] int count = 227)
        {
            lock (_lock)
            {
                if (_diningTable != null && _diningTable.IsRunning)
                {
                    return BadRequest(new { message = "Simularea rulează deja. Oprește-o mai întâi." });
                }

                if (count < 2 || count > 500)
                {
                    return BadRequest(new { message = "Numărul de filozofi trebuie să fie între 2 și 500." });
                }

                _diningTable = new DiningTable(count);
                _diningTable.Start();

                return Ok(new
                {
                    message = $"Simularea a pornit cu {count} filozofi",
                    numberOfPhilosophers = count,
                    logFile = _diningTable.LogFilePath
                });
            }
        }

        /// <summary>
        /// Oprește simularea.
        /// POST: api/philosophers/stop
        /// </summary>
        [HttpPost("stop")]
        public async Task<IActionResult> Stop()
        {
            DiningTable? table;
            lock (_lock)
            {
                table = _diningTable;
            }

            if (table == null || !table.IsRunning)
            {
                return BadRequest(new { message = "Nicio simulare nu rulează" });
            }

            await table.StopAsync();

            return Ok(new
            {
                message = "Simularea a fost oprită",
                statistics = table.GetPhilosophersStatus()
                    .Select(p => new { p.Name, p.MealsEaten, p.ThinkingCount })
                    .ToList()
            });
        }

        /// <summary>
        /// Obține starea curentă a simulării.
        /// GET: api/philosophers/status
        /// </summary>
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            lock (_lock)
            {
                if (_diningTable == null)
                {
                    return Ok(new
                    {
                        isRunning = false,
                        message = "Nicio simulare nu a fost pornită"
                    });
                }

                return Ok(new
                {
                    isRunning = _diningTable.IsRunning,
                    numberOfPhilosophers = _diningTable.NumberOfPhilosophers,
                    philosophers = _diningTable.GetPhilosophersStatus(),
                    chopsticks = _diningTable.GetChopsticksStatus(),
                    logFile = _diningTable.LogFilePath
                });
            }
        }

        /// <summary>
        /// Obține log-urile recente.
        /// GET: api/philosophers/logs?count=50
        /// </summary>
        [HttpGet("logs")]
        public IActionResult GetLogs([FromQuery] int count = 50)
        {
            lock (_lock)
            {
                if (_diningTable == null)
                {
                    return Ok(new { logs = new List<string>() });
                }

                var logs = _diningTable.GetRecentLogs(count);
                return Ok(new { logs });
            }
        }

        /// <summary>
        /// Obține statistici despre un subset de filozofi.
        /// GET: api/philosophers/stats?start=0&count=10
        /// </summary>
        [HttpGet("stats")]
        public IActionResult GetStats([FromQuery] int start = 0, [FromQuery] int count = 20)
        {
            lock (_lock)
            {
                if (_diningTable == null)
                {
                    return Ok(new { philosophers = new List<PhilosopherStatus>() });
                }

                var allPhilosophers = _diningTable.GetPhilosophersStatus();
                var page = allPhilosophers.Skip(start).Take(count).ToList();

                int totalMeals = allPhilosophers.Sum(p => p.MealsEaten);
                int minMeals = allPhilosophers.Count > 0 ? allPhilosophers.Min(p => p.MealsEaten) : 0;
                int maxMeals = allPhilosophers.Count > 0 ? allPhilosophers.Max(p => p.MealsEaten) : 0;

                return Ok(new
                {
                    total = allPhilosophers.Count,
                    start,
                    count = page.Count,
                    philosophers = page,
                    summary = new
                    {
                        totalMeals,
                        averageMeals = allPhilosophers.Count > 0 ? (double)totalMeals / allPhilosophers.Count : 0,
                        minMeals,
                        maxMeals
                    }
                });
            }
        }

        /// <summary>
        /// Rulează testele unitare.
        /// POST: api/philosophers/test
        /// </summary>
        [HttpPost("test")]
        public async Task<IActionResult> RunTests()
        {
            lock (_lock)
            {
                if (_diningTable != null && _diningTable.IsRunning)
                {
                    return BadRequest(new { message = "Oprește simularea înainte de a rula testele." });
                }
            }

            _tests = new DiningPhilosophersTests();
            var report = await _tests.RunAllTestsAsync();

            return Ok(new
            {
                success = report.FailedTests == 0,
                totalTests = report.TotalTests,
                passed = report.PassedTests,
                failed = report.FailedTests,
                duration = $"{(report.EndTime - report.StartTime).TotalMilliseconds:F0}ms",
                logFile = report.LogFilePath,
                summary = report.GetSummary()
            });
        }
    }
}
