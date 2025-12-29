using AdministradorDeTareasGPT3.Models;
using Microsoft.EntityFrameworkCore;

namespace AdministradorDeTareasGPT3.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Tarea> Tareas { get; set; }
    }
}

