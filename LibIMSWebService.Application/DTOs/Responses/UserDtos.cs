using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibIMSWebService.Application.DTOs.Responses
{
    public class UserDto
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

    public class UserLoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public UserDto User { get; set; } = new UserDto();
        public DateTime ExpiresAt { get; set; }
    }
}