using System.ComponentModel.DataAnnotations;

namespace LibIMSWebService.Data.Entities
{
    public class Book : BaseEntity
    {
        [Required]
        [StringLength(13)]
        public string ISBN { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Author { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Publisher { get; set; }

        public int? PublicationYear { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public int TotalCopies { get; set; } = 1;

        public int AvailableCopies { get; set; } = 1;

        public decimal? Price { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        // Navigation properties
        public virtual ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();
    }
}