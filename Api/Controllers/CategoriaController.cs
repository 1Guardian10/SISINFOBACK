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
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoria _categoriaRepository;
        private readonly IMapper _mapper;
        private readonly CrearCategoria _crearCategoria;

        public CategoriaController(ICategoria categoriaRepository, IMapper mapper, CrearCategoria crearCategoria)
        {
            _categoriaRepository = categoriaRepository;
            _mapper = mapper;
            _crearCategoria = crearCategoria;
        }
        [HttpGet("Listar")]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _categoriaRepository.ObtenerTodosLasCategorias();
            var categoriaDTOs = _mapper.Map<IEnumerable<CategoriaDTO>>(categorias);
            return Ok(categoriaDTOs);
        }

        [HttpPost("Crear")]
        public async Task<ActionResult> Create([FromBody] CategoriaCrearDTO CategoriaDto)
        {
            try
            {
                //mapeo dto a entidad
                var categoria = _mapper.Map<Categoria>(CategoriaDto);

                //ejecutar el use case
                await _crearCategoria.ejecutarAsync(categoria);

                //retorno resultado
                return Ok(categoria);
            }
            catch (Exception ex)
            {
                return BadRequest(new { messaje = ex.Message });
            }
        }
    }
}
