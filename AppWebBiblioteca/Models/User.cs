using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppWebBiblioteca.Models
{
    public class User
    {
        [Key]
        [Required(ErrorMessage = "Debe ingresar su email.")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        public string Fullname { get; set; }
        [Required(ErrorMessage ="No se permite el password en blanco")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public DateTime CreateDate { get; set; }
        public char Status { get; set; }


        [Required(ErrorMessage = "Necesitas confirmar el password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage ="Las contraseñas no coinciden")]
        public string ConfirmPassword { get; set; }
    }
}
