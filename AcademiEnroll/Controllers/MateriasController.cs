using AcademiEnroll.Data;
using AcademiEnroll.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;
namespace AcademiEnroll.Controllers
{
    public class MateriasController : Controller
    {
        private readonly AcademiEnrollContext _context;
        public MateriasController(AcademiEnrollContext context)
        {
            _context = context;
        }
        // GET: Materias
        public async Task<IActionResult> Index()
        {
            var correoUsuario = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(correoUsuario))
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var materias = await _context.Materias.Include(m => m.Docente).ToListAsync();
            ViewBag.Docentes = new SelectList(_context.Docentes, "IdDocente", "Nombre");
            return View(materias);
        }
        // GET: Materias/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var correoUsuario = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(correoUsuario))
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var materia = await _context.Materias.Include(m => m.Docente).FirstOrDefaultAsync(m => m.Id == id);
            if (materia == null)
            {
                return NotFound();
            }
            return View(materia);
        }

        // GET: Materias/Create
        public IActionResult Create()
        {
            var correoUsuario = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(correoUsuario))
            {
                return RedirectToAction("Login", "Cuenta");
            }

            // Aquí pasamos la lista de docentes a la vista.
            ViewBag.Docentes = new SelectList(_context.Docentes, "IdDocente", "Nombre");
            return View();
        }


        // POST: Materias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Codigo,IdDocente,Aula,DiaSemana,HoraInicio,HoraFin,CupoMaximo")] Materia materia)
        {
            if (ModelState.IsValid)
            {
                // Validar colisiones de horarios
                if (!string.IsNullOrEmpty(materia.DiaSemana) && 
                    !string.IsNullOrEmpty(materia.HoraInicio) && 
                    !string.IsNullOrEmpty(materia.HoraFin))
                {
                    // Verificar colisión de profesor
                    var colisionProfesor = await _context.Materias
                        .Where(m => m.IdDocente == materia.IdDocente && 
                                   m.DiaSemana == materia.DiaSemana &&
                                   ((m.HoraInicio.CompareTo(materia.HoraInicio) <= 0 && m.HoraFin.CompareTo(materia.HoraInicio) > 0) ||
                                    (m.HoraInicio.CompareTo(materia.HoraFin) < 0 && m.HoraFin.CompareTo(materia.HoraFin) >= 0) ||
                                    (m.HoraInicio.CompareTo(materia.HoraInicio) >= 0 && m.HoraFin.CompareTo(materia.HoraFin) <= 0)))
                        .FirstOrDefaultAsync();

                    if (colisionProfesor != null)
                    {
                        ModelState.AddModelError("", $"El profesor ya tiene una clase asignada el {materia.DiaSemana} de {colisionProfesor.HoraInicio} a {colisionProfesor.HoraFin}");
                        ViewData["Docentes"] = new SelectList(_context.Docentes, "IdDocente", "Nombre", materia.IdDocente);
                        return View(materia);
                    }

                    // Verificar colisión de aula
                    if (!string.IsNullOrEmpty(materia.Aula))
                    {
                        var colisionAula = await _context.Materias
                            .Where(m => m.Aula == materia.Aula && 
                                       m.DiaSemana == materia.DiaSemana &&
                                       ((m.HoraInicio.CompareTo(materia.HoraInicio) <= 0 && m.HoraFin.CompareTo(materia.HoraInicio) > 0) ||
                                        (m.HoraInicio.CompareTo(materia.HoraFin) < 0 && m.HoraFin.CompareTo(materia.HoraFin) >= 0) ||
                                        (m.HoraInicio.CompareTo(materia.HoraInicio) >= 0 && m.HoraFin.CompareTo(materia.HoraFin) <= 0)))
                            .FirstOrDefaultAsync();

                        if (colisionAula != null)
                        {
                            ModelState.AddModelError("", $"El aula {materia.Aula} ya está ocupada el {materia.DiaSemana} de {colisionAula.HoraInicio} a {colisionAula.HoraFin}");
                            ViewData["Docentes"] = new SelectList(_context.Docentes, "IdDocente", "Nombre", materia.IdDocente);
                            return View(materia);
                        }
                    }
                }

                // Usar Entity Framework para agregar la materia directamente
                _context.Materias.Add(materia);

                // Guardar los cambios en la base de datos
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // Si el modelo no es válido, volver a cargar la lista de docentes
            ViewData["Docentes"] = new SelectList(_context.Docentes, "IdDocente", "Nombre", materia.IdDocente);
            return View(materia);
        }

        // GET: Materias/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var correoUsuario = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(correoUsuario))
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var userRol = User.FindFirst("Rol")?.Value;
            if (userRol != "Administrador")
            {
                return Unauthorized("Estimado Usuario, usted no es un Administrador.");
            }

            var materia = await _context.Materias.Include(m => m.Docente)
                                                 .FirstOrDefaultAsync(m => m.Id == id);

            if (materia == null)
            {
                return NotFound();
            }

            // Pasamos la lista de docentes al ViewBag
            ViewBag.Docentes = new SelectList(_context.Docentes, "IdDocente", "Nombre", materia.IdDocente);

            return View(materia);
        }

        // POST: Materias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Codigo,IdDocente,CupoMaximo")] Materia materia)
        {
            if (id != materia.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(materia);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MateriaExists(materia.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            // Si hubo un error, se pasa nuevamente la lista de docentes al ViewBag
            ViewBag.Docentes = new SelectList(_context.Docentes, "IdDocente", "Nombre", materia.IdDocente);
            return View(materia);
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
            return Json(new { 
                id = materia.Id, 
                nombre = materia.Nombre, 
                codigo = materia.Codigo, 
                idDocente = materia.IdDocente,
                cupoMaximo = materia.CupoMaximo, // Nuevo campo
                nombreDocente = materia.Docente?.Nombre ?? "N/A"
            });
        }

        // POST: Actualizar materia desde modal (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateMateriaModal(int Id, string Nombre, string Codigo, int IdDocente, int CupoMaximo)
        {
            if (string.IsNullOrEmpty(Nombre) || string.IsNullOrEmpty(Codigo))
            {
                return Json(new { success = false, message = "Datos inválidos" });
            }

            try
            {
                var materia = await _context.Materias.FindAsync(Id);
                if (materia == null)
                {
                    return Json(new { success = false, message = "Materia no encontrada" });
                }

                materia.Nombre = Nombre;
                materia.Codigo = Codigo;
                materia.IdDocente = IdDocente;
                materia.CupoMaximo = CupoMaximo; // Nuevo campo

                _context.Update(materia);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Materia actualizada correctamente" });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Error al actualizar la materia" });
            }
        }

        // POST: Eliminar materia con confirmación (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMateriaConfirmed(int id)
        {
            try
            {
                var userRol = User.FindFirst("Rol")?.Value;
                if (userRol != "Administrador")
                {
                    return Json(new { success = false, message = "No tienes permisos para realizar esta acción" });
                }

                var materia = await _context.Materias.FindAsync(id);
                if (materia == null)
                {
                    return Json(new { success = false, message = "No se encontró la materia" });
                }

                _context.Materias.Remove(materia);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Materia eliminada correctamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al eliminar: " + ex.Message });
            }
        }

        private bool MateriaExists(int id)
        {
            return _context.Materias.Any(e => e.Id == id);
        }
    }
}