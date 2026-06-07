using System.ComponentModel.DataAnnotations;

namespace S4T1_GesBiblioteca.Models
{
    public class CategoriaModel
    {
        [Key]
        public int CategoriaId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; }

        [MaxLength(200)]
        public string Descripcion { get; set; }

        [MaxLength(50)]
        public string Ubicacion { get; set; }

        [MaxLength(10)]
        public string Estante { get; set; }
    }
}