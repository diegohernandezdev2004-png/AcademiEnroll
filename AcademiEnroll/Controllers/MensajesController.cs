using AcademiEnroll.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;
using AcademiEnroll.Data;
using Microsoft.EntityFrameworkCore;
using System;

namespace AcademiEnroll.Controllers
{
    [Authorize]
    public class MensajesController : Controller
    {
        private readonly MantenimientoMensaje _mantenimientoMensaje;
        private readonly AcademiEnrollContext _context;

        public MensajesController(MantenimientoMensaje mantenimientoMensaje, AcademiEnrollContext context)
        {
            _mantenimientoMensaje = mantenimientoMensaje;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var correoUsuario = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(correoUsuario)) {
                return RedirectToAction("Login", "Cuenta");
            }

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo == correoUsuario);
            if (usuario == null) {
                return RedirectToAction("Login", "Cuenta");
            }

            ViewBag.Recibidos = await _mantenimientoMensaje.ObtenerRecibidos(usuario.IdUsuario);
            ViewBag.Enviados = await _mantenimientoMensaje.ObtenerEnviados(usuario.IdUsuario);
            ViewBag.IdUsuario = usuario.IdUsuario;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Enviar(int IdDestinatario, string Asunto, string Contenido)
        {
            var correoUsuario = User.FindFirst(ClaimTypes.Email)?.Value;
            var remitente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo == correoUsuario);
            if (remitente == null) {
                return Json(new { success = false, message = "Usuario no autenticado" });
            }

            var mensaje = new Mensaje
            {
                IdRemitente = remitente.IdUsuario,
                IdDestinatario = IdDestinatario,
                Asunto = Asunto,
                Contenido = Contenido,
                FechaEnvio = DateTime.Now,
                Leido = false
            };

            bool resultado = await _mantenimientoMensaje.Enviar(mensaje);
            return Json(new { success = resultado, message = resultado ? "Mensaje enviado" : "Error al enviar" });
        }

        [HttpPost]
        public async Task<IActionResult> MarcarLeido(int id)
        {
            bool resultado = await _mantenimientoMensaje.MarcarComoLeido(id);
            return Json(new { success = resultado });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            bool resultado = await _mantenimientoMensaje.Borrar(id);
            if (resultado)
                return Json(new { success = true, message = "Mensaje eliminado correctamente" });
            return Json(new { success = false, message = "Error al eliminar el mensaje" });
        }
    }
}
