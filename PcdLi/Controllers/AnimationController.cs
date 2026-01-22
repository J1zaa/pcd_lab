using Microsoft.AspNetCore.Mvc;
using PcdLi.Services;

namespace PcdLi.Controllers
{
    public class AnimationController : Controller
    {
        private static ImageLoaderService _imageLoader = new ImageLoaderService();

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetCurrentImage()
        {
            return Json(new
            {
                image = _imageLoader.GetCurrentImage(),
                index = _imageLoader.GetCurrentIndex(),
                isRunning = _imageLoader.IsRunning,
                threadInfo = GetThreadInfo()
            });
        }

        [HttpPost]
        public IActionResult StartWithThread()
        {
            _imageLoader.StopAnimation();
            _imageLoader = new ImageLoaderService();
            _imageLoader.StartAnimationWithThread();
            
            return Json(new
            {
                success = true,
                message = "Animație pornită cu Thread class",
                method = "Thread"
            });
        }

        [HttpPost]
        public IActionResult StartWithRunnable()
        {
            _imageLoader.StopAnimation();
            _imageLoader = new ImageLoaderService();
            _imageLoader.StartAnimationWithRunnable();
            
            return Json(new
            {
                success = true,
                message = "Animație pornită cu Runnable (delegate)",
                method = "Runnable"
            });
        }

        [HttpPost]
        public IActionResult StartWithTask()
        {
            _imageLoader.StopAnimation();
            _imageLoader = new ImageLoaderService();
            _imageLoader.StartAnimationWithTask();
            
            return Json(new
            {
                success = true,
                message = "Animație pornită cu Task (ThreadPool)",
                method = "Task"
            });
        }

        [HttpPost]
        public IActionResult Stop()
        {
            _imageLoader.StopAnimation();
            
            return Json(new
            {
                success = true,
                message = "Animație oprită"
            });
        }

        private string GetThreadInfo()
        {
            var thread = Thread.CurrentThread;
            return $"Thread ID: {thread.ManagedThreadId}, Name: {thread.Name ?? "Request Thread"}, IsBackground: {thread.IsBackground}";
        }
    }
}
