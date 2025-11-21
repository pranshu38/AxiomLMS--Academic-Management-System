namespace AxiomLMS.Models
{
    public class Author
    {
        public int Id { get; set; }

        public string AuthorName { get; set; } = string.Empty;

        public DateTime? CreationDate { get; set; }
        public DateTime? UpdationDate { get; set; }
    }
}
