using System.ComponentModel.DataAnnotations;

namespace AxiomLMS.Models.Admin
{
    public class ProgramModel
    {
        public int Id { get; set; }

        [Required]
        public string ProgramName { get; set; } = string.Empty;

        public int DeptId { get; set; }     // Foreign key to Department
        public int Status { get; set; } = 1;
    }
}
