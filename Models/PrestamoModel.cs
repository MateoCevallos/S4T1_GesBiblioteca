using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace S4T1_GesBiblioteca.Models
{
    public class PrestamoModel
    {
        [Key]
        public int PrestamoId { get; set; }

        [Display(Name = "Usuario")]
        [Required]
        public int UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public UsuarioModel? Usuario { get; set; }

        [Display(Name = "Libro")]
        [Required]
        public int LibroId { get; set; }

        [ForeignKey("LibroId")]
        public LibroModel? Libro { get; set; }

        [Display(Name = "Empleado")]
        [Required]
        public int EmpleadoId { get; set; }

        [ForeignKey("EmpleadoId")]
        public EmpleadoModel? Empleado { get; set; }

        [Display(Name = "Fecha de Préstamo")]
        [Required]
        public DateTime FechaPrestamo { get; set; }

        [Display(Name = "Fecha de Devolución")]
        [Required]
        public DateTime FechaDevolucion { get; set; }
    }
}