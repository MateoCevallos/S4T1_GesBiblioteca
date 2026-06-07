using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace S4T1_GesBiblioteca.Models
{
    public class LibroModel
    {
        [Key]
        public int LibroId { get; set; }

        [Required]
        [MaxLength(20)]
        public string ISBN { get; set; }

        [Required]
        [MaxLength(100)]
        public string Titulo { get; set; }

        [Required]
        [MaxLength(50)]
        public string Autor { get; set; }

        public int AñoPublicacion { get; set; }

        [Display(Name = "Categoría")]
        [Required]
        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        public CategoriaModel? Categoria { get; set; }
    }
}