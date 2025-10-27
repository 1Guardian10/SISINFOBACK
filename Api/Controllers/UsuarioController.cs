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
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuario _usuarioRepository;
        private readonly IMapper _mapper;
        private readonly CrearUsuario _crearUsuario;

        public UsuarioController(IUsuario usuarioRepositorio, IMapper mapper, CrearUsuario crearUsuario)
        {
            _usuarioRepository = usuarioRepositorio;
            _mapper = mapper;
            _crearUsuario = crearUsuario;
        }

        [HttpGet("Listar")]
        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _usuarioRepository.ObtenerTodosLosUsuarios();
            var usuarioDTOs = _mapper.Map<IEnumerable<ListarUsuarioDTO>>(usuarios);
            return Ok(usuarioDTOs);
        }

        [HttpPost("Crear")]
        public async Task<ActionResult> Create([FromBody] UsuarioDTO usuarioDTO)
        {
            try
            {
                //mapeo dto a entidad
                var usuario = _mapper.Map<Usuario>(usuarioDTO);

                //ejecutar el use case
                await _crearUsuario.ejecutarAsync(usuario);

                //retorno resultado
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { messaje = ex.Message });
            }
        }
        [HttpPut("Actualizar/{id}")]
        public async Task<ActionResult> Update([FromBody] UpdateUsuarioDTO usuarioDTO, Guid id)
        {
            try
            {
                //mapeo dto a entidad
                var usuario = _mapper.Map<Usuario>(usuarioDTO);
                //ejecutar el use case
                var actualizarUsuario = new ActualizarUsuario(_usuarioRepository);
                await actualizarUsuario.ejecutarAsync(usuario, id);
                //retorno resultado
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { messaje = ex.Message });
            }
        }

        [HttpPost("Login")]
        public async Task<ActionResult> Login([FromBody] UsuarioLoginDTO usuarioLoginDTO)
        {
            try
            {
                var usuarios = await _usuarioRepository.ObtenerTodosLosUsuarios();
                var usuario = usuarios.FirstOrDefault(u => u.correo == usuarioLoginDTO.correo && u.password == usuarioLoginDTO.password);
                if (usuario == null)
                {
                    return Unauthorized(new { message = "Credenciales inválidas." });
                }
                var usuarioDTO = _mapper.Map<UsuarioMiniDTO>(usuario);
                return Ok(usuarioDTO);
            }
            catch (Exception ex)
            {
                return BadRequest(new { messaje = ex.Message });
            }
        }
    }
}
