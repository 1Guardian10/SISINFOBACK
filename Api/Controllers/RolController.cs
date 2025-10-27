using Aplication.DTOs;
using Aplication.UseCases;
using AutoMapper;
using Domain.Entity;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolController : ControllerBase
    {
        private readonly IRol _rolRepository;
        private readonly IMapper _mapper;
        private readonly CrearRol _crearRol;

        public RolController(IRol rolRepository, IMapper mapper, CrearRol crearRol)
        {
            _rolRepository = rolRepository;
            _mapper = mapper;
            _crearRol = crearRol;
        }

        [HttpGet("Listar")]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _rolRepository.ObtenerTodosLosRoles();
            var rolesDTOs = _mapper.Map<IEnumerable<ListarRolDTO>>(roles);
            return Ok(rolesDTOs);
        }

        [HttpPost("Crear")]
        public async Task<ActionResult> Create([FromBody] RolDTO rolDTO)
        {
            try
            {
                //mapeo dto a entidad
                var rol = _mapper.Map<Rol>(rolDTO);

                //ejecutar el use case
                await _crearRol.ejecutarAsync(rol);

                //retorno resultado
                return Ok(rol);
            }
            catch (Exception ex)
            {
                return BadRequest(new { messaje = ex.Message });
            }
        }
    }
}
