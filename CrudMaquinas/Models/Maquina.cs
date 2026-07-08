using System;
using System.ComponentModel.DataAnnotations;

namespace CrudMaquinas.Models
{
    public class Maquina
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Codigo { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(100)]
        public string Marca { get; set; }

        [Required]
        [StringLength(100)]
        public string Modelo { get; set; }

        [Required]
        [StringLength(100)]
        public string Serie { get; set; }

        [Required]
        [StringLength(20)]
        public string Estado { get; set; }

        [StringLength(100)]
        public string Ubicacion { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}