using AcademiEnroll.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Administrador.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly MantenimientoUsuario _mantenimientoUsuario;

        public UsuarioController(MantenimientoUsuario mantenimientoUsuario)
        {
            _mantenimientoUsuario = mantenimientoUsuario;
        }

    // GET: UsuarioController
    public async Task<ActionResult> Index()
        {  
            var usuarios = await _mantenimientoUsuario.ListarTodos();
            return View(usuarios);
        }

        // GET: UsuarioController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var usuario = await _mantenimientoUsuario.Consultar(id);
            return View(usuario);
        }

        // GET: UsuarioController/Create
        public ActionResult Create()
        {
            return RedirectToAction("Registro", "Cuenta", new { tipo = "Administrador" });
        }

        // POST: UsuarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(IFormCollection collection)
        {
            try
            {
                var usuario = new Usuario
                {
                    Nombre = collection["Nombre"],
                    Correo = collection["Correo"],
                    Clave = collection["Clave"],
                    Rol = collection["Rol"]
                };

                await _mantenimientoUsuario.Ingresar(usuario);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UsuarioController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var usuario = await _mantenimientoUsuario.Consultar(id);
            return View(usuario);
        }

        // POST: UsuarioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, IFormCollection collection)
        {
            try
            {
                var usuario = new Usuario
                {
                    IdUsuario = id,
                    Nombre = collection["Nombre"],
                    Correo = collection["Correo"],
                    Clave = collection["Clave"],
                    Rol = collection["Rol"]
                };

                await _mantenimientoUsuario.Modificar(usuario);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Obtener detalles del usuario para modal (AJAX)
        [HttpGet]
        public async Task<IActionResult> GetUserDetails(int id)
        {
            var usuario = await _mantenimientoUsuario.Consultar(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return Json(usuario);
        }

        // POST: Actualizar usuario desde modal (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserModal(int IdUsuario, string Nombre, string Correo, string Rol, string Clave)
        {
            if (string.IsNullOrEmpty(Nombre) || string.IsNullOrEmpty(Correo))
            {
                return Json(new { success = false, message = "Datos inválidos" });
            }

            try
            {
                var usuario = await _mantenimientoUsuario.Consultar(IdUsuario);
                if (usuario == null)
                {
                    return Json(new { success = false, message = "Usuario no encontrado" });
                }

                usuario.Nombre = Nombre;
                usuario.Correo = Correo;
                usuario.Rol = Rol;
                if (!string.IsNullOrEmpty(Clave))
                {
                    usuario.Clave = Clave;
                }

                await _mantenimientoUsuario.Modificar(usuario);
                return Json(new { success = true, message = "Usuario actualizado correctamente" });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Error al actualizar el usuario" });
            }
        }

        // POST: Eliminar usuario con confirmación (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUserConfirmed(int id)
        {
            try
            {
                var usuario = await _mantenimientoUsuario.Consultar(id);
                if (usuario == null)
                {
                    return Json(new { success = false, message = "No se encontró al usuario" });
                }

                await _mantenimientoUsuario.Borrar(id);
                return Json(new { success = true, message = "Usuario eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al eliminar: " + ex.Message });
            }
        }
    }
}
