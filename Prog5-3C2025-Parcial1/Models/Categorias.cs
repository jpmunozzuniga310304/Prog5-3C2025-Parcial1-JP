using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prog5_3C2025_Parcial1.Models
{
    public class Categorias
    {
        [Key]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(255, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre 10 y 255 caracteres")]
        public string Descripcion { get; set; }

        [Required]
        [StringLength(10)]
        public string Estado { get; set; } // Activa / Inactiva

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime FechaCreacion { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? FechaModificacion { get; set; }

        public Categorias()
        {
            FechaCreacion = DateTime.Now;
            Estado = "Activa";
        }
    }
}
