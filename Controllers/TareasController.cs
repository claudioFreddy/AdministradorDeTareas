using AdministradorDeTareasGPT3.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace AdministradorDeTareasGPT3.Controllers
{
    public class TareasController : Controller
    {
        private readonly AppDbContext _context;

        public TareasController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var tareas = _context.Tareas.ToList();
            return View(tareas);
        }

        [HttpPost]
        public IActionResult Crear(string titulo)
        {
            if (!string.IsNullOrWhiteSpace(titulo))
            {
                _context.Tareas.Add(new Tarea { Titulo = titulo });
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AlternarEstado(int id)
        {
            var tarea = _context.Tareas.Find(id);
            if (tarea != null)
            {
                tarea.EstaCompleta = !tarea.EstaCompleta;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
