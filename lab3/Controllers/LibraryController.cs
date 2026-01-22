using lab3.Models;
using Microsoft.AspNetCore.Mvc;

namespace lab3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibraryController : ControllerBase
    {
        private static SimulationManager _simulation = new SimulationManager();


        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok(_simulation.GetStatus());
        }

        [HttpPost("start")]
        public IActionResult StartSimulation()
        {
            if (_simulation.IsRunning)
            {
                return BadRequest(new { message = "Simularea deja ruleaza!" });
            }

            _simulation.StartSimulation();
            return Ok(new { message = "Simularea a fost pornita!" });
        }


        [HttpPost("stop")]
        public IActionResult StopSimulation()
        {
            _simulation.StopSimulation();
            return Ok(new { message = "Simularea a fost oprita!" });
        }


        [HttpPost("reset")]
        public IActionResult ResetSimulation()
        {
            _simulation.Reset();
            return Ok(new { message = "Simularea a fost resetata!" });
        }


        [HttpGet("books")]
        public IActionResult GetBooks()
        {
            return Ok(_simulation.Library.GetAllBooks());
        }


        [HttpGet("log")]
        public IActionResult GetLog()
        {
            return Ok(_simulation.Library.GetLog());
        }


        [HttpGet("info")]
        public IActionResult GetInfo()
        {
            return Ok(new
            {
                X = SimulationManager.X,
                Y = SimulationManager.Y,
                Z = SimulationManager.Z,
                descriere = $"X={SimulationManager.X} scriitori, Y={SimulationManager.Y} cititori, Z={SimulationManager.Z} carti"
            });
        }
    }
}
