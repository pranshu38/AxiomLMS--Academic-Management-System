namespace AxiomLMS.Models.Admin
{
    public class Subject
    {
        public int Id { get; set; }
        public string SubjectName { get; set; }
        public int BranchId { get; set; }
        public int Status { get; set; }

        // NEW FIELD
        public int Year { get; set; }   // 1,2,3,4
    }
}
