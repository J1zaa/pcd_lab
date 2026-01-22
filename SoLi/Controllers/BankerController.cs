using Microsoft.AspNetCore.Mvc;
using SoLi.Models;
using System.Threading.Tasks;

namespace SoLi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankerController : ControllerBase
    {
        [HttpGet("test/stable")]
        public IActionResult TestStableState()
        {
            var (passed, message) = StableState.RunTest();
            return Ok(new
            {
                TestName = "StableState Test",
                Passed = passed,
                Output = message
            });
        }
        [HttpGet("test/unstable")]
        public IActionResult TestUnstableState()
        {
            var (passed, message) = UnstableState.RunTest();
            return Ok(new
            {
                TestName = "UnstableState Test",
                Passed = passed,
                Output = message
            });
        }

        [HttpGet("test/sync")]
        public async Task<IActionResult> TestSyncManager()
        {
            var (passed, message) = await SyncManager.RunTestAsync();
            return Ok(new
            {
                TestName = "SyncManager Test",
                Passed = passed,
                Output = message
            });
        }
        [HttpPost("simulate/stable")]
        public async Task<IActionResult> SimulateStable([FromQuery] int delay = 300)
        {
            var stableState = new StableState();
            var syncManager = new SyncManager(stableState);
            
            var (success, sequence, logs) = await syncManager.RunSimulationAsync(delay);

            return Ok(new
            {
                StateType = "Stable (Safe)",
                Success = success,
                SafeSequence = sequence.ConvertAll(p => $"P{p}"),
                Logs = logs,
                Matrices = stableState.GetMatricesAsString()
            });
        }

        [HttpPost("simulate/unstable")]
        public async Task<IActionResult> SimulateUnstable([FromQuery] int delay = 300)
        {
            var unstableState = new UnstableState();
            var syncManager = new SyncManager(unstableState);
            
            var (success, sequence, logs) = await syncManager.RunSimulationAsync(delay);

            return Ok(new
            {
                StateType = "Unstable (Unsafe/Deadlock)",
                Success = success,
                SafeSequence = sequence.ConvertAll(p => $"P{p}"),
                Logs = logs,
                Matrices = unstableState.GetMatricesAsString()
            });
        }

        [HttpGet("info/stable")]
        public IActionResult GetStableInfo()
        {
            var state = new StableState();
            var (isSafe, sequence, steps) = state.CheckSafety();

            return Ok(new
            {
                ProcessCount = BankerBase.ProcessCount,
                ResourceCount = BankerBase.ResourceCount,
                Available = state.Available,
                Allocation = MatrixToArray(state.Allocation),
                Max = MatrixToArray(state.Max),
                Need = MatrixToArray(state.Need),
                IsSafe = isSafe,
                SafeSequence = sequence.ConvertAll(p => $"P{p}"),
                Steps = steps
            });
        }

        [HttpGet("info/unstable")]
        public IActionResult GetUnstableInfo()
        {
            var state = new UnstableState();
            var (isSafe, sequence, steps) = state.CheckSafety();

            return Ok(new
            {
                ProcessCount = BankerBase.ProcessCount,
                ResourceCount = BankerBase.ResourceCount,
                Available = state.Available,
                Allocation = MatrixToArray(state.Allocation),
                Max = MatrixToArray(state.Max),
                Need = MatrixToArray(state.Need),
                IsSafe = isSafe,
                SafeSequence = sequence.ConvertAll(p => $"P{p}"),
                Steps = steps
            });
        }

        [HttpGet("test/all")]
        public async Task<IActionResult> RunAllTests()
        {
            var results = new System.Collections.Generic.List<object>();

            // Test StableState
            var (stablePassed, stableMsg) = StableState.RunTest();
            results.Add(new { TestName = "StableState", Passed = stablePassed, Output = stableMsg });

            // Test UnstableState
            var (unstablePassed, unstableMsg) = UnstableState.RunTest();
            results.Add(new { TestName = "UnstableState", Passed = unstablePassed, Output = unstableMsg });

            // Test SyncManager
            var (syncPassed, syncMsg) = await SyncManager.RunTestAsync();
            results.Add(new { TestName = "SyncManager", Passed = syncPassed, Output = syncMsg });

            bool allPassed = stablePassed && unstablePassed && syncPassed;

            return Ok(new
            {
                AllTestsPassed = allPassed,
                Results = results
            });
        }

        private int[][] MatrixToArray(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            var result = new int[rows][];
            
            for (int i = 0; i < rows; i++)
            {
                result[i] = new int[cols];
                for (int j = 0; j < cols; j++)
                {
                    result[i][j] = matrix[i, j];
                }
            }
            
            return result;
        }
    }
}
