using System;

namespace AxiomLMS.Models
{
    public class AdminInfo
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string AdminEmail { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;  // stored as MD5 in your old SQL

        public DateTime? UpdationDate { get; set; }
    }
}
