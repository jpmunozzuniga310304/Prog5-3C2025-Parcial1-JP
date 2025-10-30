using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prog5_3C2025_Parcial1.Models
{
    public enum EstadoPrestamo
    {
        Activo,
        Finalizado,
        Vencido
    }

    public class Prestamos
    {
        [Key]
        public int IdPrestamo { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El libro es obligatorio")]
        public int LibroId { get; set; }

        [Required(ErrorMessage = "La fecha de préstamo es obligatoria")]
        [DataType(DataType.DateTime)]
        public DateTime FechaPrestamo { get; set; }

        [Required(ErrorMessage = "La fecha de devolución programada es obligatoria")]
        [DataType(DataType.DateTime)]
        public DateTime FechaDevolucionProgramada { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? FechaDevolucionReal { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        public string Estado { get; set; }

        [StringLength(500, ErrorMessage = "Los comentarios no deben exceder los 500 caracteres")]
        public string Comentarios { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime FechaCreacion { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? FechaModificacion { get; set; }

        public Prestamos()
        {
            FechaCreacion = DateTime.Now;
        }
    }
}
