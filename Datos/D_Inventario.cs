
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Entidades;

namespace Datos
{
    public class D_Inventario
    {
        // =====================================================
        // REGISTRAR UNA PIEZA
        // Devuelve el ID generado por MySQL.
        // =====================================================
        public int Registrar(E_Inventario inventario)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                string consulta = @"
                    INSERT INTO inventario
                    (
                        nombre,
                        descripcion,
                        id_categoria,
                        marca_vehiculo,
                        modelo_vehiculo,
                        anio_vehiculo,
                        precio,
                        cantidad,
                        usuario_creador,
                        firma_digital
                    )
                    VALUES
                    (
                        @nombre,
                        @descripcion,
                        @id_categoria,
                        @marca,
                        @modelo,
                        @anio,
                        @precio,
                        @cantidad,
                        @usuario_creador,
                        @firma
                    );";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue(
                        "@nombre", inventario.Nombre);

                    comando.Parameters.AddWithValue(
                        "@descripcion",
                        string.IsNullOrWhiteSpace(inventario.Descripcion)
                            ? (object)DBNull.Value
                            : inventario.Descripcion);

                    comando.Parameters.AddWithValue(
                        "@id_categoria", inventario.IdCategoria);

                    comando.Parameters.AddWithValue(
                        "@marca", inventario.MarcaVehiculo);

                    comando.Parameters.AddWithValue(
                        "@modelo", inventario.ModeloVehiculo);

                    comando.Parameters.AddWithValue(
                        "@anio", inventario.AnioVehiculo);

                    comando.Parameters.AddWithValue(
                        "@precio", inventario.Precio);

                    comando.Parameters.AddWithValue(
                        "@cantidad", inventario.Cantidad);

                    comando.Parameters.AddWithValue(
                        "@usuario_creador", inventario.UsuarioCreador);

                    comando.Parameters.AddWithValue(
                        "@firma",
                        string.IsNullOrWhiteSpace(inventario.FirmaDigital)
                            ? (object)DBNull.Value
                            : inventario.FirmaDigital);

                    conexion.Open();

                    comando.ExecuteNonQuery();

