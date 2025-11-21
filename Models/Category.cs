namespace AxiomLMS.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public int? Status { get; set; }   // 1 = Active, 0 = Inactive

        public DateTime? CreationDate { get; set; }

        public DateTime? UpdationDate { get; set; }
    }
}
