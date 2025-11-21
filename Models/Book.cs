namespace AxiomLMS.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string BookName { get; set; } = string.Empty;

        public int CatId { get; set; }
        public int AuthorId { get; set; }

        public string ISBNNumber { get; set; } = string.Empty;

        public decimal BookPrice { get; set; }

        public string BookImage { get; set; } = string.Empty;

        public int? IsIssued { get; set; }

        public DateTime RegDate { get; set; }
        public DateTime? UpdationDate { get; set; }

        public int BookQty { get; set; }
    }
}
