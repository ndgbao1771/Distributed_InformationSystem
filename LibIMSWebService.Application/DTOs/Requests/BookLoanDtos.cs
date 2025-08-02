using System.ComponentModel.DataAnnotations;

namespace LibIMSWebService.Application.DTOs.Requests
{
    public class CreateBookLoanRequest
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public Guid BookId { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }

    public class ReturnBookRequest
    {
        [Required]
        public Guid BookLoanId { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
