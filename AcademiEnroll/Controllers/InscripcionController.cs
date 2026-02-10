using AcademiEnroll.Data;
using AcademiEnroll.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;

namespace AcademiEnroll.Controllers
{
    public class InscripcionController : Controller
    {
        private readonly AcademiEnrollContext _context;

        public InscripcionController(AcademiEnrollContext context)
        {
            _context = context;
        }

        // GET: Inscripcion/Index
        public async Task<IActionResult> Index()
        {
            
            
            // Obtener el Id del Estudiante desde los claims
            var usuarioIdEstudiante = User.Claims.FirstOrDefault(c => c.Type == "IdEstudiante")?.Value;

            if (usuarioIdEstudiante == null)
            {
                return Unauthorized(); // El usuario no es un estudiante
            }

            var inscripciones = await _context.Inscripciones
                .Include(i => i.Materia)
                .Where(i => i.IdEstudiante == int.Parse(usuarioIdEstudiante))
                .ToListAsync();

            var materias = await _context.Materias
                .Include(m => m.Docente)
                .ToListAsync();

            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(e => e.IdEstudiante == int.Parse(usuarioIdEstudiante));
            ViewBag.Estudiante = estudiante;

            var periodoGlobal = await _context.PeriodoGlobal.FirstOrDefaultAsync();
            ViewBag.InscripcionesAbiertas = periodoGlobal?.InscripcionesAbiertas ?? true; // Default true if null
            ViewBag.PeriodoActual = periodoGlobal?.Periodo ?? 1;

            // Pasar a la vista las materias y las inscripciones actuales
            ViewBag.Inscripciones = inscripciones;
            return View(materias);
        }

        // GET: Inscripcion/Details/5
        public async Task<IActionResult> Details(int id)
        {
            // Obtener la materia de la base de datos
            var materia = await _context.Materias
                .Include(m => m.Docente)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (materia == null)
            {
                return NotFound(); // Si no se encuentra la materia, retorna NotFound
            }

            // Obtener el Id del Estudiante desde los claims
            var usuarioIdEstudiante = User.Claims.FirstOrDefault(c => c.Type == "IdEstudiante")?.Value;

            if (usuarioIdEstudiante == null)
            {
                return Unauthorized(); // El usuario no es un estudiante
            }

            var estudianteId = int.Parse(usuarioIdEstudiante);

            // Verificar si el estudiante ya está inscrito en esta materia
            var inscripcion = await _context.Inscripciones
                .FirstOrDefaultAsync(i => i.IdEstudiante == estudianteId && i.IdMateria == id);

            if (inscripcion != null)
            {
                // Si ya está inscrito, agregar detalles de la inscripción a la vista
                ViewBag.CodInscripcion = inscripcion.CodInscripcion;
                ViewBag.FechaInscripcion = inscripcion.FechaInscripcion; // Asegúrate de tener esta columna
            }

            return View(materia); // Solo muestra la materia (no la inscripción si no está inscrito)
        }

        // GET: Obtener detalles de la materia para modal (AJAX)
        [HttpGet]
        public async Task<IActionResult> GetMateriaDetails(int id)
        {
            var materia = await _context.Materias.Include(m => m.Docente).FirstOrDefaultAsync(m => m.Id == id);
            if (materia == null)
            {
                return NotFound();
            }
            return Json(new
            {
                id = materia.Id,
                nombre = materia.Nombre,
                codigo = materia.Codigo,
                idDocente = materia.IdDocente,
                nombreDocente = materia.Docente?.Nombre ?? "N/A",
                diaSemana = materia.DiaSemana ?? "N/A",
                horaInicio = materia.HoraInicio ?? "N/A",
                horaFin = materia.HoraFin ?? "N/A"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Retirar(int id)
        {
            var usuarioIdEstudiante = User.Claims.FirstOrDefault(c => c.Type == "IdEstudiante")?.Value;

            if (usuarioIdEstudiante == null)
            {
                return Unauthorized();
            }

            var estudianteId = int.Parse(usuarioIdEstudiante);

            // Verificar si las inscripciones están abiertas
            var periodoGlobal = await _context.PeriodoGlobal.FirstOrDefaultAsync();
            if (periodoGlobal != null && !periodoGlobal.InscripcionesAbiertas)
            {
                TempData["Error"] = "El periodo de inscripciones está cerrado. No puedes retirar materias.";
                return RedirectToAction(nameof(Index));
            }

            // Buscar la inscripción correspondiente
            var inscripcion = await _context.Inscripciones
                .FirstOrDefaultAsync(i => i.IdEstudiante == estudianteId && i.IdMateria == id);

            if (inscripcion == null)
            {
                TempData["Error"] = "No estás inscrito en esta materia.";
                return RedirectToAction(nameof(Index));
            }

            // Eliminar la inscripción
            _context.Inscripciones.Remove(inscripcion);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Materia retirada con éxito.";
            return RedirectToAction(nameof(Index));
        }


        // POST: Inscripcion/Inscribir/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Inscribir(int id)
        {
            var usuarioIdEstudiante = User.Claims.FirstOrDefault(c => c.Type == "IdEstudiante")?.Value;

            if (usuarioIdEstudiante == null)
            {
                return Json(new { success = false, message = "No tienes permiso para realizar esta acción." });
            }

            var estudianteId = int.Parse(usuarioIdEstudiante);

            // 1. Verificar si las inscripciones están abiertas
            var periodoGlobal = await _context.PeriodoGlobal.FirstOrDefaultAsync();
            if (periodoGlobal != null && !periodoGlobal.InscripcionesAbiertas)
            {
                return Json(new { success = false, message = "El periodo de inscripciones está cerrado. Solo puedes ver detalles." });
            }

            // Verificar cuántas materias tiene inscritas el estudiante
            var cantidadInscritas = await _context.Inscripciones
                .CountAsync(i => i.IdEstudiante == estudianteId);

            // Limitar a 5 materias
            if (cantidadInscritas >= 5)
            {
                return Json(new { success = false, message = "Ya has alcanzado el máximo de 5 materias inscritas." });
            }

            // Verificar si el estudiante ya está inscrito en esta materia
            var existenciaInscripcion = await _context.Inscripciones
                .FirstOrDefaultAsync(i => i.IdEstudiante == estudianteId && i.IdMateria == id);

            if (existenciaInscripcion != null)
            {
                return Json(new { success = false, message = "Ya estás inscrito en esta materia." });
            }

            // 2. Verificar Cupo Máximo
            var materia = await _context.Materias.FindAsync(id);
            if (materia != null)
            {
                var inscritosEnMateria = await _context.Inscripciones.CountAsync(i => i.IdMateria == id);
                if (inscritosEnMateria >= materia.CupoMaximo)
                {
                    return Json(new { success = false, message = "Clase llena. No hay cupos disponibles." });
                }
            }
            else
            {
                 return Json(new { success = false, message = "Materia no encontrada." });
            }

            // Crear la nueva inscripción
            var inscripcion = new Inscripciones
            {
                IdEstudiante = estudianteId,
                IdMateria = id
            };

            _context.Inscripciones.Add(inscripcion);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Materia inscrita" });
        }
    }
}