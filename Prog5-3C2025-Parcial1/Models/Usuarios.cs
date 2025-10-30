using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prog5_3C2025_Parcial1.Models
{
    public class Usuarios
    {
        [Key]
        public int Iddelusuarios { get; set; }

        [Required(ErrorMessage = "El Nombre y Apellido es obligatorio")]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "El Nombre y Apellido debe tener entre 3 y 255 caracteres")]
        public string NombreCompleto { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
        public string CorreoElectronico { get; set; }

        [Required(ErrorMessage = "La clave es obligatoria")]
        [StringLength(100, MinimumLength = 12, ErrorMessage = "La clave debe tener mínimo 12 caracteres")]
        [DataType(DataType.Password)]
        public string Contraseña { get; set; }

        [Required(ErrorMessage = "La provincia es obligatoria")]
        [Range(1, 7, ErrorMessage = "La provincia debe estar entre 1 y 7")]
        public int ProvinciaId { get; set; }

        [Required(ErrorMessage = "El cantón es obligatorio")]
        public int CantonId { get; set; }

        [Required(ErrorMessage = "El distrito es obligatorio")]
        public int DistritoId { get; set; }

        public string Telefono { get; set; }

        [Required]
        [StringLength(10)]
        public string Estado { get; set; }  // Activo / Inactivo
        public Usuarios()
        {
            Estado = "Activo";
        }
    }
}
