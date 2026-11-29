
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Entidades;

namespace Datos
{
    public class D_Venta
    {
        // =========================================
        // REGISTRAR VENTA Y DESCONTAR INVENTARIO
        // =========================================
        public int Registrar(
            E_Venta venta,
            List<E_DetalleVenta> detalles)
        {
            if (venta == null)
                throw new ArgumentException("La venta no puede estar vacía.");

            if (detalles == null || detalles.Count == 0)
                throw new ArgumentException(
                    "La venta debe contener al menos un producto.");

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                using (MySqlTransaction transaccion =
                    conexion.BeginTransaction())
                {
                    try
                    {
                        // 1. Registrar encabezado de la venta
                        string consultaVenta = @"
                            INSERT INTO ventas
                            (
                                id_cliente,
                                id_usuario,
                                subtotal,
                                porcentaje_itbms,
                                itbms,
                                total
                            )
                            VALUES
                            (
                                @idCliente,
                                @idUsuario,
                                @subtotal,
                                @porcentajeItbms,
                                @itbms,
                                @total
                            );";

                        int idVenta;

                        using (MySqlCommand comando =
                            new MySqlCommand(
                                consultaVenta,
                                conexion,
                                transaccion))
                        {
                            comando.Parameters.AddWithValue(
                                "@idCliente", venta.IdCliente);

                            comando.Parameters.AddWithValue(
                                "@idUsuario", venta.IdUsuario);

                            comando.Parameters.AddWithValue(
                                "@subtotal", venta.Subtotal);

                            comando.Parameters.AddWithValue(
                                "@porcentajeItbms", venta.PorcentajeItbms);

                            comando.Parameters.AddWithValue(
                                "@itbms", venta.Itbms);

                            comando.Parameters.AddWithValue(
                                "@total", venta.Total);

                            comando.ExecuteNonQuery();

                            idVenta = Convert.ToInt32(
                                comando.LastInsertedId);
                        }

                        // 2. Registrar los productos de la venta
                        foreach (E_DetalleVenta detalle in detalles)
                        {
                            if (detalle.IdInventario <= 0 ||
                                detalle.Cantidad <= 0 ||
                                detalle.PrecioUnitario < 0 ||
                                detalle.SubtotalLinea < 0)
                            {
                                throw new InvalidOperationException(
                                    "Uno de los productos tiene datos inválidos.");
                            }

                            // Descontar existencias solamente si hay
                            // suficiente stock y el producto está activo.
                            string consultaInventario = @"
                                UPDATE inventario
                                SET
                                    cantidad = cantidad - @cantidad,
                                    usuario_modificador = @idUsuario,
                                    fecha_modificacion = CURRENT_TIMESTAMP
                                WHERE
                                    id_inventario = @idInventario
                                    AND estado = 1
                                    AND cantidad >= @cantidad;";

                            using (MySqlCommand comando =
                                new MySqlCommand(
                                    consultaInventario,
                                    conexion,
                                    transaccion))
                            {
                                comando.Parameters.AddWithValue(
                                    "@cantidad", detalle.Cantidad);

                                comando.Parameters.AddWithValue(
                                    "@idUsuario", venta.IdUsuario);

                                comando.Parameters.AddWithValue(
                                    "@idInventario", detalle.IdInventario);

                                int filasAfectadas =
                                    comando.ExecuteNonQuery();

                                if (filasAfectadas != 1)
                                {
                                    throw new InvalidOperationException(
                                        "No hay suficiente existencia o el producto no está disponible. ID de inventario: "
                                        + detalle.IdInventario);
                                }
                            }

                            // Registrar el detalle de la venta
                            string consultaDetalle = @"
                                INSERT INTO detalle_ventas
                                (
                                    id_venta,
                                    id_inventario,
                                    cantidad,
                                    precio_unitario,
                                    subtotal_linea
                                )
                                VALUES
                                (
                                    @idVenta,
                                    @idInventario,
                                    @cantidad,
                                    @precioUnitario,
                                    @subtotalLinea
                                );";

                            using (MySqlCommand comando =
                                new MySqlCommand(
                                    consultaDetalle,
                                    conexion,
                                    transaccion))
                            {
                                comando.Parameters.AddWithValue(
                                    "@idVenta", idVenta);

                                comando.Parameters.AddWithValue(
                                    "@idInventario", detalle.IdInventario);

                                comando.Parameters.AddWithValue(
                                    "@cantidad", detalle.Cantidad);

                                comando.Parameters.AddWithValue(
                                    "@precioUnitario", detalle.PrecioUnitario);

                                comando.Parameters.AddWithValue(
                                    "@subtotalLinea", detalle.SubtotalLinea);

                                comando.ExecuteNonQuery();
                            }
                        }

                        // 3. Confirmar todas las operaciones
                        transaccion.Commit();

                        return idVenta;
                    }
                    catch
                    {
                        // Si ocurre un error, deshacer todo.
                        transaccion.Rollback();

                        throw;
                    }
                }
            }
        }

