using System.Collections.Concurrent;

namespace lab3.Models
{
    public class Library
    {
        private readonly List<Book> _books;
        private readonly ReaderWriterLockSlim _lock;
        private readonly List<string> _log;
        private readonly object _logLock = new object();
        private int _bookIdCounter;

        public Library()
        {
            _books = new List<Book>();
            _lock = new ReaderWriterLockSlim();
            _log = new List<string>();
            _bookIdCounter = 0;
        }

        public void AddBook(string title, string author)
        {
            _lock.EnterWriteLock();
            try
            {
                _bookIdCounter++;
                var book = new Book(_bookIdCounter, title, author);
                _books.Add(book);
                AddLog($"[SCRIERE] Carte adaugata: {book}");
                Thread.Sleep(100); 
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        public Book? ReadBook(int bookId, string readerName)
        {
            _lock.EnterReadLock();
            try
            {
                var book = _books.FirstOrDefault(b => b.Id == bookId);
                if (book != null)
                {
                    book.TimesRead++;
                    AddLog($"[CITIRE] {readerName} citeste: {book}");
                    Thread.Sleep(50);
                }
                return book;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        public List<Book> GetAllBooks()
        {
            _lock.EnterReadLock();
            try
            {
                return _books.ToList();
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        public int GetBookCount()
        {
            _lock.EnterReadLock();
            try
            {
                return _books.Count;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }


        public List<string> GetLog()
        {
            lock (_logLock)
            {
                return _log.ToList();
            }
        }


        public void ClearLog()
        {
            lock (_logLock)
            {
                _log.Clear();
            }
        }

        public void Reset()
        {
            _lock.EnterWriteLock();
            try
            {
                _books.Clear();
                _bookIdCounter = 0;
            }
            finally
            {
                _lock.ExitWriteLock();
            }
            ClearLog();
            AddLog("[SISTEM] Biblioteca a fost resetata");
        }

        private void AddLog(string message)
        {
            lock (_logLock)
            {
                _log.Add($"[{DateTime.Now:HH:mm:ss.fff}] {message}");
            }
        }
    }
}
