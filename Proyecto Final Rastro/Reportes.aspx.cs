
using ClosedXML.Excel;
using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
namespace Proyecto_Final_Rastro
{
    public partial class Reportes : Page
    {
        private readonly C_Inventario negocioInventario =
            new C_Inventario();

        private readonly C_Categoria negocioCategoria =
            new C_Categoria();
        private readonly C_Venta negocioVenta =
        new C_Venta();

        protected void Page_Load(object sender, EventArgs e)
        {
            E_Usuario usuario =
                Session["UsuarioActual"] as E_Usuario;

            if (usuario == null)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (usuario.Rol.Equals(
                "Vendedor",
                StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Ventas.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                CargarCategorias();
                CargarReporte();
            }
        }

        // =====================================================
        // CARGAR CATEGORÍAS
        // =====================================================
        private void CargarCategorias()
        {
            ddlCategoria.Items.Clear();

            ddlCategoria.Items.Add(
                new System.Web.UI.WebControls.ListItem(
                    "Todas las categorías", "0"));

            var categorias =
                negocioCategoria.ListarPorEstado(true);

            ddlCategoria.DataSource = categorias;
            ddlCategoria.DataTextField = "Nombre";
            ddlCategoria.DataValueField = "IdCategoria";
            ddlCategoria.DataBind();

            ddlCategoria.Items.Insert(
                0,
                new System.Web.UI.WebControls.ListItem(
                    "Todas las categorías", "0"));
        }

        // =====================================================
        // CARGAR REPORTE GENERAL
        // =====================================================

        private void CargarReporte()
        {
            List<E_Inventario> inventario =
                negocioInventario.ListarTodoParaReporte();

            lblTotalPiezas.Text =
                inventario.Count.ToString();

            lblPiezasActivas.Text =
                inventario.Count(i => i.Estado).ToString();

            lblUnidades.Text =
                inventario.Where(i => i.Estado)
                    .Sum(i => i.Cantidad).ToString();

            decimal valorInventario =
                inventario.Where(i => i.Estado)
                    .Sum(i => i.Precio * i.Cantidad);

            lblValorInventario.Text =
                valorInventario.ToString("N2");

            List<E_Inventario> listaFinal =
                ObtenerInventarioFiltrado();

            gvInventario.DataSource = listaFinal;
            gvInventario.DataBind();

            lblMensaje.Text =
                "Se encontraron " + listaFinal.Count +
                " piezas con los filtros seleccionados.";
        }



        // =====================================================
        // APLICAR FILTROS
        // =====================================================
        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarReporte();
        }

        // =====================================================
        // OBTENER INVENTARIO SEGÚN LOS FILTROS
        // =====================================================
        private List<E_Inventario> ObtenerInventarioFiltrado()
        {
            List<E_Inventario> inventario =
                negocioInventario.ListarTodoParaReporte();

            IEnumerable<E_Inventario> resultado = inventario;

            if (int.TryParse(ddlCategoria.SelectedValue, out int idCategoria)
                && idCategoria > 0)
            {
                resultado = resultado.Where(
                    i => i.IdCategoria == idCategoria);
            }

            if (ddlEstado.SelectedValue == "Activo")
            {
                resultado = resultado.Where(i => i.Estado);
            }
            else if (ddlEstado.SelectedValue == "Inactivo")
            {
                resultado = resultado.Where(i => !i.Estado);
            }

            string filtro = txtBuscar.Text.Trim();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                resultado = resultado.Where(i =>
                    (i.Nombre ?? "").IndexOf(
                        filtro, StringComparison.OrdinalIgnoreCase) >= 0 ||

                    (i.MarcaVehiculo ?? "").IndexOf(
                        filtro, StringComparison.OrdinalIgnoreCase) >= 0 ||

                    (i.ModeloVehiculo ?? "").IndexOf(
                        filtro, StringComparison.OrdinalIgnoreCase) >= 0 ||

                    i.AnioVehiculo.ToString().Contains(filtro));
            }

            return resultado.ToList();
        }

        // =====================================================
        // EXPORTAR INVENTARIO A EXCEL
        // =====================================================

