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
    public class MetodoPagoController : ControllerBase
    {
        private readonly IMetodoPago _metodoRepository;
        private readonly IMapper _mapper;
        private readonly CrearMetodoPago _crearMetodoPago;

        public MetodoPagoController(IMetodoPago metodoRepository, IMapper mapper, CrearMetodoPago crearMetodoPago)
        {
            _metodoRepository = metodoRepository;
            _mapper = mapper;
            _crearMetodoPago = crearMetodoPago;
        }
        [HttpGet("Listar")]
        public async Task<IActionResult> GetAll()
        {
            var metodoPagos = await _metodoRepository.ObtenerTodosLosMedodosPago();
            var metodoPagoDTOs = _mapper.Map<IEnumerable<MetodoPagoDTO>>(metodoPagos);
            return Ok(metodoPagoDTOs);
        }

        [HttpPost("Crear")]
        public async Task<ActionResult> Create([FromBody] MetodoPagoCrearDTO rolDTO)
        {
            try
            {
                //mapeo dto a entidad
                var metodoPago = _mapper.Map<MetodoPago>(rolDTO);

                //ejecutar el use case
                await _crearMetodoPago.ejecutarAsync(metodoPago);

                //retorno resultado
                return Ok(metodoPago);
            }
            catch (Exception ex)
            {
                return BadRequest(new { messaje = ex.Message });
            }
        }
    }
}
