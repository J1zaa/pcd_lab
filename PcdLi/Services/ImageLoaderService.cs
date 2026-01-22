using System.Collections.Concurrent;

namespace PcdLi.Services
{

    public class ImageLoaderService
    {
        private readonly List<string> _images = new List<string>
        {
            "img1.svg",
            "img2.svg",
            "img3.svg",
            "img4.svg",
            "img5.svg"
        };

        private int _currentIndex = 0;

        private Thread? _animationThread;

        private volatile bool _isRunning = false;

        private readonly object _lock = new object();

        public event Action<string>? OnImageChanged;

        public string CurrentImage { get; private set; } = "img1.svg";

        public bool IsRunning => _isRunning;


        public void StartAnimationWithThread()
        {
            if (_isRunning) return;

            _isRunning = true;

            // Crearea unui thread nou - echivalent cu "extends Thread" din Java
            _animationThread = new Thread(AnimationLoop)
            {
                Name = "AnimationThread",
                IsBackground = true // Thread background, nu blochează aplicația
            };

            _animationThread.Start();
        }

        public void StartAnimationWithRunnable()
        {
            if (_isRunning) return;

            _isRunning = true;

            ThreadStart runnable = new ThreadStart(AnimationLoop);
            _animationThread = new Thread(runnable)
            {
                Name = "RunnableThread",
                IsBackground = true
            };

            _animationThread.Start();
        }

        public void StartAnimationWithTask()
        {
            if (_isRunning) return;

            _isRunning = true;

            Task.Run(() => AnimationLoop());
        }
        private void AnimationLoop()
        {
            while (_isRunning)
            {
                lock (_lock)
                {
                    _currentIndex = (_currentIndex + 1) % _images.Count;
                    CurrentImage = _images[_currentIndex];

                    OnImageChanged?.Invoke(CurrentImage);
                }

                Thread.Sleep(1000);
            }
        }

        public void StopAnimation()
        {
            _isRunning = false;
            _animationThread?.Join(2000); // Așteaptă maxim 2 secunde
            _animationThread = null;
        }

        public string GetCurrentImage()
        {
            lock (_lock)
            {
                return CurrentImage;
            }
        }

        public int GetCurrentIndex()
        {
            lock (_lock)
            {
                return _currentIndex;
            }
        }

        public List<string> GetAllImages()
        {
            return new List<string>(_images);
        }
    }
}
