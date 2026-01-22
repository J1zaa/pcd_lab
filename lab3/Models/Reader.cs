namespace lab3.Models
{

    public class Reader
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BooksToRead { get; set; }
        public int BooksRead { get; private set; }
        public bool IsWorking { get; private set; }

        private readonly Library _library;
        private Thread? _thread;
        private CancellationTokenSource? _cts;

        public Reader(int id, string name, Library library, int booksToRead)
        {
            Id = id;
            Name = name;
            _library = library;
            BooksToRead = booksToRead;
            BooksRead = 0;
            IsWorking = false;
        }


        public void Start()
        {
            if (IsWorking) return;

            _cts = new CancellationTokenSource();
            IsWorking = true;
            BooksRead = 0;

            _thread = new Thread(() => ReadBooks(_cts.Token));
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

        private void ReadBooks(CancellationToken token)
        {
            int attempts = 0;
            int maxAttempts = BooksToRead * 10; 

            while (BooksRead < BooksToRead && !token.IsCancellationRequested && attempts < maxAttempts)
            {
                attempts++;
                var books = _library.GetAllBooks();
                
                if (books.Count > 0)
                {
                    int randomIndex = Random.Shared.Next(books.Count);
                    var bookToRead = books[randomIndex];
                    
                    var book = _library.ReadBook(bookToRead.Id, Name);
                    if (book != null)
                    {
                        BooksRead++;
                    }
                }
                
                Thread.Sleep(Random.Shared.Next(30, 100));
            }
            IsWorking = false;
        }

        public override string ToString()
        {
            return $"Cititor {Name}: {BooksRead}/{BooksToRead} carti citite";
        }
    }
}
