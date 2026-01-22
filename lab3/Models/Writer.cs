namespace lab3.Models
{

    public class Writer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BooksToWrite { get; set; }
        public int BooksWritten { get; private set; }
        public bool IsWorking { get; private set; }

        private readonly Library _library;
        private Thread? _thread;
        private CancellationTokenSource? _cts;

        public Writer(int id, string name, Library library, int booksToWrite)
        {
            Id = id;
            Name = name;
            _library = library;
            BooksToWrite = booksToWrite;
            BooksWritten = 0;
            IsWorking = false;
        }


        public void Start()
        {
            if (IsWorking) return;

            _cts = new CancellationTokenSource();
            IsWorking = true;
            BooksWritten = 0;

            _thread = new Thread(() => WriteBooks(_cts.Token));
            _thread.Start();
        }


        public void Stop()
        {
            _cts?.Cancel();
            IsWorking = false;
        }


        public void WaitForCompletion()
        {
            _thread?.Join();
        }

        private void WriteBooks(CancellationToken token)
        {
            for (int i = 0; i < BooksToWrite && !token.IsCancellationRequested; i++)
            {
                string title = $"Cartea {i + 1} a lui {Name}";
                _library.AddBook(title, Name);
                BooksWritten++;
                
                Thread.Sleep(Random.Shared.Next(50, 150));
            }
            IsWorking = false;
        }

        public override string ToString()
        {
            return $"Scriitor {Name}: {BooksWritten}/{BooksToWrite} carti scrise";
        }
    }
}
