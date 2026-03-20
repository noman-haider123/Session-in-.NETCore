using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Session.Models
{
    public class Login
    {
        [Key]
        public int Id { get; set; }
        [Column("UserName",TypeName = "varchar(100)")]
        public string? Name { get; set; }
        [Required]
        [Column("UserEmail", TypeName = "varchar(255)")]
        [RegularExpression("^(?!\\.)[A-Za-z0-9._%+-]+(?<!\\.)@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$",ErrorMessage = "The Email Format is Invalid")]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Column("UserPassword", TypeName = "varchar(max)")]
        public string Password { get; set; }
    }
}
