// LibIMSWebService.Data/Entities/BookLoan.cs
using System.ComponentModel.DataAnnotations;

namespace LibIMSWebService.Data.Entities
{
    public class BookLoan : BaseEntity
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public DateTime LoanDate { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Active"; // Active, Returned, Overdue

        public decimal? FineAmount { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Book Book { get; set; } = null!;
    }
}