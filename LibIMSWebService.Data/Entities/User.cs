using System.ComponentModel.DataAnnotations;

namespace LibIMSWebService.Data.Entities
{
    public class User : BaseEntity
    { 
        public int Id { get; set; } = 0;
         
        public string Name { get; set; } = string.Empty;
         
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;



        [Required]
        public int RoleId { get; set; } = 0; 

        [Required]
        public bool IsActive { get; set; }  
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public DateTime? RegisterDate { get; set; } 
         
    }
}