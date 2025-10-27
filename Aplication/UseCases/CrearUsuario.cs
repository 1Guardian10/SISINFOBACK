using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class CrearUsuario
    {
        private readonly IUsuario _usuarioRepositorio;

        public CrearUsuario(IUsuario usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }
        private bool EsValidoEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var mailAddress = new MailAddress(email);
                return mailAddress.Address.Equals(email, StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                return false;
            }
        }
        private void ValidarUsuario(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario), "El usuario no puede ser nulo.");
            }

            if (string.IsNullOrWhiteSpace(usuario.nombre) || usuario.nombre.Length < 2)
            {
                throw new ArgumentException("El nombre del usuario es obligatorio y debe tener al menos 2 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(usuario.apellido_paterno) || usuario.apellido_paterno.Length < 2)
            {
                throw new ArgumentException("El apellido paterno es obligatorio y debe tener al menos 2 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(usuario.apellido_materno) || usuario.apellido_materno.Length < 2)
            {
                throw new ArgumentException("El apellido materno es obligatorio y debe tener al menos 2 caracteres.");
            }

            if (!EsValidoEmail(usuario.correo))
            {
                throw new ArgumentException("El correo electrónico no es válido o está vacío.");
            }

            if (string.IsNullOrWhiteSpace(usuario.password) || usuario.password.Length < 8)
            {
                throw new ArgumentException("La contraseña es obligatoria y debe tener al menos 8 caracteres.");
            }

            if (usuario.telefono <= 10000000 || usuario.telefono.ToString().Length < 7)
            {
                throw new ArgumentException("El número de teléfono no es válido.");
            }

            if (usuario.id_rol == Guid.Empty)
            {
                throw new ArgumentException("El ID de rol es obligatorio.");
            }
        }
        public async Task ejecutarAsync(Usuario usuario)
        {
            ValidarUsuario(usuario);
            await _usuarioRepositorio.CrearUsuario(usuario);
        }
    }
}
