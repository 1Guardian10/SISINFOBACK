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
    public class ActualizarUsuario
    {
        private IUsuario _usuarioRepository;
        public ActualizarUsuario(IUsuario usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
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
        public async Task ejecutarAsync(Usuario usuario, Guid id)
        {
            ValidarUsuario(usuario);
            var existente = await _usuarioRepository.ObtenerUsuarioPorId(id);
            if (existente == null) throw new ArgumentException("Usuario no existe.");

            existente.nombre = usuario.nombre ?? existente.nombre;
            existente.apellido_paterno = usuario.apellido_paterno ?? existente.apellido_paterno;
            existente.apellido_materno = usuario.apellido_materno ?? existente.apellido_materno;

            // solo asignar fecha_registro si viene
            if (usuario.fecha_registro.HasValue)
                existente.fecha_registro = usuario.fecha_registro;

            existente.correo = usuario.correo ?? existente.correo;
            existente.password = usuario.password ?? existente.password;
            if (usuario.telefono.HasValue)
                existente.telefono = usuario.telefono;

            // si quieres permitir cambiar rol/estado validar y asignar
            if (usuario.id_rol.HasValue && usuario.id_rol != Guid.Empty)
                existente.id_rol = usuario.id_rol;

            if (!string.IsNullOrWhiteSpace(usuario.estado))
                existente.estado = usuario.estado;

            await _usuarioRepository.ActualizarUsuario(existente);
        }
    }
}
