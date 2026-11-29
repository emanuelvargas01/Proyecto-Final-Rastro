
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Entidades;

namespace Datos
{
    public class D_InventarioFoto
    {
        // =====================================================
        // REGISTRAR FOTOGRAFÍA
        // =====================================================
        public int Registrar(E_InventarioFoto foto)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                using (MySqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        if (foto.EsPrincipal)
                        {
                            string actualizar = @"
                                UPDATE inventario_fotos
                                SET es_principal = 0
                                WHERE id_inventario = @id_inventario;";

                            using (MySqlCommand comando =
                                new MySqlCommand(actualizar, conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue(
                                    "@id_inventario", foto.IdInventario);

                                comando.ExecuteNonQuery();
                            }
                        }

                        string consulta = @"
                            INSERT INTO inventario_fotos
                            (
                                id_inventario,
                                ruta_archivo,
                                nombre_archivo,
                                es_principal
                            )
                            VALUES
                            (
                                @id_inventario,
                                @ruta,
                                @nombre,
                                @principal
                            );";

                        int idGenerado;

                        using (MySqlCommand comando =
                            new MySqlCommand(consulta, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue(
                                "@id_inventario", foto.IdInventario);

                            comando.Parameters.AddWithValue(
                                "@ruta", foto.RutaArchivo);

                            comando.Parameters.AddWithValue(
                                "@nombre", foto.NombreArchivo);

                            comando.Parameters.AddWithValue(
                                "@principal", foto.EsPrincipal);

                            comando.ExecuteNonQuery();

                            idGenerado = Convert.ToInt32(comando.LastInsertedId);
                        }

                        transaccion.Commit();

                        return idGenerado;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }

        // =====================================================
        // LISTAR FOTOGRAFÍAS DE UNA PIEZA
        // =====================================================
        public List<E_InventarioFoto> ListarPorInventario(int idInventario)
        {
            List<E_InventarioFoto> lista =
                new List<E_InventarioFoto>();

            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                string consulta = @"
                    SELECT
                        id_foto,
                        id_inventario,
                        ruta_archivo,
                        nombre_archivo,
                        es_principal,
                        fecha_creacion
                    FROM inventario_fotos
                    WHERE id_inventario = @id
                    ORDER BY es_principal DESC, fecha_creacion DESC;";

                using (MySqlCommand comando =
                    new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idInventario);

                    conexion.Open();

                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new E_InventarioFoto
                            {
                                IdFoto = Convert.ToInt32(reader["id_foto"]),
                                IdInventario = Convert.ToInt32(reader["id_inventario"]),
                                RutaArchivo = reader["ruta_archivo"].ToString(),
                                NombreArchivo = reader["nombre_archivo"].ToString(),
                                EsPrincipal = Convert.ToBoolean(reader["es_principal"]),
                                FechaCreacion = Convert.ToDateTime(reader["fecha_creacion"])
                            });
                        }
                    }
                }
            }

            return lista;
        }

        // =====================================================
        // CAMBIAR FOTOGRAFÍA PRINCIPAL
        // =====================================================
        public bool CambiarPrincipal(int idFoto, int idInventario)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                using (MySqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        // Primero comprobar que la fotografía pertenece a la pieza.
                        string verificar = @"
                            SELECT id_foto
                            FROM inventario_fotos
                            WHERE id_foto = @id_foto
                            AND id_inventario = @id_inventario
                            FOR UPDATE;";

                        using (MySqlCommand comando =
                            new MySqlCommand(verificar, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@id_foto", idFoto);
                            comando.Parameters.AddWithValue("@id_inventario", idInventario);

                            object resultado = comando.ExecuteScalar();

                            if (resultado == null)
                            {
                                transaccion.Rollback();
                                return false;
                            }
                        }

                        // Quitar la condición de principal a las demás.
                        string quitarPrincipal = @"
                            UPDATE inventario_fotos
                            SET es_principal = 0
                            WHERE id_inventario = @id_inventario;";

                        using (MySqlCommand comando =
                            new MySqlCommand(quitarPrincipal, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue(
                                "@id_inventario", idInventario);

                            comando.ExecuteNonQuery();
                        }

                        // Establecer la fotografía seleccionada como principal.
                        string establecerPrincipal = @"
                            UPDATE inventario_fotos
                            SET es_principal = 1
                            WHERE id_foto = @id_foto
                            AND id_inventario = @id_inventario;";

                        using (MySqlCommand comando =
                            new MySqlCommand(establecerPrincipal, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@id_foto", idFoto);
                            comando.Parameters.AddWithValue("@id_inventario", idInventario);

                            comando.ExecuteNonQuery();
                        }

                        transaccion.Commit();

                        return true;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }

        // =====================================================
        // ELIMINAR FOTOGRAFÍA
        // =====================================================
        public bool Eliminar(int idFoto, int idInventario)
        {
            using (MySqlConnection conexion = D_Conexion.CrearConexion())
            {
                conexion.Open();

                using (MySqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        // Averiguar si la fotografía que se eliminará es la principal.
                        string verificar = @"
                            SELECT es_principal
                            FROM inventario_fotos
                            WHERE id_foto = @id_foto
                            AND id_inventario = @id_inventario
                            FOR UPDATE;";

                        bool eraPrincipal;

                        using (MySqlCommand comando =
                            new MySqlCommand(verificar, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@id_foto", idFoto);
                            comando.Parameters.AddWithValue("@id_inventario", idInventario);

                            object resultado = comando.ExecuteScalar();

                            if (resultado == null)
                            {
                                transaccion.Rollback();
                                return false;
                            }

                            eraPrincipal = Convert.ToBoolean(resultado);
                        }

                        // Eliminar el registro de la fotografía.
                        string consulta = @"
                            DELETE FROM inventario_fotos
                            WHERE id_foto = @id_foto
                            AND id_inventario = @id_inventario;";

                        using (MySqlCommand comando =
                            new MySqlCommand(consulta, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@id_foto", idFoto);
                            comando.Parameters.AddWithValue("@id_inventario", idInventario);

                            if (comando.ExecuteNonQuery() == 0)
                            {
                                transaccion.Rollback();
                                return false;
                            }
                        }

                        // Si eliminamos la principal, elegir otra automáticamente.
                        if (eraPrincipal)
                        {
                            string buscarSiguiente = @"
                                SELECT id_foto
                                FROM inventario_fotos
                                WHERE id_inventario = @id_inventario
                                ORDER BY fecha_creacion DESC, id_foto DESC
                                LIMIT 1;";

                            object siguienteId;

                            using (MySqlCommand comando =
                                new MySqlCommand(buscarSiguiente, conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue(
                                    "@id_inventario", idInventario);

                                siguienteId = comando.ExecuteScalar();
                            }

                            if (siguienteId != null)
                            {
                                string establecerPrincipal = @"
                                    UPDATE inventario_fotos
                                    SET es_principal = 1
                                    WHERE id_foto = @id_foto
                                    AND id_inventario = @id_inventario;";

                                using (MySqlCommand comando =
                                    new MySqlCommand(
                                        establecerPrincipal, conexion, transaccion))
                                {
                                    comando.Parameters.AddWithValue(
                                        "@id_foto", siguienteId);

                                    comando.Parameters.AddWithValue(
                                        "@id_inventario", idInventario);

                                    comando.ExecuteNonQuery();
                                }
                            }
                        }

                        transaccion.Commit();

                        return true;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
