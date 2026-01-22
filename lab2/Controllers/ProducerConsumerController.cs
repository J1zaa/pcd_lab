using lab2.Services;
using Microsoft.AspNetCore.Mvc;

namespace lab2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProducerConsumerController : ControllerBase
    {
        private readonly ProducerConsumerService _service;

        public ProducerConsumerController(ProducerConsumerService service)
        {
            _service = service;
        }

        [HttpPost("start")]
        public async Task<IActionResult> Start()
        {
            if (_service.IsRunning)
            {
                return BadRequest(new { message = "Simularea deja rulează!" });
            }

            await _service.StartAsync();
            return Ok(new { message = "Simularea a pornit!" });
        }

        [HttpPost("stop")]
        public IActionResult Stop()
        {
            if (!_service.IsRunning)
            {
                return BadRequest(new { message = "Simularea nu rulează!" });
            }

            _service.Stop();
            return Ok(new { message = "Simularea a fost oprită!" });
        }


        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok(_service.GetStatus());
        }

        [HttpGet("logs")]
        public IActionResult GetLogs([FromQuery] int fromIndex = 0)
        {
            var logs = _service.GetLogs(fromIndex);
            return Ok(new
            {
                logs = logs,
                totalCount = _service.GetLogCount()
            });
        }
    }
}
