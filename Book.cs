namespace Library
{
    public class Book
    {
        public int Id { get; set; }
        public int ISBN { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }       
        public string Genre { get; set; }
        public bool IsAvailable { get; set; }

        public Book(int id, int isbn, string title, string author, string genre)
        {
            this.Id = id;
            this.ISBN = isbn;
            this.Title = title;
            this.Author = author;
            this.Genre = genre;
            IsAvailable = true;
        }

        public override string ToString()
        {
            return $"{Title} by {Author} ({ISBN}) - {Genre}";
        }
    }
}
