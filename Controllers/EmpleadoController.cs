
using CrudApi_2026.DTOs;
using CrudApi_2026.Entitis;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudApi_2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmpleadoController(AppDbContext contexto)
        {
            _context = contexto;
        }

        [HttpGet]
        [Route("lista")]
        public async Task<ActionResult<List<EmpleadoDTO>>> Get()
        {
            var listaEmpleado = await _context.Empleados.Include(p => p.PerfilReferencia).ToListAsync();
            var listaDTO = new List<EmpleadoDTO>();

            foreach (var item in listaEmpleado)
            {
                listaDTO.Add(new EmpleadoDTO
                {
                    IdEmpleado = item.IdEmpleado,
                    NombreCompleto = item.NombreCompleto,
                    Sueldo = item.Sueldo,
                    IdPerfil = item.IdPerfil,
                    NombrePerfil = item.PerfilReferencia.Nombre,

                });
            }


            return Ok(listaDTO);

        }
        [HttpGet]
        [Route("buscar/{id}")]
        public async Task<ActionResult<EmpleadoDTO>> Get(int id)
        {
            var DbEmpleado = await _context.Empleados.Include(p => p.PerfilReferencia).FirstOrDefaultAsync(e => e.IdEmpleado == id);

            if (DbEmpleado == null)
            {
                return NotFound($"No existe un empleado con el id {id}");
            }

            var DtoEmpleado = new EmpleadoDTO
            {
                IdEmpleado = DbEmpleado.IdEmpleado,
                NombreCompleto = DbEmpleado.NombreCompleto,
                Sueldo = DbEmpleado.Sueldo,
                IdPerfil = DbEmpleado.IdPerfil,
                NombrePerfil = DbEmpleado.PerfilReferencia?.Nombre
            };

            return Ok(DtoEmpleado);
        }


        [HttpPost]
        [Route("Guardar")]
        public async Task<ActionResult<EmpleadoDTO>> Guardar(EmpleadoDTO DTOEmpleado)
        {
            var empleadoDB = new Empleado
            {
                NombreCompleto = DTOEmpleado.NombreCompleto,
                Sueldo = DTOEmpleado.Sueldo,
                IdPerfil = DTOEmpleado.IdPerfil
            };
            await _context.Empleados.AddAsync(empleadoDB);
            await _context.SaveChangesAsync();
            return Ok("Empleado Guardado con Exito.........!!!");
        }
        [HttpPut]
        [Route("Editar")]
        public async Task<ActionResult<EmpleadoDTO>> Editar(EmpleadoDTO DtoEmpleado)
        {
            var EmpleadoDB = await _context.Empleados.Include(p => p.PerfilReferencia).
           Where(e => e.IdEmpleado == DtoEmpleado.IdEmpleado).FirstAsync();

            EmpleadoDB.NombreCompleto = DtoEmpleado.NombreCompleto;
            EmpleadoDB.Sueldo = DtoEmpleado.Sueldo;
            EmpleadoDB.IdPerfil = DtoEmpleado.IdPerfil;

            _context.Empleados.Update(EmpleadoDB);
            await _context.SaveChangesAsync();
            return Ok("Empleado Editado con Exito.........!!!");
        }
        [HttpDelete]
        [Route("Eliminar/{id}")]
        public async Task<ActionResult<EmpleadoDTO>> Eliminar(int id)
        {
            var empleadoDB = await _context.Empleados.FindAsync(id);

            if (empleadoDB == null) return NotFound("Empleado no encontrado");

            _context.Empleados.Remove(empleadoDB);
            await _context.SaveChangesAsync();

            return Ok("Empleado Eliminado con Exito.........!!!");
        }
    }
}
