using System.Text.Json.Serialization;

namespace BibliotekaAPI.Models
{
    public class Book
    {
        public int id { get; set; }
        public string title { get; set; } = string.Empty;
        public int year { get; set; }
        public int authorId { get; set; }
        public Author? author { get; set; }

        [JsonIgnore]
        public ICollection<Copy>? Copies { get; set; }
    }
}