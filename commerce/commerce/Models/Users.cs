using System.ComponentModel.DataAnnotations;

namespace commerce.Models
{
    public class Users
    {
        [Key] // Primary Key
        public int UserId { get; set; }

        public string Email { get; set; }

        [Required] // boş geçilemez
        [MaxLength(100)]
        public string NameAndSurname { get; set; }

        [Required]
        public DateTime Birthday { get; set; } // tarih tipi

        [Required]
        public string Password { get; set; }

        public short Authority { get; set; } = 1;


    }
}
