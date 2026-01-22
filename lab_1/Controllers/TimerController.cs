using lab_1.Services;
using Microsoft.AspNetCore.Mvc;

namespace lab_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TimerController : ControllerBase
    {
        private readonly TimerService _timerService;

        public TimerController(TimerService timerService)
        {
            _timerService = timerService;
        }

        [HttpGet("messages")]
        public IActionResult GetMessages()
        {
            return Ok(_timerService.GetMessages());
        }

        [HttpPost("clear")]
        public IActionResult ClearMessages()
        {
            _timerService.ClearMessages();
            return Ok();
        }

        [HttpPost("interval/start")]
        public IActionResult StartIntervalTimer([FromBody] int milliseconds)
        {
            _timerService.StartIntervalTimer(milliseconds);
            return Ok();
        }

        [HttpPost("interval/stop")]
        public IActionResult StopIntervalTimer()
        {
            _timerService.StopIntervalTimer();
            return Ok();
        }

        [HttpPost("specific/start")]
        public IActionResult StartSpecificTimeTimer([FromBody] string time)
        {
            if (TimeSpan.TryParse(time, out TimeSpan targetTime))
            {
                _timerService.StartSpecificTimeTimer(targetTime);
                return Ok();
            }
            return BadRequest("Format invalid. Folosiți HH:mm:ss");
        }

        [HttpPost("specific/stop")]
        public IActionResult StopSpecificTimeTimer()
        {
            _timerService.StopSpecificTimeTimer();
            return Ok();
        }

        [HttpPost("periodic/start")]
        public IActionResult StartPeriodicTimer([FromBody] int milliseconds)
        {
            _timerService.StartPeriodicTimer(milliseconds);
            return Ok();
        }

        [HttpPost("periodic/stop")]
        public IActionResult StopPeriodicTimer()
        {
            _timerService.StopPeriodicTimer();
            return Ok();
        }

        [HttpPost("anonymous/start")]
        public IActionResult StartAnonymousTimer([FromBody] int milliseconds)
        {
            _timerService.StartAnonymousTimer(milliseconds);
            return Ok();
        }

        [HttpPost("anonymous/stop")]
        public IActionResult StopAnonymousTimer()
        {
            _timerService.StopAnonymousTimer();
            return Ok();
        }

        [HttpPost("stopall")]
        public IActionResult StopAllTimers()
        {
            _timerService.StopAllTimers();
            return Ok();
        }
    }
}
