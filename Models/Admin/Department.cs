using System.ComponentModel.DataAnnotations;

namespace AxiomLMS.Models.Admin
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        public string DeptName { get; set; } = string.Empty;

        public int Status { get; set; } = 1; // Active = 1, Inactive = 0
    }
}
