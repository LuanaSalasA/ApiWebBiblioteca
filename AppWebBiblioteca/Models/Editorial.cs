using System.ComponentModel.DataAnnotations;

namespace AppWebBiblioteca.Models
{
    public class Editorial
    {
        [Key]
        public string Codigo { get; set; }
        public string NombreComercial { get; set; }
        public string Direccion { get; set; }
        public string Email { get; set; }
        public decimal Coste { get; set; }
        public DateTime FechaRegistro { get; set; }
        public char Estado { get; set; }

    }
}
