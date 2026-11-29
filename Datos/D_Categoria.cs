
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Entidades;

namespace Datos
{
    public class D_Categoria
    {
        // 1. REGISTRAR CATEGORÍA
        public bool Registrar(E_Categoria categoria)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
                    INSERT INTO categorias
                    (nombre, descripcion)
                    VALUES
                    (@nombre, @descripcion)";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue(
                        "@nombre", categoria.Nombre);

                    comando.Parameters.AddWithValue(
                        "@descripcion",
                        string.IsNullOrWhiteSpace(categoria.Descripcion)
                        ? (object)DBNull.Value
                        : categoria.Descripcion);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        // 2. LISTAR CATEGORÍAS ACTIVAS
        public List<E_Categoria> Listar()
        {
            List<E_Categoria> lista = new List<E_Categoria>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
                    SELECT id_categoria, nombre, descripcion,
                           estado, fecha_creacion
                    FROM categorias
                    WHERE estado = 1
                    ORDER BY nombre ASC";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            E_Categoria categoria = new E_Categoria();

                            categoria.IdCategoria =
                                Convert.ToInt32(lector["id_categoria"]);

                            categoria.Nombre =
                                lector["nombre"].ToString();

                            categoria.Descripcion =
                                lector["descripcion"] == DBNull.Value
                                ? ""
                                : lector["descripcion"].ToString();

                            categoria.Estado =
                                Convert.ToBoolean(lector["estado"]);

                            categoria.FechaCreacion =
                                Convert.ToDateTime(lector["fecha_creacion"]);

                            lista.Add(categoria);
                        }
                    }
                }
            }

            return lista;
        }

        // 3. ACTUALIZAR CATEGORÍA
        public bool Actualizar(E_Categoria categoria)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
                    UPDATE categorias SET
                        nombre = @nombre,
                        descripcion = @descripcion
                    WHERE id_categoria = @id";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue(
                        "@nombre", categoria.Nombre);

                    comando.Parameters.AddWithValue(
                        "@descripcion",
                        string.IsNullOrWhiteSpace(categoria.Descripcion)
                        ? (object)DBNull.Value
                        : categoria.Descripcion);

                    comando.Parameters.AddWithValue(
                        "@id", categoria.IdCategoria);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        // 4. CAMBIAR ESTADO
        public bool CambiarEstado(int idCategoria, bool estado)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
                    UPDATE categorias
                    SET estado = @estado
                    WHERE id_categoria = @id";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@estado", estado);
                    comando.Parameters.AddWithValue("@id", idCategoria);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        // 5. BUSCAR CATEGORÍAS ACTIVAS
        public List<E_Categoria> Buscar(string filtro)
        {
            List<E_Categoria> lista = new List<E_Categoria>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
                    SELECT id_categoria, nombre, descripcion,
                           estado, fecha_creacion
                    FROM categorias
                    WHERE estado = 1
                    AND nombre LIKE @filtro
                    ORDER BY nombre ASC";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue(
                        "@filtro", "%" + filtro.Trim() + "%");

                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            E_Categoria categoria = new E_Categoria();

                            categoria.IdCategoria =
                                Convert.ToInt32(lector["id_categoria"]);

                            categoria.Nombre =
                                lector["nombre"].ToString();

                            categoria.Descripcion =
                                lector["descripcion"] == DBNull.Value
                                ? ""
                                : lector["descripcion"].ToString();

                            categoria.Estado =
                                Convert.ToBoolean(lector["estado"]);

                            categoria.FechaCreacion =
                                Convert.ToDateTime(lector["fecha_creacion"]);

                            lista.Add(categoria);
                        }
                    }
                }
            }

            return lista;
        }

        // 6. COMPROBAR SI EXISTE EL NOMBRE
        public bool ExisteNombre(string nombre, int idExcluir = 0)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
                    SELECT COUNT(*)
                    FROM categorias
                    WHERE LOWER(TRIM(nombre)) = LOWER(TRIM(@nombre))
                    AND id_categoria <> @id";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", nombre);
                    comando.Parameters.AddWithValue("@id", idExcluir);

                    return Convert.ToInt32(comando.ExecuteScalar()) > 0;
                }
            }
        }

        public List<E_Categoria> ListarPorEstado(bool estado)
        {
            List<E_Categoria> lista = new List<E_Categoria>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
            SELECT id_categoria, nombre, descripcion,
                   estado, fecha_creacion
            FROM categorias
            WHERE estado = @estado
            ORDER BY nombre ASC";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@estado", estado);

                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            E_Categoria categoria = new E_Categoria();

                            categoria.IdCategoria =
                                Convert.ToInt32(lector["id_categoria"]);

                            categoria.Nombre = lector["nombre"].ToString();

                            categoria.Descripcion =
                                lector["descripcion"] == DBNull.Value
                                ? ""
                                : lector["descripcion"].ToString();

                            categoria.Estado =
                                Convert.ToBoolean(lector["estado"]);

                            categoria.FechaCreacion =
                                Convert.ToDateTime(lector["fecha_creacion"]);

                            lista.Add(categoria);
                        }
                    }
                }
            }

            return lista;
        }

    }
}
