using CrudApi_2026.Context;
using CrudApi_2026.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudApi_2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PerfilController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PerfilController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        [Route("lista")]
        public async Task<ActionResult <List<PerfilDTO>>> Get()
        {
            var listaPerfil = await _context.Perfiles.ToListAsync();
            var listaDTO = new List<PerfilDTO>();

            foreach (var item in listaPerfil)
            {
                listaDTO.Add(new PerfilDTO
                {
                    idPerfil = item.idPerfil,
                    Nombre = item.Nombre,

                });
            }


            return Ok(listaDTO);

        }
    }
}
