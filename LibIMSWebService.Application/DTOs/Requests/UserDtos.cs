using System.ComponentModel.DataAnnotations;

namespace LibIMSWebService.Application.DTOs.Requests
{
    public class CreateUserRequest
    { 
        public int Id { get; set; } = 0;

         
        public string Name { get; set; } = string.Empty;
         
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;


        public int RoleId { get; set; } = 0;
         
        public bool IsActive { get; set; } 
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public DateTime? RegisterDate { get; set; }
    }

    public class UpdateUserRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty; 
        public int RoleId { get; set; } = 0;

        public bool IsActive { get; set; } 
        public string? Address { get; set; }
        public string? Phone { get; set; }
    }

    public class UserLoginRequest
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}