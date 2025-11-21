using System.ComponentModel.DataAnnotations;

namespace AxiomLMS.Models.Admin
{
    public class Branch
    {
        public int Id { get; set; }

        [Required]
        public string BranchName { get; set; } = string.Empty;

        public int ProgramId { get; set; }  // FK to Program
        public int Status { get; set; } = 1;
    }
}
