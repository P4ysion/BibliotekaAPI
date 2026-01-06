using System.Text.Json.Serialization;

namespace BibliotekaAPI.Models
{
    public class Author
    {
        public int id { get; set; }
        public string first_name { get; set; } = string.Empty;
        public string last_name { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<Book>? Books { get; set; }
    }
}