        // =========================================
        // LISTAR VENTAS
        // =========================================
        public List<E_Venta> Listar()
        {
            List<E_Venta> lista = new List<E_Venta>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
                    SELECT
                        v.id_venta,
                        v.id_cliente,
                        v.id_usuario,
                        v.fecha_venta,
                        v.subtotal,
                        v.porcentaje_itbms,
                        v.itbms,
                        v.total,
                        v.estado,
                        c.nombre_completo AS nombre_cliente,
                        u.nombre_completo AS nombre_usuario
                    FROM ventas v
                    INNER JOIN clientes c
                        ON v.id_cliente = c.id_cliente
                    INNER JOIN usuarios u
                        ON v.id_usuario = u.id_usuario
                    ORDER BY v.fecha_venta DESC;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            E_Venta venta = new E_Venta();

                            venta.IdVenta =
                                Convert.ToInt32(reader["id_venta"]);

                            venta.IdCliente =
                                Convert.ToInt32(reader["id_cliente"]);

                            venta.IdUsuario =
                                Convert.ToInt32(reader["id_usuario"]);

                            venta.FechaVenta =
                                Convert.ToDateTime(reader["fecha_venta"]);

                            venta.Subtotal =
                                Convert.ToDecimal(reader["subtotal"]);

                            venta.PorcentajeItbms =
                                Convert.ToDecimal(reader["porcentaje_itbms"]);

                            venta.Itbms =
                                Convert.ToDecimal(reader["itbms"]);

                            venta.Total =
                                Convert.ToDecimal(reader["total"]);

                            venta.Estado =
                                reader["estado"].ToString();

                            venta.NombreCliente =
                                reader["nombre_cliente"].ToString();

                            venta.NombreUsuario =
                                reader["nombre_usuario"].ToString();

                            lista.Add(venta);
                        }
                    }
                }
            }

            return lista;
        }

        // =========================================
        // REPORTE DE VENTAS POR MES
        // =========================================
        public List<E_ReporteVentaMensual> ReportarVentasMensuales()
        {
            List<E_ReporteVentaMensual> lista =
                new List<E_ReporteVentaMensual>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
                    SELECT
                        YEAR(fecha_venta) AS anio,
                        MONTH(fecha_venta) AS mes,
                        COUNT(*) AS cantidad_ventas,
                        SUM(subtotal) AS subtotal,
                        SUM(itbms) AS itbms,
                        SUM(total) AS total
                    FROM ventas
                    WHERE estado = 'Completada'
                    GROUP BY YEAR(fecha_venta), MONTH(fecha_venta)
                    ORDER BY anio DESC, mes DESC;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new E_ReporteVentaMensual
                            {
                                Anio = Convert.ToInt32(reader["anio"]),
                                Mes = Convert.ToInt32(reader["mes"]),
                                CantidadVentas = Convert.ToInt32(reader["cantidad_ventas"]),
                                Subtotal = Convert.ToDecimal(reader["subtotal"]),
                                Itbms = Convert.ToDecimal(reader["itbms"]),
                                Total = Convert.ToDecimal(reader["total"])
                            });
                        }
                    }
                }
            }

            return lista;
        }

        // =========================================
        // REPORTE DE VENTAS POR CATEGORÍA
        // =========================================
        public List<E_ReporteVentaCategoria> ReportarVentasPorCategoria()
        {
            List<E_ReporteVentaCategoria> lista =
                new List<E_ReporteVentaCategoria>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
                    SELECT
                        c.nombre AS categoria,
                        SUM(d.cantidad) AS unidades_vendidas,
                        SUM(d.subtotal_linea) AS total_vendido
                    FROM detalle_ventas d
                    INNER JOIN ventas v
                        ON d.id_venta = v.id_venta
                    INNER JOIN inventario i
                        ON d.id_inventario = i.id_inventario
                    INNER JOIN categorias c
                        ON i.id_categoria = c.id_categoria
                    WHERE v.estado = 'Completada'
                    GROUP BY c.id_categoria, c.nombre
                    ORDER BY total_vendido DESC;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new E_ReporteVentaCategoria
                            {
                                Categoria = reader["categoria"].ToString(),
                                UnidadesVendidas = Convert.ToInt32(reader["unidades_vendidas"]),
                                TotalVendido = Convert.ToDecimal(reader["total_vendido"])
                            });
                        }
                    }
                }
            }

            return lista;
        }

        // =========================================
        // REPORTE DE PIEZAS MÁS VENDIDAS
        // =========================================
        public List<E_ReportePiezaVendida> ReportarPiezasMasVendidas()
        {
            List<E_ReportePiezaVendida> lista =
                new List<E_ReportePiezaVendida>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
                    SELECT
                        i.id_inventario,
                        i.nombre AS nombre_pieza,
                        c.nombre AS categoria,
                        SUM(d.cantidad) AS unidades_vendidas,
                        SUM(d.subtotal_linea) AS total_vendido
                    FROM detalle_ventas d
                    INNER JOIN ventas v
                        ON d.id_venta = v.id_venta
                    INNER JOIN inventario i
                        ON d.id_inventario = i.id_inventario
                    INNER JOIN categorias c
                        ON i.id_categoria = c.id_categoria
                    WHERE v.estado = 'Completada'
                    GROUP BY
                        i.id_inventario,
                        i.nombre,
                        c.nombre
                    ORDER BY unidades_vendidas DESC, total_vendido DESC;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new E_ReportePiezaVendida
                            {
                                IdInventario = Convert.ToInt32(reader["id_inventario"]),
                                NombrePieza = reader["nombre_pieza"].ToString(),
                                Categoria = reader["categoria"].ToString(),
                                UnidadesVendidas = Convert.ToInt32(reader["unidades_vendidas"]),
                                TotalVendido = Convert.ToDecimal(reader["total_vendido"])
                            });
                        }
                    }
                }
            }

            return lista;
        }

    }
}
