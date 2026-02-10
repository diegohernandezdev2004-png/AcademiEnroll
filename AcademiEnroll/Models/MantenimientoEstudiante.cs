using AcademiEnroll.Data;
using AcademiEnroll.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AcademiEnroll.Models
{
 
     public class MantenimientoEstudiante
    {
        private readonly AcademiEnrollContext _context;

        public MantenimientoEstudiante(AcademiEnrollContext context)
        {
            _context = context;
        }

        public async Task<int> Ingresar(Estudiante estudiante)
        {
            _context.Estudiantes.Add(estudiante);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<Carrera>> ListarCarreras()
        {
            return await _context.Carreras.ToListAsync();
        }

        public async Task<List<Estudiante>> ListarTodos()
        {
            return await _context.Estudiantes.Include(e => e.Carrera).ToListAsync();
        }

        public async Task<Estudiante> Consultar(int id)
        {
            return await _context.Estudiantes.Include(e => e.Carrera).FirstOrDefaultAsync(m => m.IdEstudiante == id);
        }

        public async Task<int> Modificar(Estudiante estudiante)
        {
            _context.Estudiantes.Update(estudiante);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> Borrar(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }

        public async Task BorrarUsuario(int idUsuario)
        {
            // Buscar el estudiante asociado al usuario
            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(e => e.IdUsuario == idUsuario);

            if (estudiante != null)
            {
                // 1. Eliminar todas las inscripciones del estudiante
                var inscripciones = await _context.Inscripciones
                    .Where(i => i.IdEstudiante == estudiante.IdEstudiante)
                    .ToListAsync();
                
                if (inscripciones.Any())
                {
                    _context.Inscripciones.RemoveRange(inscripciones);
                }

                // 2. Eliminar todas las materias aprobadas del estudiante
                var materiasAprobadas = await _context.MateriasAprobadas
                    .Where(m => m.IdEstudiante == estudiante.IdEstudiante)
                    .ToListAsync();
                
                if (materiasAprobadas.Any())
                {
                    _context.MateriasAprobadas.RemoveRange(materiasAprobadas);
                }

                // 3. Eliminar el estudiante
                _context.Estudiantes.Remove(estudiante);
            }

            // 4. Eliminar el usuario
            var usuario = await _context.Usuarios.FindAsync(idUsuario);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
            }

            // Guardar todos los cambios
            await _context.SaveChangesAsync();
        }
    }
}