        protected void btnExportarExcel_Click(object sender, EventArgs e)
        {
            E_Usuario usuario =
    Session["UsuarioActual"] as E_Usuario;

            if (usuario == null ||
                usuario.Rol.Equals(
                    "Vendedor",
                    StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Ventas.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            try
            {
                // Obtener información de los cuatro reportes
                List<E_Inventario> inventario =
                    ObtenerInventarioFiltrado();

                List<E_ReporteVentaMensual> ventasMensuales =
                    negocioVenta.ReportarVentasMensuales();

                List<E_ReporteVentaCategoria> ventasCategorias =
                    negocioVenta.ReportarVentasPorCategoria();

                List<E_ReportePiezaVendida> piezasVendidas =
                    negocioVenta.ReportarPiezasMasVendidas();

                using (XLWorkbook libro = new XLWorkbook())
                {
                    // =========================================
                    // HOJA 1: INVENTARIO
                    // =========================================

                    var hojaInventario = CrearHojaReporte(
                        libro,
                        "Inventario",
                        "RASTRO - REPORTE GENERAL DE INVENTARIO",
                        new string[]
                        {
                    "ID", "Pieza", "Categoría", "Marca",
                    "Modelo", "Año", "Precio",
                    "Existencias", "Estado"
                        });

                    int fila = 5;

                    foreach (E_Inventario pieza in inventario)
                    {
                        hojaInventario.Cell(fila, 1).Value = pieza.IdInventario;
                        hojaInventario.Cell(fila, 2).Value = pieza.Nombre;
                        hojaInventario.Cell(fila, 3).Value = pieza.NombreCategoria;
                        hojaInventario.Cell(fila, 4).Value = pieza.MarcaVehiculo;
                        hojaInventario.Cell(fila, 5).Value = pieza.ModeloVehiculo;
                        hojaInventario.Cell(fila, 6).Value = pieza.AnioVehiculo;
                        hojaInventario.Cell(fila, 7).Value = pieza.Precio;
                        hojaInventario.Cell(fila, 8).Value = pieza.Cantidad;
                        hojaInventario.Cell(fila, 9).Value =
                            pieza.Estado ? "Activo" : "Inactivo";

                        fila++;
                    }

                    if (fila > 5)
                    {
                        hojaInventario.Range(5, 7, fila - 1, 7)
                            .Style.NumberFormat.Format = "$#,##0.00";
                    }

                    FinalizarHojaReporte(hojaInventario, 9, fila - 1);

                    // =========================================
                    // HOJA 2: VENTAS POR MES
                    // =========================================

                    var hojaMensual = CrearHojaReporte(
                        libro,
                        "Ventas Mensuales",
                        "RASTRO - ESTADÍSTICAS DE VENTAS POR MES",
                        new string[]
                        {
                    "Año", "Mes", "Cantidad de ventas",
                    "Subtotal", "ITBMS", "Total"
                        });

                    fila = 5;

                    foreach (E_ReporteVentaMensual venta in ventasMensuales)
                    {
                        hojaMensual.Cell(fila, 1).Value = venta.Anio;

                        hojaMensual.Cell(fila, 2).Value =
                            new DateTime(venta.Anio, venta.Mes, 1)
                                .ToString("MMMM", CultureInfo.GetCultureInfo("es-ES"));

                        hojaMensual.Cell(fila, 3).Value = venta.CantidadVentas;
                        hojaMensual.Cell(fila, 4).Value = venta.Subtotal;
                        hojaMensual.Cell(fila, 5).Value = venta.Itbms;
                        hojaMensual.Cell(fila, 6).Value = venta.Total;

                        fila++;
                    }

                    if (fila > 5)
                    {
                        hojaMensual.Range(5, 4, fila - 1, 6)
                            .Style.NumberFormat.Format = "$#,##0.00";
                    }

                    FinalizarHojaReporte(hojaMensual, 6, fila - 1);

                    // =========================================
                    // HOJA 3: VENTAS POR CATEGORÍA
                    // =========================================

                    var hojaCategorias = CrearHojaReporte(
                        libro,
                        "Ventas Categorias",
                        "RASTRO - TOTAL DE VENTAS POR CATEGORÍA",
                        new string[]
                        {
                    "Categoría", "Unidades vendidas", "Total vendido"
                        });

                    fila = 5;

                    foreach (E_ReporteVentaCategoria categoria in ventasCategorias)
                    {
                        hojaCategorias.Cell(fila, 1).Value = categoria.Categoria;
                        hojaCategorias.Cell(fila, 2).Value = categoria.UnidadesVendidas;
                        hojaCategorias.Cell(fila, 3).Value = categoria.TotalVendido;

                        fila++;
                    }

                    if (fila > 5)
                    {
                        hojaCategorias.Range(5, 3, fila - 1, 3)
                            .Style.NumberFormat.Format = "$#,##0.00";
                    }

                    FinalizarHojaReporte(hojaCategorias, 3, fila - 1);

                    // =========================================
                    // HOJA 4: PIEZAS MÁS VENDIDAS
                    // =========================================

                    var hojaPiezas = CrearHojaReporte(
                        libro,
                        "Piezas Mas Vendidas",
                        "RASTRO - PIEZAS MÁS VENDIDAS",
                        new string[]
                        {
                    "ID", "Pieza", "Categoría",
                    "Unidades vendidas", "Total vendido"
                        });

                    fila = 5;

                    foreach (E_ReportePiezaVendida pieza in piezasVendidas)
                    {
                        hojaPiezas.Cell(fila, 1).Value = pieza.IdInventario;
                        hojaPiezas.Cell(fila, 2).Value = pieza.NombrePieza;
                        hojaPiezas.Cell(fila, 3).Value = pieza.Categoria;
                        hojaPiezas.Cell(fila, 4).Value = pieza.UnidadesVendidas;
                        hojaPiezas.Cell(fila, 5).Value = pieza.TotalVendido;

                        fila++;
                    }

                    if (fila > 5)
                    {
                        hojaPiezas.Range(5, 5, fila - 1, 5)
                            .Style.NumberFormat.Format = "$#,##0.00";
                    }

                    FinalizarHojaReporte(hojaPiezas, 5, fila - 1);

                    // =========================================
                    // DESCARGAR EXCEL
                    // =========================================

                    using (MemoryStream memoria = new MemoryStream())
                    {
                        libro.SaveAs(memoria);

                        byte[] archivo = memoria.ToArray();

                        Response.Clear();
                        Response.Buffer = true;
                        Response.ContentType =
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                        Response.AddHeader(
                            "content-disposition",
                            "attachment;filename=Reporte_General_RASTRO.xlsx");

                        Response.BinaryWrite(archivo);
                        Response.Flush();

                        HttpContext.Current.ApplicationInstance.CompleteRequest();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text =
                    "Error al generar el Excel: " + ex.Message;
            }
        }

        private IXLWorksheet CrearHojaReporte(
            XLWorkbook libro,
            string nombreHoja,
            string titulo,
            string[] encabezados)
        {
            var hoja = libro.Worksheets.Add(nombreHoja);

            hoja.Cell(1, 1).Value = titulo;

            hoja.Range(1, 1, 1, encabezados.Length).Merge();

            hoja.Cell(1, 1).Style.Font.Bold = true;
            hoja.Cell(1, 1).Style.Font.FontSize = 16;

            hoja.Cell(1, 1).Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            hoja.Cell(2, 1).Value = "Fecha de generación:";
            hoja.Cell(2, 2).Value = DateTime.Now;

            hoja.Cell(2, 2).Style.DateFormat.Format =
                "dd/MM/yyyy HH:mm";

            for (int columna = 0;
                 columna < encabezados.Length;
                 columna++)
            {
                hoja.Cell(4, columna + 1).Value =
                    encabezados[columna];
            }

            var rangoEncabezado =
                hoja.Range(4, 1, 4, encabezados.Length);

            rangoEncabezado.Style.Font.Bold = true;
            rangoEncabezado.Style.Font.FontColor = XLColor.White;

            rangoEncabezado.Style.Fill.BackgroundColor =
                XLColor.FromHtml("#172B4D");

            rangoEncabezado.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            return hoja;
        }

        private void FinalizarHojaReporte(
            IXLWorksheet hoja,
            int columnas,
            int ultimaFila)
        {
            int filaFinal = Math.Max(4, ultimaFila);

            var rango = hoja.Range(
                4, 1,
                filaFinal,
                columnas);

            rango.Style.Border.OutsideBorder =
                XLBorderStyleValues.Thin;

            rango.Style.Border.InsideBorder =
                XLBorderStyleValues.Thin;

            rango.SetAutoFilter();

            hoja.Columns(1, columnas).AdjustToContents();
        }


    }
}
