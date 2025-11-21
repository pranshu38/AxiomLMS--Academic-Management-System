using System;
using System.ComponentModel.DataAnnotations;

namespace AxiomLMS.Models.Admin
{
    public class ResourceMaster
    {
        [Key]   // <-- FIX ADDED HERE
        public int ResourceId { get; set; }

        public int DepartmentId { get; set; }
        public int ProgramId { get; set; }
        public int BranchId { get; set; }
        public int YearId { get; set; }   // 1,2,3,4
        public int SubjectId { get; set; }

        [Required]
        public string ResourceType { get; set; } = string.Empty;

        [Required]
        public string FileName { get; set; } = string.Empty;

        [Required]
        public string FilePath { get; set; } = string.Empty;

        public DateTime UploadedOn { get; set; } = DateTime.Now;
    }
}
