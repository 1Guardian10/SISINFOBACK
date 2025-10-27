using Aplication.UseCases;
using AutoMapper;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleController : ControllerBase
    {
        private readonly IDetallePedido _detallePedidoService;
        private readonly IMapper _mapper;
        private readonly CrearDetalle _crearDetalle;
        public DetalleController(IDetallePedido detallePedidoService, IMapper mapper, CrearDetalle crearDetalle)
        {
            _detallePedidoService = detallePedidoService;
            _mapper = mapper;
            _crearDetalle = crearDetalle;
        }

        [HttpPost("Crear")]
        public async Task<IActionResult> CrearDetalle([FromBody] Aplication.DTOs.CrearDetalleDTO detalleDTO)
        {
            var detalle = _mapper.Map<Domain.Entity.DetallePedido>(detalleDTO);
            await _crearDetalle.ejecutarAsync(detalle);
            var detalleCreadoDTO = _mapper.Map<Aplication.DTOs.DetalleDTO>(detalle);
            return Ok(detalleCreadoDTO);
        }
        [HttpGet("Listar")]
        public async Task<IActionResult> GetAll()
        {
            var detalles = await _detallePedidoService.ObtenerTodosLosDetallesPedido();
            var detalleDTOs = _mapper.Map<IEnumerable<Aplication.DTOs.DetalleDTO>>(detalles);
            return Ok(detalleDTOs);
        }
        [HttpGet("Listar/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var detalle = await _detallePedidoService.ObtenerDetallePorId(id);
            if (detalle == null)
            {
                return NotFound();
            }
            var detalleDTO = _mapper.Map<Aplication.DTOs.DetalleDTO>(detalle);
            return Ok(detalleDTO);
        }
    }
}
