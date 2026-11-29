using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Entidades;
namespace Datos
{
    public class D_Usuario
    {
        public bool RegistrarUsuario(E_Usuario usuario)
        {
            string consulta = @"INSERT INTO usuarios (nombre_usuario,passhash,nombre_completo,rol)
            VALUES (@nombre_usuario,@passhash,@nombre_completo,@rol)";
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();
                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))

                {
                    cmd.Parameters.Add("@nombre_usuario", MySqlDbType.VarChar, 50).Value = usuario.NombreUsuario;
                    cmd.Parameters.Add("@passhash", MySqlDbType.VarChar, 255).Value = usuario.passhash;
                    cmd.Parameters.Add("@nombre_completo", MySqlDbType.VarChar, 100).Value = usuario.NombreCompleto;
                    cmd.Parameters.Add("@rol", MySqlDbType.VarChar, 30).Value = usuario.Rol;
                    int filasafectas = cmd.ExecuteNonQuery();
                    return filasafectas > 0;

                }
            }
        }

        public E_Usuario ObtenerPorNombreUsuario(string nombreUsuario)
        {
            string cosulta = @"SELECT id_usuario,nombre_usuario,passhash,nombre_completo,rol,estado FROM usuarios WHERE nombre_usuario = @nombre_usuario LIMIT 1";
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();
                using (MySqlCommand cmd = new MySqlCommand(cosulta, conexion))
                {
                    cmd.Parameters.Add("@nombre_usuario", MySqlDbType.VarChar, 50).Value = nombreUsuario;
                    using (MySqlDataReader lector = cmd.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            E_Usuario usuario = new E_Usuario();
                            usuario.IdUsuario = Convert.ToInt32(lector["id_usuario"]);
                            usuario.NombreUsuario = lector["nombre_usuario"].ToString();
                            usuario.passhash = lector["passhash"].ToString();
                            usuario.NombreCompleto = lector["nombre_completo"].ToString();
                            usuario.Rol = lector["rol"].ToString();
                            usuario.Estado = Convert.ToBoolean(lector["estado"]);
                            return usuario;
                        }
                    }
                }
            }
            return null;
        }
        public List<E_Usuario> ListarUsuarios()
        {
            List<E_Usuario> lista = new List<E_Usuario>();

            string consulta = @"
        SELECT id_usuario, nombre_usuario,
               nombre_completo, rol, estado
        FROM usuarios
        ORDER BY id_usuario";

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                using (MySqlDataReader lector = cmd.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        E_Usuario usuario = new E_Usuario();

                        usuario.IdUsuario = Convert.ToInt32(lector["id_usuario"]);
                        usuario.NombreUsuario = lector["nombre_usuario"].ToString();
                        usuario.NombreCompleto = lector["nombre_completo"].ToString();
                        usuario.Rol = lector["rol"].ToString();
                        usuario.Estado = Convert.ToBoolean(lector["estado"]);

                        lista.Add(usuario);
                    }
                }
            }

            return lista;
        }
        public bool ActualizarUsuario(E_Usuario usuario)
        {
            string consulta = @"
        UPDATE usuarios
        SET nombre_usuario = @nombre_usuario,
            nombre_completo = @nombre_completo,
            rol = @rol
        WHERE id_usuario = @id_usuario";

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    cmd.Parameters.Add("@nombre_usuario", MySqlDbType.VarChar, 50)
                        .Value = usuario.NombreUsuario;

                    cmd.Parameters.Add("@nombre_completo", MySqlDbType.VarChar, 100)
                        .Value = usuario.NombreCompleto;

                    cmd.Parameters.Add("@rol", MySqlDbType.VarChar, 30)
                        .Value = usuario.Rol;

                    cmd.Parameters.Add("@id_usuario", MySqlDbType.Int32)
                        .Value = usuario.IdUsuario;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool ActualizarPassword(int idUsuario, string passhash)
        {
            string consulta = @"
        UPDATE usuarios
        SET passhash = @passhash
        WHERE id_usuario = @id_usuario";

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    cmd.Parameters.Add("@passhash", MySqlDbType.VarChar, 255)
                        .Value = passhash;

                    cmd.Parameters.Add("@id_usuario", MySqlDbType.Int32)
                        .Value = idUsuario;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool CambiarEstado(int idUsuario, bool estado)
        {
            string consulta = @"
        UPDATE usuarios
        SET estado = @estado
        WHERE id_usuario = @id_usuario";

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    cmd.Parameters.Add("@estado", MySqlDbType.Byte)
                        .Value = estado ? 1 : 0;

                    cmd.Parameters.Add("@id_usuario", MySqlDbType.Int32)
                        .Value = idUsuario;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public int ContarAdministradoresActivos()
        {
            string consulta = @"
        SELECT COUNT(*)
        FROM usuarios
        WHERE rol = 'Administrador'
          AND estado = 1";

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
        public List<E_Usuario> BuscarUsuarios(string filtro)
        {
            List<E_Usuario> lista = new List<E_Usuario>();

            string consulta = @"
        SELECT id_usuario, nombre_usuario,
               nombre_completo, rol, estado
        FROM usuarios
        WHERE nombre_usuario LIKE @filtro
           OR nombre_completo LIKE @filtro
        ORDER BY id_usuario";

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    cmd.Parameters.Add("@filtro", MySqlDbType.VarChar, 150)
                        .Value = "%" + filtro + "%";

                    using (MySqlDataReader lector = cmd.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            E_Usuario usuario = new E_Usuario();

                            usuario.IdUsuario = Convert.ToInt32(lector["id_usuario"]);
                            usuario.NombreUsuario = lector["nombre_usuario"].ToString();
                            usuario.NombreCompleto = lector["nombre_completo"].ToString();
                            usuario.Rol = lector["rol"].ToString();
                            usuario.Estado = Convert.ToBoolean(lector["estado"]);

                            lista.Add(usuario);
                        }
                    }
                }
            }

            return lista;
        }
    }
}