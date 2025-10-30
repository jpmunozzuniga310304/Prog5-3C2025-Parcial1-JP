using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prog5_3C2025_Parcial1.Models
{
    public class AutoresLibros
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El autor es obligatorio")]
        public int AutorId { get; set; }

        [Required(ErrorMessage = "El libro es obligatorio")]
        public int LibroId { get; set; }

        [Required(ErrorMessage = "El tipo de contribución es obligatorio")]
        public string TipoContribucion { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime FechaCreacion { get; set; }

        public AutoresLibros()
        {
            FechaCreacion = DateTime.Now;
        }
    }
}
