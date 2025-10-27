using Aplication.DTOs;
using Domain.Entity;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportesVentasController : ControllerBase
    {
        private readonly IPedido _pedidoRepository;
        public ReportesVentasController(IPedido pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }

        // Ventas por período: period = "daily" | "weekly" | "monthly" | "yearly"
        [HttpGet("PorPeriodo")]
        public async Task<IActionResult> VentasPorPeriodo(DateTime? start = null, DateTime? end = null, string period = "mensual")
        {
            var pedidos = await _pedidoRepository.ObtenerTodosLosPedidos();
            var q = pedidos.AsQueryable();

            if (start.HasValue) q = q.Where(p => p.fecha_pedido >= start.Value);
            if (end.HasValue) q = q.Where(p => p.fecha_pedido <= end.Value);

            // excluir cancelados/devueltos
            q = q.Where(p => p.estado == null || !(p.estado.Equals("Cancelado", StringComparison.OrdinalIgnoreCase) || p.estado.Equals("Devuelto", StringComparison.OrdinalIgnoreCase)));

            var grouped = period.ToLower() switch
            {
                "diario" => q.GroupBy(p => p.fecha_pedido.Date)
                            .Select(g => new VentasPeriodoDTO { Periodo = g.Key.ToString("yyyy-MM-dd"), TotalCantidad = g.SelectMany(p => p.detalles_pedido ?? Enumerable.Empty<DetallePedido>()).Sum(d => d.cantidad), TotalMonto = g.Sum(p => p.total) }),
                "mensual" => q.GroupBy(p => new {
                    p.fecha_pedido.Year,
                    Week = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(p.fecha_pedido, CalendarWeekRule.FirstDay, DayOfWeek.Monday)
                }).Select(g => new VentasPeriodoDTO
                  {
                      Periodo = $"{g.Key.Year}-W{g.Key.Week}",
                      TotalCantidad = g.SelectMany(p => p.detalles_pedido ?? Enumerable.Empty<DetallePedido>()).Sum(d => d.cantidad),
                      TotalMonto = g.Sum(p => p.total)
                  }),
                "anual" => q.GroupBy(p => p.fecha_pedido.Year)
                             .Select(g => new VentasPeriodoDTO { Periodo = g.Key.ToString(), TotalCantidad = g.SelectMany(p => p.detalles_pedido ?? Enumerable.Empty<DetallePedido>()).Sum(d => d.cantidad), TotalMonto = g.Sum(p => p.total) }),
                _ => q.GroupBy(p => new { p.fecha_pedido.Year, p.fecha_pedido.Month })
                      .Select(g => new VentasPeriodoDTO { Periodo = $"{g.Key.Year}-{g.Key.Month:D2}", TotalCantidad = g.SelectMany(p => p.detalles_pedido ?? Enumerable.Empty<DetallePedido>()).Sum(d => d.cantidad), TotalMonto = g.Sum(p => p.total) }),
            };

            var result = grouped.OrderBy(r => r.Periodo).ToList();
            return Ok(result);
        }

        // Productos más vendidos (por cantidad o por monto)
        [HttpGet("ProductosMasVendidos")]
        public async Task<IActionResult> ProductosMasVendidos(int top = 10, DateTime? start = null, DateTime? end = null)
        {
            var pedidos = await _pedidoRepository.ObtenerTodosLosPedidos();
            var q = pedidos.AsQueryable();

            if (start.HasValue) q = q.Where(p => p.fecha_pedido >= start.Value);
            if (end.HasValue) q = q.Where(p => p.fecha_pedido <= end.Value);

            q = q.Where(p => p.estado == null || !(p.estado.Equals("Cancelado", StringComparison.OrdinalIgnoreCase) || p.estado.Equals("Devuelto", StringComparison.OrdinalIgnoreCase)));

            var detalles = q.SelectMany(p => p.detalles_pedido ?? Enumerable.Empty<DetallePedido>());

            var grouped = detalles
                .Where(d => d.producto != null)
                .GroupBy(d => new { d.id_producto, d.producto!.nombre, d.producto!.precio_unitario })
                .Select(g => new ProductoVendidoDTO
                {
                    id = g.Key.id_producto,
                    nombre = g.Key.nombre,
                    CantidadVendida = g.Sum(x => x.cantidad),
                    MontoVenta = g.Sum(x => x.subtotal)
                })
                .OrderByDescending(x => x.CantidadVendida)
                .ThenByDescending(x => x.MontoVenta)
                .Take(top)
                .ToList();

            return Ok(grouped);
        }

        // Ventas por cliente
        [HttpGet("PorCliente")]
        public async Task<IActionResult> VentasPorCliente(int top = 10, DateTime? start = null, DateTime? end = null)
        {
            var pedidos = await _pedidoRepository.ObtenerTodosLosPedidos();
            var q = pedidos.AsQueryable();

            if (start.HasValue) q = q.Where(p => p.fecha_pedido >= start.Value);
            if (end.HasValue) q = q.Where(p => p.fecha_pedido <= end.Value);

            q = q.Where(p => p.estado == null || !(p.estado.Equals("Cancelado", StringComparison.OrdinalIgnoreCase) || p.estado.Equals("Devuelto", StringComparison.OrdinalIgnoreCase)));

            var grouped = q
                .Where(p => p.usuario != null)
                .GroupBy(p => new { p.id_usuario, p.usuario!.nombre })
                .Select(g => new ClienteVentasDTO
                {
                    id = g.Key.id_usuario,
                    nombre = g.Key.nombre,
                    TotalCompras = g.Sum(p => p.total),
                    TotalCantidad = g.SelectMany(p => p.detalles_pedido ?? Enumerable.Empty<DetallePedido>()).Sum(d => d.cantidad),
                    PedidosCount = g.Count()
                })
                .OrderByDescending(x => x.TotalCompras)
                .Take(top)
                .ToList();

            return Ok(grouped);
        }

        // Pedidos cancelados o devueltos dentro de rango
        [HttpGet("Cancelados")]
        public async Task<IActionResult> PedidosCancelados(DateTime? start = null, DateTime? end = null)
        {
            var pedidos = await _pedidoRepository.ObtenerTodosLosPedidos();
            var q = pedidos.AsQueryable();

            if (start.HasValue) q = q.Where(p => p.fecha_pedido >= start.Value);
            if (end.HasValue) q = q.Where(p => p.fecha_pedido <= end.Value);

            var cancelados = q
                .Where(p => p.estado != null && (p.estado.Equals("Cancelado", StringComparison.OrdinalIgnoreCase) || p.estado.Equals("Devuelto", StringComparison.OrdinalIgnoreCase)))
                .Select(p => new PedidoCanceladoDTO
                {
                    id = p.id,
                    fecha_pedido = p.fecha_pedido,
                    total = p.total,
                    estado = p.estado,
                })
                .OrderByDescending(x => x.fecha_pedido)
                .ToList();

            return Ok(cancelados);
        }
    }
}