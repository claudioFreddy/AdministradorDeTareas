using System;
using System.ComponentModel.DataAnnotations;

namespace AdministradorDeTareasGPT3.Models
{
    public class Tarea
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; }

        public bool EstaCompleta { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}

