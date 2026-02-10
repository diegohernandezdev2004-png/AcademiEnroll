using AcademiEnroll.Data;
using AcademiEnroll.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AcademiEnroll.Controllers
{
    public class FacultadesController : Controller
    {
        private readonly AcademiEnrollContext _context;

        public FacultadesController(AcademiEnrollContext context)
        {
            _context = context;
        }

        // GET: Facultades
        public async Task<IActionResult> Index()
        {
            var userRol = User.FindFirst("Rol")?.Value;
            if (userRol != "Administrador")
            {
                return Unauthorized("Estimado Usuario, usted no es un Administrador.");
            }
            return View(await _context.Facultades.ToListAsync());
        }

        // GET: Facultades/Create
        // We will stick to a separate view for Create to match the pattern user seems to accept for "new items", 
        // though Modals are requested for Edit/Delete.
        public IActionResult Create()
        {
            var userRol = User.FindFirst("Rol")?.Value;
            if (userRol != "Administrador")
            {
                return Unauthorized("Estimado Usuario, usted no es un Administrador.");
            }
            return View();
        }

        // POST: Facultades/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdFacultad,Nombre,Descripcion")] Facultad facultad)
        {
            if (ModelState.IsValid)
            {
                _context.Add(facultad);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(facultad);
        }

        // AJAX Methods for Modals

        // GET: Facultades/GetFacultadDetails
        [HttpGet]
        public async Task<IActionResult> GetFacultadDetails(int id)
        {
            var facultad = await _context.Facultades.FindAsync(id);
            if (facultad == null)
            {
                return NotFound();
            }
            return Json(facultad);
        }

        // POST: Facultades/UpdateFacultadModal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateFacultadModal(int IdFacultad, string Nombre, string Descripcion)
        {
            if (IdFacultad <= 0 || string.IsNullOrEmpty(Nombre))
            {
                return Json(new { success = false, message = "Datos inválidos" });
            }

            try
            {
                var facultad = await _context.Facultades.FindAsync(IdFacultad);
                if (facultad == null)
                {
                    return Json(new { success = false, message = "Facultad no encontrada" });
                }

                facultad.Nombre = Nombre;
                facultad.Descripcion = Descripcion ?? "";

                _context.Update(facultad);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Facultad actualizada correctamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al actualizar: " + ex.Message });
            }
        }

        // POST: Facultades/DeleteFacultadConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFacultadConfirmed(int id)
        {
            try
            {
                var facultad = await _context.Facultades.FindAsync(id);
                if (facultad != null)
                {
                    // Check if there are related careers?
                    // The relationship is SetNull, so it's safe to delete. 
                    // However, we might want to warn or check. For now, following EF behavior.
                    
                    _context.Facultades.Remove(facultad);
                    await _context.SaveChangesAsync();
                    return Json(new { success = true, message = "Facultad eliminada correctamente" });
                }
                return Json(new { success = false, message = "Facultad no encontrada" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al eliminar: " + ex.Message });
            }
        }
    }
}
