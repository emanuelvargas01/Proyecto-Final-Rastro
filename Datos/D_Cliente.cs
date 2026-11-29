using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Entidades;

namespace Datos
{
    public class D_Cliente
    {
        // 1. REGISTRAR CLIENTE
        public bool Registrar(E_Cliente cliente)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"INSERT INTO clientes
                    (nombre_completo, cedula, telefono, correo, direccion)
                    VALUES
                    (@nombre, @cedula, @telefono, @correo, @direccion)";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", cliente.NombreCompleto);
                    comando.Parameters.AddWithValue("@cedula", cliente.Cedula);
                    comando.Parameters.AddWithValue("@telefono", cliente.Telefono);
                    comando.Parameters.AddWithValue("@correo",
                        string.IsNullOrWhiteSpace(cliente.Correo)
                        ? (object)DBNull.Value : cliente.Correo);
                    comando.Parameters.AddWithValue("@direccion",
                        string.IsNullOrWhiteSpace(cliente.Direccion)
                        ? (object)DBNull.Value : cliente.Direccion);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        // 2. LISTAR CLIENTES ACTIVOS
        public List<E_Cliente> Listar()
        {
            List<E_Cliente> lista = new List<E_Cliente>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"SELECT id_cliente, nombre_completo,
                    cedula, telefono, correo, direccion, estado
                    FROM clientes
                    WHERE estado = 1";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            E_Cliente cliente = new E_Cliente();

                            cliente.IdCliente = Convert.ToInt32(lector["id_cliente"]);
                            cliente.NombreCompleto = lector["nombre_completo"].ToString();
                            cliente.Cedula = lector["cedula"].ToString();
                            cliente.Telefono = lector["telefono"].ToString();

                            cliente.Correo = lector["correo"] == DBNull.Value
                                ? "" : lector["correo"].ToString();

                            cliente.Direccion = lector["direccion"] == DBNull.Value
                                ? "" : lector["direccion"].ToString();

                            cliente.Estado = Convert.ToBoolean(lector["estado"]);

                            lista.Add(cliente);
                        }
                    }
                }
            }

            return lista;
        }

        // 3. ACTUALIZAR CLIENTE
        public bool Actualizar(E_Cliente cliente)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"UPDATE clientes SET
                    nombre_completo = @nombre,
                    cedula = @cedula,
                    telefono = @telefono,
                    correo = @correo,
                    direccion = @direccion
                    WHERE id_cliente = @id";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", cliente.NombreCompleto);
                    comando.Parameters.AddWithValue("@cedula", cliente.Cedula);
                    comando.Parameters.AddWithValue("@telefono", cliente.Telefono);
                    comando.Parameters.AddWithValue("@correo",
                        string.IsNullOrWhiteSpace(cliente.Correo)
                        ? (object)DBNull.Value : cliente.Correo);
                    comando.Parameters.AddWithValue("@direccion",
                        string.IsNullOrWhiteSpace(cliente.Direccion)
                        ? (object)DBNull.Value : cliente.Direccion);
                    comando.Parameters.AddWithValue("@id", cliente.IdCliente);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        // 4. DESACTIVAR CLIENTE
        public bool Desactivar(int idCliente)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta =
                    "UPDATE clientes SET estado = 0 WHERE id_cliente = @id";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idCliente);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }
        // 5. BUSCAR CLIENTES
        public List<E_Cliente> Buscar(string filtro)
        {
            if (string.IsNullOrWhiteSpace(filtro))
                return Listar();

            List<E_Cliente> lista = new List<E_Cliente>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
            SELECT id_cliente, nombre_completo, cedula,
                   telefono, correo, direccion, estado
            FROM clientes
            WHERE estado = 1
            AND (
                nombre_completo LIKE @filtro
                OR cedula LIKE @filtro
                OR telefono LIKE @filtro
            )";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@filtro", "%" + filtro.Trim() + "%");

                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            E_Cliente cliente = new E_Cliente();

                            cliente.IdCliente = Convert.ToInt32(lector["id_cliente"]);
                            cliente.NombreCompleto = lector["nombre_completo"].ToString();
                            cliente.Cedula = lector["cedula"].ToString();
                            cliente.Telefono = lector["telefono"].ToString();

                            cliente.Correo = lector["correo"] == DBNull.Value
                                ? "" : lector["correo"].ToString();

                            cliente.Direccion = lector["direccion"] == DBNull.Value
                                ? "" : lector["direccion"].ToString();

                            cliente.Estado = Convert.ToBoolean(lector["estado"]);

                            lista.Add(cliente);
                        }
                    }
                }
            }

            return lista;
        }
    }
}