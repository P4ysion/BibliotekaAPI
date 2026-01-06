namespace BibliotekaAPI.Models
{
    public class Copy
    {
        public int id { get; set; }
        public int bookId { get; set; }
        public Book? book { get; set; }
    }
}