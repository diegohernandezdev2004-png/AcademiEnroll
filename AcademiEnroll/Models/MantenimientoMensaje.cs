using AcademiEnroll.Data;
using AcademiEnroll.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AcademiEnroll.Models
{
    public class MantenimientoMensaje
    {
        private readonly AcademiEnrollContext _context;

        public MantenimientoMensaje(AcademiEnrollContext context)
        {
            _context = context;
        }

        // Método para enviar un mensaje
        public async Task<bool> Enviar(Mensaje mensaje)
        {
            try
            {
                _context.Mensajes.Add(mensaje);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Método para obtener mensajes recibidos por un usuario
        public async Task<List<Mensaje>> ObtenerRecibidos(int idUsuario)
        {
            try
            {
                var mensajes = await _context.Mensajes
                    .Where(m => m.IdDestinatario == idUsuario)
                    .OrderByDescending(m => m.FechaEnvio)
                    .ToListAsync();

                // Cargar nombres de remitentes manualmente ya que no hay navegación directa a Usuario
                foreach (var msg in mensajes)
                {
                    var remitente = await _context.Usuarios.FindAsync(msg.IdRemitente);
                    msg.NombreRemitente = remitente?.Nombre ?? "Usuario Desconocido";
                }

                return mensajes;
            }
            catch (Exception)
            {
                return new List<Mensaje>();
            }
        }

        // Método para obtener mensajes enviados por un usuario
        public async Task<List<Mensaje>> ObtenerEnviados(int idUsuario)
        {
            try
            {
                var mensajes = await _context.Mensajes
                    .Where(m => m.IdRemitente == idUsuario)
                    .OrderByDescending(m => m.FechaEnvio)
                    .ToListAsync();

                // Cargar nombres de destinatarios
                foreach (var msg in mensajes)
                {
                    var destinatario = await _context.Usuarios.FindAsync(msg.IdDestinatario);
                    msg.NombreDestinatario = destinatario?.Nombre ?? "Usuario Desconocido";
                }

                return mensajes;
            }
            catch (Exception)
            {
                return new List<Mensaje>();
            }
        }

        // Método para marcar mensaje como leído
        public async Task<bool> MarcarComoLeido(int idMensaje)
        {
            try
            {
                var mensaje = await _context.Mensajes.FindAsync(idMensaje);
                if (mensaje != null)
                {
                    mensaje.Leido = true;
                    _context.Mensajes.Update(mensaje);
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        
        // Método para contar mensajes no leídos
        public async Task<int> ContarNoLeidos(int idUsuario)
        {
            return await _context.Mensajes.CountAsync(m => m.IdDestinatario == idUsuario && !m.Leido);
        }

        // Método para borrar un mensaje
        public async Task<bool> Borrar(int idMensaje)
        {
            try
            {
                var mensaje = await _context.Mensajes.FindAsync(idMensaje);
                if (mensaje != null)
                {
                    _context.Mensajes.Remove(mensaje);
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
