using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApis.Model
{
    public class AdvisorEntity
    {
        [Key]
        public int AdvisorId { get; set; }

        [Required]
        public int UserId { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public int CreatedByAdminId { get; set; }
        public DateTime CreatedDate { get; set; }

        [ForeignKey("UserId")]
        public UsersEntity User { get; set; }
    }
    public class ClientEntity
    {
        [Key]
        public int ClientId { get; set; }

        [Required]
        public int UserId { get; set; }

        public int AdvisorId { get; set; }

        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }


        [ForeignKey("UserId")]
        public UsersEntity User { get; set; }
    }

    public class CreateAdvisorDTO
    {
        [Required(ErrorMessage = "UserName is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        // ---------- Advisor Profile ----------
        [Required(ErrorMessage = "Advisor name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [StringLength(10, ErrorMessage = "Mobile must be 10 digits")]
        public string Mobile { get; set; }

    }

}
