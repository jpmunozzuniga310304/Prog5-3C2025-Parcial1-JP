using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prog5_3C2025_Parcial1.Models
{
    public enum Formato
    {
        PDF,
        EPUB,
        MOBI
    }

    public enum Disponibilidad
    {
        Disponible,
        Prestado,
        EnMantenimiento
    }

    public class Libros
    {
        [Key]
        public int IdLibro { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "El título debe tener entre 3 y 150 caracteres")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria")]
        public int CategoriaId { get; set; }

        public string ImagenPortada { get; set; }

        [Required(ErrorMessage = "El año de publicación es obligatorio")]
        [Range(1800, 2100, ErrorMessage = "El año de publicación debe estar entre 1800 y el año actual")]
        public int AñoPublicacion { get; set; }

        [Required(ErrorMessage = "La editorial es obligatoria")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "La editorial debe tener entre 3 y 100 caracteres")]
        public string Editorial { get; set; }

        [Required(ErrorMessage = "La sinopsis es obligatoria")]
        [StringLength(1000, MinimumLength = 30, ErrorMessage = "La sinopsis debe tener entre 30 y 1000 caracteres")]
        public string Sinopsis { get; set; }

        [Required(ErrorMessage = "El formato es obligatorio y debe elegir en PDF,EPUB y MOBI")]
        public string Formato { get; set; }

        [Required(ErrorMessage = "La disponibilidad es obligatoria, debes elegir prestado o en mantenimiento")]
        public string Disponibilidad { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime FechaCreacion { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? FechaModificacion { get; set; }

        public Libros()
        {
            FechaCreacion = DateTime.Now;
        }
    }
}