                    return Convert.ToInt32(comando.LastInsertedId);
                }
            }
        }

        // =====================================================
        // LISTAR PIEZAS SEGÚN SU ESTADO
        // =====================================================
        public List<E_Inventario> Listar(bool estado)
        {
            List<E_Inventario> lista = new List<E_Inventario>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                string consulta = @"
                    SELECT
                        i.*,
                        c.nombre AS nombre_categoria,
                        uc.nombre_completo AS nombre_usuario_creador,
                        um.nombre_completo AS nombre_usuario_modificador,
                        f.ruta_archivo AS ruta_foto_principal

                    FROM inventario i

                    INNER JOIN categorias c
                        ON i.id_categoria = c.id_categoria

                    INNER JOIN usuarios uc
                        ON i.usuario_creador = uc.id_usuario

                    LEFT JOIN usuarios um
                        ON i.usuario_modificador = um.id_usuario

                    LEFT JOIN inventario_fotos f
                        ON i.id_inventario = f.id_inventario
                        AND f.es_principal = 1

                    WHERE i.estado = @estado

                    ORDER BY i.fecha_creacion DESC;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@estado", estado);

                    conexion.Open();

                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(MapearInventario(reader));
                        }
                    }
                }
            }

            return lista;
        }

        // =====================================================
        // OBTENER UNA PIEZA POR SU ID
        // =====================================================
        public E_Inventario ObtenerPorId(int idInventario)
        {
            E_Inventario inventario = null;

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                string consulta = @"
                    SELECT
                        i.*,
                        c.nombre AS nombre_categoria,
                        uc.nombre_completo AS nombre_usuario_creador,
                        um.nombre_completo AS nombre_usuario_modificador,
                        f.ruta_archivo AS ruta_foto_principal

                    FROM inventario i

                    INNER JOIN categorias c
                        ON i.id_categoria = c.id_categoria

                    INNER JOIN usuarios uc
                        ON i.usuario_creador = uc.id_usuario

                    LEFT JOIN usuarios um
                        ON i.usuario_modificador = um.id_usuario

                    LEFT JOIN inventario_fotos f
                        ON i.id_inventario = f.id_inventario
                        AND f.es_principal = 1

                    WHERE i.id_inventario = @id
                    LIMIT 1;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idInventario);

                    conexion.Open();

                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            inventario = MapearInventario(reader);
                        }
                    }
                }
            }

            return inventario;
        }

        // =====================================================
        // BUSCAR PIEZAS SEGÚN SU ESTADO
        // Busca por nombre, marca, modelo o año.
        // =====================================================
        public List<E_Inventario> Buscar(string filtro, bool estado)
        {
            List<E_Inventario> lista = new List<E_Inventario>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                string consulta = @"
                    SELECT
                        i.*,
                        c.nombre AS nombre_categoria,
                        uc.nombre_completo AS nombre_usuario_creador,
                        um.nombre_completo AS nombre_usuario_modificador,
                        f.ruta_archivo AS ruta_foto_principal

                    FROM inventario i

                    INNER JOIN categorias c
                        ON i.id_categoria = c.id_categoria

                    INNER JOIN usuarios uc
                        ON i.usuario_creador = uc.id_usuario

                    LEFT JOIN usuarios um
                        ON i.usuario_modificador = um.id_usuario

                    LEFT JOIN inventario_fotos f
                        ON i.id_inventario = f.id_inventario
                        AND f.es_principal = 1

                    WHERE i.estado = @estado
                    AND (
                        i.nombre LIKE @filtro
                        OR i.marca_vehiculo LIKE @filtro
                        OR i.modelo_vehiculo LIKE @filtro
                        OR CAST(i.anio_vehiculo AS CHAR) LIKE @filtro
                    )

                    ORDER BY i.fecha_creacion DESC;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@estado", estado);

                    comando.Parameters.AddWithValue(
                        "@filtro", "%" + filtro + "%");

                    conexion.Open();

                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(MapearInventario(reader));
                        }
                    }
                }
            }

            return lista;
        }

        // =====================================================
        // ACTUALIZAR UNA PIEZA
        // =====================================================
        public bool Actualizar(E_Inventario inventario)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                string consulta = @"
                    UPDATE inventario
                    SET
                        nombre = @nombre,
                        descripcion = @descripcion,
                        id_categoria = @id_categoria,
                        marca_vehiculo = @marca,
                        modelo_vehiculo = @modelo,
                        anio_vehiculo = @anio,
                        precio = @precio,
                        cantidad = @cantidad,
                        firma_digital = @firma,
                        usuario_modificador = @usuario_modificador

                    WHERE id_inventario = @id;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue(
                        "@nombre", inventario.Nombre);

                    comando.Parameters.AddWithValue(
                        "@descripcion",
                        string.IsNullOrWhiteSpace(inventario.Descripcion)
                            ? (object)DBNull.Value
                            : inventario.Descripcion);

                    comando.Parameters.AddWithValue(
                        "@id_categoria", inventario.IdCategoria);

                    comando.Parameters.AddWithValue(
                        "@marca", inventario.MarcaVehiculo);

                    comando.Parameters.AddWithValue(
                        "@modelo", inventario.ModeloVehiculo);

                    comando.Parameters.AddWithValue(
                        "@anio", inventario.AnioVehiculo);

                    comando.Parameters.AddWithValue(
                        "@precio", inventario.Precio);

                    comando.Parameters.AddWithValue(
                        "@cantidad", inventario.Cantidad);

                    comando.Parameters.AddWithValue(
                        "@firma",
                        string.IsNullOrWhiteSpace(inventario.FirmaDigital)
                            ? (object)DBNull.Value
                            : inventario.FirmaDigital);

                    comando.Parameters.AddWithValue(
                        "@usuario_modificador",
                        inventario.UsuarioModificador);

                    comando.Parameters.AddWithValue(
                        "@id", inventario.IdInventario);

                    conexion.Open();

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        // =====================================================
        // ACTIVAR O DESACTIVAR UNA PIEZA
        // =====================================================
        public bool CambiarEstado(
            int idInventario,
            bool estado,
            int idUsuario)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                string consulta = @"
                    UPDATE inventario
                    SET
                        estado = @estado,
                        usuario_modificador = @usuario_modificador

                    WHERE id_inventario = @id;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@estado", estado);

                    comando.Parameters.AddWithValue(
                        "@usuario_modificador", idUsuario);

                    comando.Parameters.AddWithValue(
                        "@id", idInventario);

                    conexion.Open();

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        // =====================================================
        // CONVERTIR LOS DATOS DE MYSQL EN UNA ENTIDAD
        // =====================================================
        private E_Inventario MapearInventario(MySqlDataReader reader)
        {
            return new E_Inventario
            {
                IdInventario = Convert.ToInt32(
                    reader["id_inventario"]),

                Nombre = reader["nombre"].ToString(),

                Descripcion = reader["descripcion"] == DBNull.Value
                    ? ""
                    : reader["descripcion"].ToString(),

                IdCategoria = Convert.ToInt32(
                    reader["id_categoria"]),

                MarcaVehiculo = reader["marca_vehiculo"].ToString(),

                ModeloVehiculo = reader["modelo_vehiculo"].ToString(),

                AnioVehiculo = Convert.ToInt32(
                    reader["anio_vehiculo"]),

                Precio = Convert.ToDecimal(reader["precio"]),

                Cantidad = Convert.ToInt32(reader["cantidad"]),

                Estado = Convert.ToBoolean(reader["estado"]),

                UsuarioCreador = Convert.ToInt32(
                    reader["usuario_creador"]),

                UsuarioModificador =
                    reader["usuario_modificador"] == DBNull.Value
                        ? (int?)null
                        : Convert.ToInt32(reader["usuario_modificador"]),

                FechaCreacion = Convert.ToDateTime(
                    reader["fecha_creacion"]),

                FechaModificacion =
                    reader["fecha_modificacion"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(reader["fecha_modificacion"]),

                FirmaDigital =
                    reader["firma_digital"] == DBNull.Value
                        ? null
                        : reader["firma_digital"].ToString(),

                NombreCategoria =
                    reader["nombre_categoria"].ToString(),

                NombreUsuarioCreador =
                    reader["nombre_usuario_creador"].ToString(),

                NombreUsuarioModificador =
                    reader["nombre_usuario_modificador"] == DBNull.Value
                        ? ""
                        : reader["nombre_usuario_modificador"].ToString(),

                RutaFotoPrincipal =
                    reader["ruta_foto_principal"] == DBNull.Value
                        ? ""
                        : reader["ruta_foto_principal"].ToString()
            };
        }

        // =====================================================
        // LISTAR TODO EL INVENTARIO PARA REPORTES
        // Incluye piezas activas e inactivas.
        // =====================================================
        public List<E_Inventario> ListarTodoParaReporte()
        {
            List<E_Inventario> lista = new List<E_Inventario>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                string consulta = @"
                    SELECT
                        i.*,
                        c.nombre AS nombre_categoria,
                        uc.nombre_completo AS nombre_usuario_creador,
                        um.nombre_completo AS nombre_usuario_modificador,
                        f.ruta_archivo AS ruta_foto_principal

                    FROM inventario i

                    INNER JOIN categorias c
                        ON i.id_categoria = c.id_categoria

                    INNER JOIN usuarios uc
                        ON i.usuario_creador = uc.id_usuario

                    LEFT JOIN usuarios um
                        ON i.usuario_modificador = um.id_usuario

                    LEFT JOIN inventario_fotos f
                        ON i.id_inventario = f.id_inventario
                        AND f.es_principal = 1

                    ORDER BY i.nombre ASC;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    conexion.Open();

                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(MapearInventario(reader));
                        }
                    }
                }
            }

            return lista;
        }

        // =====================================================
        // GUARDAR FIRMA DIGITAL DE UNA PIEZA
        // =====================================================
        public bool GuardarFirma(int idInventario, string firmaDigital)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                string consulta = @"
                    UPDATE inventario
                    SET firma_digital = @firma
                    WHERE id_inventario = @id
                    AND firma_digital IS NULL;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue(
                        "@firma", firmaDigital);

                    comando.Parameters.AddWithValue(
                        "@id", idInventario);

                    conexion.Open();

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

    }
}
