using System;
using System.Collections.Generic;

namespace Aplication.DTOs
{
    public class VentasPeriodoDTO
    {
        public string? Periodo { get; set; }
        public int TotalCantidad { get; set; }
        public decimal TotalMonto { get; set; }
    }

    public class ProductoVendidoDTO
    {
        public Guid id { get; set; }
        public string? nombre { get; set; }
        public int CantidadVendida { get; set; }
        public decimal MontoVenta { get; set; }
    }

    public class ClienteVentasDTO
    {
        public Guid id { get; set; }
        public string? nombre { get; set; }
        public decimal TotalCompras { get; set; }
        public int TotalCantidad { get; set; }
        public int PedidosCount { get; set; }
    }

    public class PedidoCanceladoDTO
    {
        public Guid id { get; set; }
        public DateTime fecha_pedido { get; set; }
        public decimal total { get; set; }
        public string? estado { get; set; }
    }
}