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
    public class PedidoController : ControllerBase
    {
        private readonly IPedido _pedidoRepository;
        private readonly IMapper _mapper;
        private readonly CrearPedido _crearPedido;
        private readonly RegistrarPedido _registrarPedido;
        private readonly ActualizarPedido _actualizarPedido;

        public PedidoController(IPedido pedidoRepository, IMapper mapper, CrearPedido crearPedido, RegistrarPedido registrarPedido, ActualizarPedido actualizarPedido)
        {
            _pedidoRepository = pedidoRepository;
            _mapper = mapper;
            _crearPedido = crearPedido;
            _registrarPedido = registrarPedido;
            _actualizarPedido = actualizarPedido;
        }
        [HttpGet("Listar")]
        public async Task<IActionResult> GetAll()
        {
            var pedidos = await _pedidoRepository.ObtenerTodosLosPedidos();
            var pedidoDTOs = _mapper.Map<IEnumerable<PedidoResponseDTO>>(pedidos);
            return Ok(pedidoDTOs);
        }
        [HttpGet("Listar/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var pedido = await _pedidoRepository.ObtenerPedidoPorId(id);
            if (pedido == null)
            {
                return NotFound();
            }
            var pedidoDTO = _mapper.Map<PedidoResponseDTO>(pedido);
            return Ok(pedidoDTO);
        }
        [HttpPost("Crear")]
        public async Task<ActionResult> Create([FromBody] CrearPedidoDTO pedidoDTO)
        {
            try
            {
                //mapeo dto a entidad
                var pedido = _mapper.Map<Pedido>(pedidoDTO);

                //ejecutar el use case
                await _crearPedido.ejecutarAsync(pedido);

                //retorno resultado
                return Ok(pedido);
            }
            catch (Exception ex)
            {
                return BadRequest(new { messaje = ex.Message });
            }
        }
        [HttpPost("Registrar")]
        public async Task<IActionResult> Registrar([FromBody] PedidoRequestDTO pedido)
        {
            try
            {
                if (pedido == null || pedido.Detalles == null || pedido.Detalles.Count == 0)
                    return BadRequest(new { message = "Pedido o detalles inválidos." });

                // mapear request -> DTOs de aplicación
                var crearPedidoDto = _mapper.Map<CrearPedidoDTO>(pedido);
                var detallesCrear = _mapper.Map<IEnumerable<CrearDetalleDTO>>(pedido.Detalles);

                // ejecutar caso de uso
                var pedidoCreado = await _registrarPedido.EjecutarAsync(crearPedidoDto, detallesCrear);

                // recargar pedido con navegaciones si tu repositorio lo soporta
                var pedidoConNav = await _pedidoRepository.ObtenerPedidoPorId(pedidoCreado.id) ?? pedidoCreado;

                var dto = _mapper.Map<PedidoDTO>(pedidoConNav);
                return CreatedAtAction(nameof(GetById), new { id = dto.id }, dto);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.Message ?? ex.Message;
                var inner2 = ex.InnerException?.InnerException?.Message;
                return StatusCode(500, new { message = "Error interno", detail = inner, innerInner = inner2 });
            }
        }
        [HttpPut("Actualizar/{id}")]
        public async Task<IActionResult> Actualizar([FromBody] UpdatePedidoDTO pedidoDTO, Guid id)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var pedidoExistente = await _pedidoRepository.ObtenerPedidoPorId(id);
                if (pedidoExistente == null)
                    return NotFound(new { message = "Pedido no encontrado." });

                // aplicar cambios del DTO sobre la entidad existente
                _mapper.Map(pedidoDTO, pedidoExistente);
                pedidoExistente.id = id;

                await _actualizarPedido.ejecutarAsync(pedidoExistente, id);

                // devolver un objeto sin relaciones recursivas para evitar ciclos en la serialización
                var respuesta = new
                {
                    id = pedidoExistente.id,
                    fecha_pedido = pedidoExistente.fecha_pedido,
                    total = pedidoExistente.total,
                    estado = pedidoExistente.estado,
                    id_usuario = pedidoExistente.id_usuario,
                    id_metodo_pago = pedidoExistente.id_metodo_pago
                };

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.Message ?? ex.Message;
                return StatusCode(500, new { message = "Error al actualizar", detail = inner });
            }
        }
    }

}
