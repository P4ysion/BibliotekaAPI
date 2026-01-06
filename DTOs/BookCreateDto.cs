namespace BibliotekaAPI.DTOs
{
    public class BookCreateDto
    {
        public string title { get; set; } = string.Empty;
        public int year { get; set; }
        public int authorId { get; set; }
    }
}