using AcademiEnroll.Data;
using AcademiEnroll.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AcademiEnroll.Controllers
{
    public class CarrerasController : Controller
    {
        private readonly AcademiEnrollContext _context;

        public CarrerasController(AcademiEnrollContext context)
        {
            _context = context;
        }

        // GET: Carreras
        public async Task<IActionResult> Index()
        {
            var userRol = User.FindFirst("Rol")?.Value;
            if (userRol != "Administrador")
            {
                return Unauthorized("Estimado Usuario, usted no es un Administrador.");
            }
            
            // Cargar facultades para el modal de creación/edición si decidimos ponerlo ahí, 
            // o simplemente para tener la lista disponible
             ViewBag.Facultades = await _context.Facultades.ToListAsync();

            return View(await _context.Carreras.Include(c => c.Facultad).ToListAsync());
        }

        // GET: Carreras/Create
        public IActionResult Create()
        {
             var userRol = User.FindFirst("Rol")?.Value;
            if (userRol != "Administrador")
            {
                return Unauthorized("Estimado Usuario, usted no es un Administrador.");
            }
            ViewBag.Facultades = _context.Facultades.ToList();
            return View();
        }

        // POST: Carreras/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCarrera,Nombre,Codigo,Descripcion,IdFacultad")] Carrera carrera)
        {
            if (ModelState.IsValid)
            {
                _context.Add(carrera);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Facultades = _context.Facultades.ToList();
            return View(carrera);
        }

        // GET: Carreras/GetCarreraDetails (AJAX)
        [HttpGet]
        public async Task<IActionResult> GetCarreraDetails(int id)
        {
            var carrera = await _context.Carreras
                .Include(c => c.Facultad)
                .FirstOrDefaultAsync(m => m.IdCarrera == id);
                
            if (carrera == null)
            {
                return NotFound();
            }
            
            // Return JSON compatible with the JS
            return Json(new {
                idCarrera = carrera.IdCarrera,
                nombre = carrera.Nombre,
                codigo = carrera.Codigo,
                descripcion = carrera.Descripcion,
                idFacultad = carrera.IdFacultad,
                facultadNombre = carrera.Facultad?.Nombre ?? "Sin Facultad"
            });
        }

        // POST: Carreras/UpdateCarreraModal (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCarreraModal(int IdCarrera, string Nombre, string Codigo, string Descripcion, int? IdFacultad)
        {
            if (IdCarrera <= 0 || string.IsNullOrEmpty(Nombre) || string.IsNullOrEmpty(Codigo))
            {
                 return Json(new { success = false, message = "Datos inválidos" });
            }

            try
            {
                var carrera = await _context.Carreras.FindAsync(IdCarrera);
                if (carrera == null)
                {
                    return Json(new { success = false, message = "Carrera no encontrada" });
                }

                carrera.Nombre = Nombre;
                carrera.Codigo = Codigo;
                carrera.Descripcion = Descripcion ?? "";
                carrera.IdFacultad = IdFacultad;

                _context.Update(carrera);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Carrera actualizada correctamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al actualizar: " + ex.Message });
            }
        }

        // POST: Carreras/DeleteCarreraConfirmed (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCarreraConfirmed(int id)
        {
            try
            {
                var carrera = await _context.Carreras.FindAsync(id);
                if (carrera != null)
                {
                    _context.Carreras.Remove(carrera);
                    await _context.SaveChangesAsync();
                     return Json(new { success = true, message = "Carrera eliminada correctamente" });
                }
                return Json(new { success = false, message = "Carrera no encontrada" });
            }
            catch(Exception ex)
            {
                 return Json(new { success = false, message = "Error al eliminar: " + ex.Message });
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            return RedirectToAction(nameof(Index));
        }
        
        public async Task<IActionResult> Delete(int? id)
        {
             return RedirectToAction(nameof(Index));
        }

        private bool CarreraExists(int id)
        {
            return _context.Carreras.Any(e => e.IdCarrera == id);
        }
    }
}
