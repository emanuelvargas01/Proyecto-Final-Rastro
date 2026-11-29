
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Entidades;

namespace Datos
{
    public class D_DetalleVenta
    {
        public List<E_DetalleVenta> ListarPorVenta(int idVenta)
        {
            List<E_DetalleVenta> lista = new List<E_DetalleVenta>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                string consulta = @"
                    SELECT
                        dv.id_detalle,
                        dv.id_venta,
                        dv.id_inventario,
                        dv.cantidad,
                        dv.precio_unitario,
                        dv.subtotal_linea,
                        i.nombre AS nombre_producto
                    FROM detalle_ventas dv
                    INNER JOIN inventario i
                        ON dv.id_inventario = i.id_inventario
                    WHERE dv.id_venta = @idVenta
                    ORDER BY dv.id_detalle ASC;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue(
                        "@idVenta", idVenta);

                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            E_DetalleVenta detalle = new E_DetalleVenta();

                            detalle.IdDetalle =
                                Convert.ToInt32(reader["id_detalle"]);

                            detalle.IdVenta =
                                Convert.ToInt32(reader["id_venta"]);

                            detalle.IdInventario =
                                Convert.ToInt32(reader["id_inventario"]);

                            detalle.Cantidad =
                                Convert.ToInt32(reader["cantidad"]);

                            detalle.PrecioUnitario =
                                Convert.ToDecimal(reader["precio_unitario"]);

                            detalle.SubtotalLinea =
                                Convert.ToDecimal(reader["subtotal_linea"]);

                            detalle.NombreProducto =
                                reader["nombre_producto"].ToString();

                            lista.Add(detalle);
                        }
                    }
                }
            }

            return lista;
        }
    }
}
