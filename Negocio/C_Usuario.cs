
using Datos;
using Entidades;
using System;
using System.Collections.Generic;

namespace Negocio
{
    public class C_Usuario
    {
        private D_Usuario datosUsuario = new D_Usuario();

        // Interfaz para las operaciones criptográficas
        private readonly I_Criptografia criptografia = new C_Criptografia();

        // Validar que el rol sea uno de los permitidos

        private string ValidarRol(string rol)
        {
            if (string.IsNullOrWhiteSpace(rol))
                throw new Exception("Debe seleccionar un rol.");

            rol = rol.Trim();

            if (rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
                return "Administrador";

            if (rol.Equals("Operador", StringComparison.OrdinalIgnoreCase))
                return "Operador";

            if (rol.Equals("Vendedor", StringComparison.OrdinalIgnoreCase))
                return "Vendedor";

            throw new Exception("El rol seleccionado no es válido.");
        }


        // Registrar un usuario
        public bool RegistrarUsuario(E_Usuario usuario, string password)
        {
            if (usuario == null)
                throw new ArgumentNullException("usuario");

            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                throw new Exception("El nombre de usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("La contraseña es obligatoria.");

            if (string.IsNullOrWhiteSpace(usuario.NombreCompleto))
                throw new Exception("El nombre completo es obligatorio.");

            usuario.NombreUsuario = usuario.NombreUsuario.Trim();
            usuario.NombreCompleto = usuario.NombreCompleto.Trim();
            usuario.Rol = ValidarRol(usuario.Rol);

            if (ExisteUsuario(usuario.NombreUsuario))
                throw new Exception("Ya existe un usuario con ese nombre.");

            usuario.passhash = criptografia.GenerarHash(password);

            return datosUsuario.RegistrarUsuario(usuario);
        }

        // Listar todos los usuarios
        public List<E_Usuario> ListarUsuarios()
        {
            return datosUsuario.ListarUsuarios();
        }

        // Buscar usuarios
        public List<E_Usuario> BuscarUsuarios(string filtro)
        {
            if (string.IsNullOrWhiteSpace(filtro))
                return ListarUsuarios();

            return datosUsuario.BuscarUsuarios(filtro.Trim());
        }

        // Actualizar los datos de un usuario
        public bool ActualizarUsuario(E_Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException("usuario");

            if (usuario.IdUsuario <= 0)
                throw new Exception("El usuario seleccionado no es válido.");

            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                throw new Exception("El nombre de usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.NombreCompleto))
                throw new Exception("El nombre completo es obligatorio.");

            usuario.NombreUsuario = usuario.NombreUsuario.Trim();
            usuario.NombreCompleto = usuario.NombreCompleto.Trim();
            usuario.Rol = ValidarRol(usuario.Rol);

            E_Usuario existente =
                datosUsuario.ObtenerPorNombreUsuario(usuario.NombreUsuario);

            if (existente != null &&
                existente.IdUsuario != usuario.IdUsuario)
            {
                throw new Exception("Ese nombre de usuario ya está registrado.");
            }

            E_Usuario usuarioActual = datosUsuario.ListarUsuarios()
                .Find(u => u.IdUsuario == usuario.IdUsuario);

            if (usuarioActual == null)
                throw new Exception("El usuario que intenta editar no existe.");

            // Evitar dejar el sistema sin administradores activos
            if (usuarioActual.Estado &&
                usuarioActual.Rol.Equals(
                    "Administrador",
                    StringComparison.OrdinalIgnoreCase) &&
                !usuario.Rol.Equals(
                    "Administrador",
                    StringComparison.OrdinalIgnoreCase))
            {
                if (datosUsuario.ContarAdministradoresActivos() <= 1)
                    throw new Exception(
                        "No puede cambiar el rol del último administrador activo.");
            }

            return datosUsuario.ActualizarUsuario(usuario);
        }

        // Cambiar contraseña
        public bool ActualizarPassword(int idUsuario, string password)
        {
            if (idUsuario <= 0)
                throw new Exception("El usuario seleccionado no es válido.");

            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("La nueva contraseña es obligatoria.");

            string hash = criptografia.GenerarHash(password);

            return datosUsuario.ActualizarPassword(idUsuario, hash);
        }

        // Activar o desactivar un usuario
        public bool CambiarEstado(
            int idUsuario,
            bool estado,
            int idUsuarioSesion)
        {
            if (idUsuario <= 0)
                throw new Exception("El usuario seleccionado no es válido.");

            if (!estado && idUsuario == idUsuarioSesion)
                throw new Exception("No puede desactivar su propia cuenta.");

            E_Usuario usuario = datosUsuario.ListarUsuarios()
                .Find(u => u.IdUsuario == idUsuario);

            if (usuario == null)
                throw new Exception("El usuario seleccionado no existe.");

            // Proteger al último administrador activo
            if (!estado &&
                usuario.Estado &&
                usuario.Rol.Equals(
                    "Administrador",
                    StringComparison.OrdinalIgnoreCase))
            {
                if (datosUsuario.ContarAdministradoresActivos() <= 1)
                    throw new Exception(
                        "No puede desactivar al último administrador activo.");
            }

            return datosUsuario.CambiarEstado(idUsuario, estado);
        }

        // Comprobar si existe un nombre de usuario
        public bool ExisteUsuario(string nombreUsuario)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new Exception("Debe proporcionar un nombre de usuario.");

            E_Usuario usuario =
                datosUsuario.ObtenerPorNombreUsuario(nombreUsuario.Trim());

            return usuario != null;
        }

        // Iniciar sesión
        public E_Usuario Login(string nombreUsuario, string password)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new Exception("Debe ingresar usuario y contraseña.");
            }

            E_Usuario usuario =
                datosUsuario.ObtenerPorNombreUsuario(nombreUsuario.Trim());

            if (usuario == null)
                return null;

            if (!usuario.Estado)
                return null;

            bool passCorrect =
                criptografia.VerificarHash(password, usuario.passhash);

            if (!passCorrect)
                return null;

            usuario.passhash = null;

            return usuario;
        }
    }
}
