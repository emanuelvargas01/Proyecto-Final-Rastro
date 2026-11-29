
using System;
using System.Collections.Generic;
using Entidades;
using Datos;

namespace Negocio
{
    public class C_Venta : I_Venta
    {
        private readonly D_Venta datosVenta = new D_Venta();

        private readonly C_Inventario negocioInventario =
            new C_Inventario();

        private const decimal PORCENTAJE_ITBMS = 7.00m;

        // =========================================
        // REGISTRAR VENTA
        // =========================================
        public int Registrar(
            E_Venta venta,
            List<E_DetalleVenta> detalles)
        {
            // 1. Validar información general
            if (venta == null)
                throw new ArgumentException(
                    "La información de la venta es obligatoria.");

            if (venta.IdCliente <= 0)
                throw new ArgumentException(
                    "Debe seleccionar un cliente válido.");

            if (venta.IdUsuario <= 0)
                throw new ArgumentException(
                    "El usuario que registra la venta no es válido.");

            if (detalles == null || detalles.Count == 0)
                throw new ArgumentException(
                    "Debe agregar al menos un producto.");

            // 2. Validar productos y calcular importes
            decimal subtotalGeneral = 0;

            foreach (E_DetalleVenta detalle in detalles)
            {
                if (detalle == null)
                    throw new ArgumentException(
                        "La lista contiene un producto inválido.");

                if (detalle.IdInventario <= 0)
                    throw new ArgumentException(
                        "Hay un producto con identificador inválido.");

                if (detalle.Cantidad <= 0)
                    throw new ArgumentException(
                        "La cantidad de cada producto debe ser mayor que cero.");

                // Consultar el producto directamente en inventario
                E_Inventario producto =
                    negocioInventario.ObtenerPorId(
                        detalle.IdInventario);

                if (producto == null)
                    throw new InvalidOperationException(
                        "Uno de los productos no existe en el inventario.");

                if (!producto.Estado)
                    throw new InvalidOperationException(
                        "El producto " + producto.Nombre +
                        " está inactivo.");

                if (detalle.Cantidad > producto.Cantidad)
                    throw new InvalidOperationException(
                        "Existencias insuficientes para el producto: " +
                        producto.Nombre);

                if (producto.Precio <= 0)
                    throw new InvalidOperationException(
                        "El producto " + producto.Nombre +
                        " no tiene un precio válido.");

                // El precio se toma de la base de datos,
                // nunca del formulario.
                detalle.PrecioUnitario = producto.Precio;

                detalle.SubtotalLinea = Math.Round(
                    detalle.PrecioUnitario * detalle.Cantidad,
                    2,
                    MidpointRounding.AwayFromZero);

                detalle.NombreProducto = producto.Nombre;

                subtotalGeneral += detalle.SubtotalLinea;
            }

            // 3. Calcular ITBMS y total
            decimal impuesto = Math.Round(
                subtotalGeneral * PORCENTAJE_ITBMS / 100m,
                2,
                MidpointRounding.AwayFromZero);

            decimal total = subtotalGeneral + impuesto;

            // 4. Preparar información definitiva
            venta.Subtotal = subtotalGeneral;
            venta.PorcentajeItbms = PORCENTAJE_ITBMS;
            venta.Itbms = impuesto;
            venta.Total = total;
            venta.Estado = "Completada";

            // 5. Enviar a la capa Datos
            return datosVenta.Registrar(venta, detalles);
        }

        // =========================================
        // LISTAR VENTAS
        // =========================================
        public List<E_Venta> Listar()
        {
            return datosVenta.Listar();
        }
        public List<E_DetalleVenta> ListarDetalles(int idVenta)
        {
            if (idVenta <= 0)
                throw new Exception("El número de venta no es válido.");

            D_DetalleVenta datosDetalle = new D_DetalleVenta();

            return datosDetalle.ListarPorVenta(idVenta);
        }

        // =========================================
        // REPORTE DE VENTAS POR MES
        // =========================================
        public List<E_ReporteVentaMensual> ReportarVentasMensuales()
        {
            return datosVenta.ReportarVentasMensuales();
        }

        // =========================================
        // REPORTE DE VENTAS POR CATEGORÍA
        // =========================================
        public List<E_ReporteVentaCategoria> ReportarVentasPorCategoria()
        {
            return datosVenta.ReportarVentasPorCategoria();
        }

        // =========================================
        // REPORTE DE PIEZAS MÁS VENDIDAS
        // =========================================
        public List<E_ReportePiezaVendida> ReportarPiezasMasVendidas()
        {
            return datosVenta.ReportarPiezasMasVendidas();
        }

    }
}
