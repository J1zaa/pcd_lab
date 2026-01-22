namespace lab3.Models
{
    /// <summary>
    /// Clasa care gestioneaza simularea cititori-scriitori
    /// X = 7 scriitori, Y = 12 cititori, Z = 9 carti
    /// </summary>
    public class SimulationManager
    {
        public const int X = 7;  // Numar scriitori
        public const int Y = 12; // Numar cititori
        public const int Z = 9;  // Numar carti per scriitor/cititor

        public Library Library { get; private set; }
        public List<Writer> Writers { get; private set; }
        public List<Reader> Readers { get; private set; }
        public bool IsRunning { get; private set; }
        public DateTime? StartTime { get; private set; }
        public DateTime? EndTime { get; private set; }

        public SimulationManager()
        {
            Library = new Library();
            Writers = new List<Writer>();
            Readers = new List<Reader>();
            IsRunning = false;
            Initialize();
        }


        public void Initialize()
        {
            Writers.Clear();
            Readers.Clear();

            for (int i = 1; i <= X; i++)
            {
                Writers.Add(new Writer(i, $"Scriitor_{i}", Library, Z));
            }

            for (int i = 1; i <= Y; i++)
            {
                Readers.Add(new Reader(i, $"Cititor_{i}", Library, Z));
            }
        }


        public void StartSimulation()
        {
            if (IsRunning) return;

            Library.Reset();
            Initialize();
            IsRunning = true;
            StartTime = DateTime.Now;
            EndTime = null;

            foreach (var writer in Writers)
            {
                writer.Start();
            }

            Thread.Sleep(200);

            foreach (var reader in Readers)
            {
                reader.Start();
            }

            Task.Run(() =>
            {
                foreach (var writer in Writers)
                {
                    writer.WaitForCompletion();
                }
                foreach (var reader in Readers)
                {
                    reader.WaitForCompletion();
                }
                IsRunning = false;
                EndTime = DateTime.Now;
            });
        }


        public void StopSimulation()
        {
            foreach (var writer in Writers)
            {
                writer.Stop();
            }
            foreach (var reader in Readers)
            {
                reader.Stop();
            }
            IsRunning = false;
            EndTime = DateTime.Now;
        }


        public void Reset()
        {
            StopSimulation();
            Library.Reset();
            Initialize();
            StartTime = null;
            EndTime = null;
        }


        public SimulationStatus GetStatus()
        {
            return new SimulationStatus
            {
                IsRunning = IsRunning,
                TotalBooks = Library.GetBookCount(),
                TotalWriters = Writers.Count,
                TotalReaders = Readers.Count,
                BooksPerWriter = Z,
                BooksPerReader = Z,
                WritersStatus = Writers.Select(w => new WriterStatus
                {
                    Id = w.Id,
                    Name = w.Name,
                    BooksWritten = w.BooksWritten,
                    BooksToWrite = w.BooksToWrite,
                    IsWorking = w.IsWorking
                }).ToList(),
                ReadersStatus = Readers.Select(r => new ReaderStatus
                {
                    Id = r.Id,
                    Name = r.Name,
                    BooksRead = r.BooksRead,
                    BooksToRead = r.BooksToRead,
                    IsWorking = r.IsWorking
                }).ToList(),
                Log = Library.GetLog(),
                StartTime = StartTime,
                EndTime = EndTime
            };
        }
    }

    public class SimulationStatus
    {
        public bool IsRunning { get; set; }
        public int TotalBooks { get; set; }
        public int TotalWriters { get; set; }
        public int TotalReaders { get; set; }
        public int BooksPerWriter { get; set; }
        public int BooksPerReader { get; set; }
        public List<WriterStatus> WritersStatus { get; set; } = new();
        public List<ReaderStatus> ReadersStatus { get; set; } = new();
        public List<string> Log { get; set; } = new();
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }

    public class WriterStatus
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int BooksWritten { get; set; }
        public int BooksToWrite { get; set; }
        public bool IsWorking { get; set; }
    }

    public class ReaderStatus
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int BooksRead { get; set; }
        public int BooksToRead { get; set; }
        public bool IsWorking { get; set; }
    }
}
