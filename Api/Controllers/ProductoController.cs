using Aplication.DTOs;
using Aplication.UseCases;
using AutoMapper;
using Domain.Entity;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting; 
using System.IO;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProducto _productoRepository;
        private readonly IMapper _mapper;
        private readonly CrearProducto _crearProducto;
        private readonly ActualizarProducto _actualizarProducto;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ProductoController(IProducto productoRepository, IMapper mapper, CrearProducto crearProducto, ActualizarProducto actualizarProducto
            , IWebHostEnvironment hostEnvironment,IHttpContextAccessor httpContextAccessor)
        {
            _productoRepository = productoRepository;
            _mapper = mapper;
            _crearProducto = crearProducto;
            _actualizarProducto = actualizarProducto;
            _hostEnvironment = hostEnvironment;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet("Listar")]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _productoRepository.ObtenerTodosLosProductos();
            var productoDTOs = _mapper.Map<IEnumerable<ProductoConCategoriaDTO>>(productos);
            return Ok(productoDTOs);
        }
        [HttpGet("Listar/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var producto =  await _productoRepository.ObtenerProductoPorId(id);
            if (producto == null)
            {
                return NotFound();
            }
            var productoDTO = _mapper.Map<ProductoDTO>(producto);
            return Ok(productoDTO);
        }

        [HttpPost("Crear")]
        public async Task<ActionResult> Create([FromForm] ProductoConImagenDTO productoDTO)
        {

            try
            {
                string? urlImagen = null;
                var archivo = productoDTO.ImagenArchivo;

                // VALIDACIÓN
                if (archivo != null && archivo.Length > 0)
                {
                    // Validación de tamaño (máximo 5MB)
                    if (archivo.Length > 5 * 1024 * 1024)
                    {
                        return BadRequest(new { message = "El archivo excede el tamaño máximo permitido (5MB)." });
                    }
                    // Validación de tipo (solo imágenes)
                    if (!archivo.ContentType.StartsWith("image/"))
                    {
                        return BadRequest(new { message = "El archivo debe ser un formato de imagen válido." });
                    }

                    //MOVER A STORAGE Y GENERAR URL

                    string nombreCarpeta = "productos_storage";
                    string rutaRaizContenido = _hostEnvironment.ContentRootPath;
                    string rutaDeGuardado = Path.Combine(rutaRaizContenido, "wwwroot", nombreCarpeta);

                    // Crear carpeta si no existe
                    if (!Directory.Exists(rutaDeGuardado))
                    {
                        Directory.CreateDirectory(rutaDeGuardado);
                    }

                    // Generar nombre de archivo único
                    string extension = Path.GetExtension(archivo.FileName);
                    string nombreArchivoUnico = Guid.NewGuid().ToString() + extension;
                    string rutaCompletaConNombre = Path.Combine(rutaDeGuardado, nombreArchivoUnico);

                    // Guardar el archivo físicamente
                    using (var fileStream = new FileStream(rutaCompletaConNombre, FileMode.Create))
                    {
                        await archivo.CopyToAsync(fileStream);
                    }

                    // Construir la URL
                    var request = _httpContextAccessor.HttpContext!.Request;
                    string urlBase = $"{request.Scheme}://{request.Host}";
                    urlImagen = $"{urlBase}/{nombreCarpeta}/{nombreArchivoUnico}";
                }

                var producto = _mapper.Map<Producto>(productoDTO);
                producto.imagen_url = urlImagen; // Asigna la URL generada
                producto.estado = "Pendiente";

                await _crearProducto.ejecutarAsync(producto);

                return Ok(producto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { messaje = ex.Message });
            }
        }
        [HttpPut("Actualizar/{id}")]
        public async Task<ActionResult> Update([FromForm] ProductoActualizarDTO productoDTO, Guid id)
        {
            try
            {
                //Obtener el producto existente...
                var productoExistente = await _productoRepository.ObtenerProductoPorId(id);
                if (productoExistente == null)
                {
                    return NotFound(new { message = "Producto no encontrado." });
                }

                string? urlImagenNueva = productoExistente.imagen_url;
                var archivo = productoDTO.ImagenArchivo;

                // LÓGICA DE ACTUALIZACIÓN DE IMAGEN
                if (archivo != null && archivo.Length > 0)
                {
                    // VALIDACIONES

                    string nombreCarpeta = "productos_storage";

                    string rutaRaizContenido = _hostEnvironment.ContentRootPath;
                    string rutaDeGuardado = Path.Combine(rutaRaizContenido, "wwwroot", nombreCarpeta);

                    // Crear carpeta si no existe (usa la ruta corregida)
                    if (!Directory.Exists(rutaDeGuardado))
                    {
                        Directory.CreateDirectory(rutaDeGuardado);
                    }

                    // Eliminar la imagen antigua si existe
                    if (!string.IsNullOrEmpty(productoExistente.imagen_url))
                    {
                        try
                        {
                            var uri = new Uri(productoExistente.imagen_url);
                            string nombreArchivoAnterior = Path.GetFileName(uri.LocalPath);

                            string rutaCompletaAnterior = Path.Combine(rutaDeGuardado, nombreArchivoAnterior);

                            if (System.IO.File.Exists(rutaCompletaAnterior))
                            {
                                System.IO.File.Delete(rutaCompletaAnterior);
                            }
                        }
                        catch (Exception)
                        {
                            // Manejo de excepción de eliminación
                        }
                    }


                    string extension = Path.GetExtension(archivo.FileName);
                    string nombreArchivoUnico = Guid.NewGuid().ToString() + extension;
                    string rutaCompletaConNombre = Path.Combine(rutaDeGuardado, nombreArchivoUnico);

                    using (var fileStream = new FileStream(rutaCompletaConNombre, FileMode.Create))
                    {
                        await archivo.CopyToAsync(fileStream);
                    }

                    // Generar la nueva URL
                    var request = _httpContextAccessor.HttpContext!.Request;
                    string urlBase = $"{request.Scheme}://{request.Host}";
                    urlImagenNueva = $"{urlBase}/{nombreCarpeta}/{nombreArchivoUnico}";
                }

                var productoActualizado = _mapper.Map<Producto>(productoDTO);
                productoActualizado.id = id;
                productoActualizado.imagen_url = urlImagenNueva; // Asigna la URL nueva o la antigua

                await _actualizarProducto.ejecutarAsync(productoActualizado, id);

                return Ok(productoActualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { messaje = ex.Message });
            }
        }
    }
}
