using System.ComponentModel.DataAnnotations;

namespace LibIMSWebService.Application.DTOs.Requests
{
    public class CreateBookRequest
    {
        [Required]
        [StringLength(13, MinimumLength = 10)]
        public string ISBN { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Author { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Publisher { get; set; }

        [Range(1800, 2030)]
        public int? PublicationYear { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(1, 1000)]
        public int TotalCopies { get; set; } = 1;

        [Range(0, double.MaxValue)]
        public decimal? Price { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }
    }

    public class UpdateBookRequest
    {
        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Author { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Publisher { get; set; }

        [Range(1800, 2030)]
        public int? PublicationYear { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(1, 1000)]
        public int TotalCopies { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? Price { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }
    }

    public class BookSearchRequest
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        public string? Category { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}