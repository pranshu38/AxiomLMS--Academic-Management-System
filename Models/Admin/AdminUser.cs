using System.ComponentModel.DataAnnotations;

namespace AxiomLMS.Models.Admin
{
    public class AdminUser
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
