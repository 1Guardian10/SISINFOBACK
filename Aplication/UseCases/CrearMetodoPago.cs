using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class CrearMetodoPago
    {
        private readonly IMetodoPago _metodoPagoRepositorio;

        public CrearMetodoPago(IMetodoPago metodoPagoRepositorio)
        {
            _metodoPagoRepositorio = metodoPagoRepositorio;
        }
        public async Task ejecutarAsync(MetodoPago metodoPago)
        {
            validarMetodo(metodoPago);
            await _metodoPagoRepositorio.CrearMetodoPago(metodoPago);
        }
        public void validarMetodo(MetodoPago metodoPago)
        {
            if (metodoPago == null)
            {
                throw new ArgumentNullException(nameof(metodoPago), "El metodo de pago no puede ser nulo.");
            }
            if (string.IsNullOrWhiteSpace(metodoPago.nombre) || metodoPago.nombre.Length < 2)
            {
                throw new ArgumentException("El nombre del metodo de pago es obligatorio y debe tener al menos 2 caracteres.");
            }
            if (metodoPago.nombre.Length > 100)
            {
                throw new ArgumentException("El nombre del metodo de pago no puede exceder los 100 caracteres.");
            }
        }
    }
}
