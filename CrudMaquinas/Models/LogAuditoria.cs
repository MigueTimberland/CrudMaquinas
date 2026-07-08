using System;

namespace CrudMaquinas.Models
{
    public class LogAuditoria
    {
        public int Id { get; set; }
        public string Entidad { get; set; } 
        public string Accion { get; set; }  
        public string ValoresNuevos { get; set; }
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; }
    }
}
