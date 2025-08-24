using System.ComponentModel.DataAnnotations;

namespace SimpleApi.Models
{
    public class User
    {
        [Key]
       public int Id { get; set; }

       [Required]
       [StringLength(50)]
       public string Username { get; set; } = string.Empty;

       [Required]
       [EmailAddress]
       public string Email { get; set; } = string.Empty;

       [Required]
       public string PasswordHash { get; set; } = string.Empty;
       public DateTime createdAt { get; set; } = DateTime.UtcNow;
    }

    //Api requests/response

    public class  LoginRequest
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;    
    }

    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}
