using System;
using System.ComponentModel.DataAnnotations;

namespace AxiomLMS.Models.Admin
{
    public class IssuedBook
    {
        public int Id { get; set; }

        public int BookId { get; set; }          // FK to Books

        [Required]
        public string StudentCode { get; set; } = string.Empty;

        public DateTime IssueDate { get; set; } = DateTime.Now;

        public DateTime? ReturnDate { get; set; }

        public bool IsReturned { get; set; } = false;

        public decimal FineInr { get; set; } = 0;

        // NEW FIX – Navigation property
        public Book? Book { get; set; }
    }
}
