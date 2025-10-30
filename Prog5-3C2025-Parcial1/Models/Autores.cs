using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prog5_3C2025_Parcial1.Models
{
    public class Autores
    {
        [Key]
        public int IdAutor { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(255, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 255 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        [StringLength(255, MinimumLength = 2, ErrorMessage = "Los apellidos deben tener entre 2 y 255 caracteres")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "La nacionalidad es obligatoria")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "La nacionalidad debe tener entre 4 y 50 caracteres")]
        public string Nacionalidad { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "La biografía es obligatoria")]
        [StringLength(500, MinimumLength = 20, ErrorMessage = "La biografía debe tener entre 20 y 500 caracteres")]
        public string Biografia { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime FechaCreacion { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? FechaModificacion { get; set; }

        public Autores()
        {
            FechaCreacion = DateTime.Now;
        }
    }
}
