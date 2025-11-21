using System;
using System.ComponentModel.DataAnnotations;

namespace AxiomLMS.Models.Admin
{
    public class ResourceFile
    {
        public int Id { get; set; }

        [Required]
        public string FileName { get; set; } = string.Empty;

        [Required]
        public string FileUrl { get; set; } = string.Empty; // stored path

        public int SubjectId { get; set; }  // FK to Subject
        public DateTime UploadDate { get; set; } = DateTime.Now;
    }
}
