namespace lab3.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsAvailable { get; set; }
        public int TimesRead { get; set; }

        public Book(int id, string title, string author)
        {
            Id = id;
            Title = title;
            Author = author;
            CreatedAt = DateTime.Now;
            IsAvailable = true;
            TimesRead = 0;
        }

        public override string ToString()
        {
            return $"Carte #{Id}: '{Title}' de {Author} (Citita de {TimesRead} ori)";
        }
    }
}
