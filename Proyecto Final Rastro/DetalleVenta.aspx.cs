
using System;
using System.Web;
using System.Web.UI;
using Entidades;
using Negocio;
using System.Collections.Generic;
using System.IO;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
namespace Proyecto_Final_Rastro
{
    public partial class DetalleVenta : Page
    {
        private readonly C_Venta negocioVenta = new C_Venta();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioActual"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            E_Usuario usuario = Session["UsuarioActual"] as E_Usuario;

            if (usuario == null)
            {
                Session.Clear();
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarDetalle();
            }
        }

        private void CargarDetalle()
        {
            try
            {
                int idVenta;

                if (!int.TryParse(Request.QueryString["id"], out idVenta)
                    || idVenta <= 0)
                {
                    MostrarError("El número de venta no es válido.");
                    return;
                }

                E_Venta venta = negocioVenta.Listar()
                    .Find(v => v.IdVenta == idVenta);

                if (venta == null)
                {
                    MostrarError("No se encontró la venta solicitada.");
                    return;
                }

                lblIdVenta.Text = venta.IdVenta.ToString();
                lblFecha.Text = venta.FechaVenta.ToString("dd/MM/yyyy HH:mm");
                lblCliente.Text = HttpUtility.HtmlEncode(venta.NombreCliente);
                lblVendedor.Text = HttpUtility.HtmlEncode(venta.NombreUsuario);
                lblEstado.Text = HttpUtility.HtmlEncode(venta.Estado);

                lblSubtotal.Text = "B/. " + venta.Subtotal.ToString("N2");
                lblItbms.Text = "B/. " + venta.Itbms.ToString("N2");
                lblTotal.Text = "B/. " + venta.Total.ToString("N2");

                gvDetalles.DataSource =
                    negocioVenta.ListarDetalles(idVenta);

                gvDetalles.DataBind();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo cargar el detalle: " +
                    HttpUtility.HtmlEncode(ex.Message));
            }
        }

        private void MostrarError(string mensaje)
        {
            pnlDetalle.Visible = false;

            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor =
                System.Drawing.Color.FromArgb(201, 55, 44);
        }

        protected void btnGenerarPDF_Click(object sender, EventArgs e)
        {
            try
            {
                int idVenta;

                if (!int.TryParse(Request.QueryString["id"], out idVenta)
                    || idVenta <= 0)
                {
                    MostrarError("El número de venta no es válido.");
                    return;
                }

                E_Venta venta = negocioVenta.Listar()
                    .Find(v => v.IdVenta == idVenta);

                if (venta == null)
                {
                    MostrarError("No se encontró la venta.");
                    return;
                }

                List<E_DetalleVenta> detalles =
                    negocioVenta.ListarDetalles(idVenta);

                if (detalles == null || detalles.Count == 0)
                {
                    MostrarError("La venta no contiene productos.");
                    return;
                }

                using (PdfDocument documento = new PdfDocument())
                {
                    documento.Info.Title = "Comprobante de venta RASTRO";
                    documento.Info.Subject = "Venta número " + idVenta;

                    XFont titulo = new XFont("Arial", 20, XFontStyle.Bold);
                    XFont subtitulo = new XFont("Arial", 11, XFontStyle.Bold);
                    XFont normal = new XFont("Arial", 10, XFontStyle.Regular);
                    XFont negrita = new XFont("Arial", 10, XFontStyle.Bold);
                    XFont pequeno = new XFont("Arial", 8, XFontStyle.Regular);

                    PdfPage pagina = documento.AddPage();
                    pagina.Size = PdfSharp.PageSize.A4;

                    XGraphics grafico = XGraphics.FromPdfPage(pagina);

                    double margen = 40;
                    double ancho = pagina.Width.Point - (margen * 2);
                    double y = 40;

                    // ENCABEZADO
                    grafico.DrawString(
                        "RASTRO",
                        titulo,
                        XBrushes.DarkBlue,
                        new XPoint(margen, y + 20));

                    grafico.DrawString(
                        "COMPROBANTE DE VENTA",
                        subtitulo,
                        XBrushes.Black,
                        new XPoint(margen, y + 45));

                    grafico.DrawString(
                        "N.º " + venta.IdVenta,
                        negrita,
                        XBrushes.Black,
                        new XPoint(ancho + margen - 100, y + 20));

                    y += 75;

                    grafico.DrawLine(
                        XPens.DarkBlue,
                        margen,
                        y,
                        margen + ancho,
                        y);

                    y += 25;

                    // INFORMACIÓN
                    grafico.DrawString(
                        "Fecha: " + venta.FechaVenta.ToString("dd/MM/yyyy HH:mm"),
                        normal,
                        XBrushes.Black,
                        new XPoint(margen, y));

                    y += 20;

                    grafico.DrawString(
                        "Cliente: " + (venta.NombreCliente ?? ""),
                        normal,
                        XBrushes.Black,
                        new XPoint(margen, y));

                    y += 20;

                    grafico.DrawString(
                        "Vendedor: " + (venta.NombreUsuario ?? ""),
                        normal,
                        XBrushes.Black,
                        new XPoint(margen, y));

                    y += 35;

                    // TABLA
                    double xProducto = margen;
                    double xCantidad = margen + 265;
                    double xPrecio = margen + 325;
                    double xSubtotal = margen + 410;

                    DibujarEncabezadoTabla(
                        grafico, margen, y, ancho,
                        subtitulo, xProducto, xCantidad,
                        xPrecio, xSubtotal);

                    y += 30;

                    foreach (E_DetalleVenta detalle in detalles)
                    {
                        if (y > pagina.Height.Point - 100)
                        {
                            grafico.Dispose();

                            pagina = documento.AddPage();
                            pagina.Size = PdfSharp.PageSize.A4;

                            grafico = XGraphics.FromPdfPage(pagina);
                            y = 45;

                            grafico.DrawString(
                                "RASTRO - Venta N.º " + venta.IdVenta,
                                subtitulo,
                                XBrushes.DarkBlue,
                                new XPoint(margen, y));

                            y += 30;

                            DibujarEncabezadoTabla(
                                grafico, margen, y, ancho,
                                subtitulo, xProducto, xCantidad,
                                xPrecio, xSubtotal);

                            y += 30;
                        }

                        string nombre = detalle.NombreProducto ?? "";

                        if (nombre.Length > 38)
                            nombre = nombre.Substring(0, 35) + "...";

                        grafico.DrawString(
                            nombre,
                            normal,
                            XBrushes.Black,
                            new XPoint(xProducto, y));

                        grafico.DrawString(
                            detalle.Cantidad.ToString(),
                            normal,
                            XBrushes.Black,
                            new XPoint(xCantidad, y));

                        grafico.DrawString(
                            "B/. " + detalle.PrecioUnitario.ToString("N2"),
                            normal,
                            XBrushes.Black,
                            new XPoint(xPrecio, y));

                        grafico.DrawString(
                            "B/. " + detalle.SubtotalLinea.ToString("N2"),
                            normal,
                            XBrushes.Black,
                            new XPoint(xSubtotal, y));

                        y += 23;

                        grafico.DrawLine(
                            XPens.LightGray,
                            margen,
                            y - 8,
                            margen + ancho,
                            y - 8);
                    }

                    // TOTALES
                    y += 15;

                    if (y > pagina.Height.Point - 130)
                    {
                        grafico.Dispose();

                        pagina = documento.AddPage();
                        pagina.Size = PdfSharp.PageSize.A4;

                        grafico = XGraphics.FromPdfPage(pagina);
                        y = 50;

                        grafico.DrawString(
                            "RASTRO - Venta N.º " + venta.IdVenta,
                            subtitulo,
                            XBrushes.DarkBlue,
                            new XPoint(margen, y));

                        y += 35;
                    }

                    double xTotal = margen + 300;

                    grafico.DrawString(
                        "Subtotal:",
                        normal,
                        XBrushes.Black,
                        new XPoint(xTotal, y));

                    grafico.DrawString(
                        "B/. " + venta.Subtotal.ToString("N2"),
                        normal,
                        XBrushes.Black,
                        new XPoint(xSubtotal, y));

                    y += 22;

                    grafico.DrawString(
                        "ITBMS (" + venta.PorcentajeItbms.ToString("N2") + "%):",
                        normal,
                        XBrushes.Black,
                        new XPoint(xTotal, y));

                    grafico.DrawString(
                        "B/. " + venta.Itbms.ToString("N2"),
                        normal,
                        XBrushes.Black,
                        new XPoint(xSubtotal, y));

                    y += 25;

                    grafico.DrawLine(
                        XPens.DarkBlue,
                        xTotal,
                        y - 10,
                        margen + ancho,
                        y - 10);

                    grafico.DrawString(
                        "TOTAL:",
                        subtitulo,
                        XBrushes.DarkBlue,
                        new XPoint(xTotal, y));

                    grafico.DrawString(
                        "B/. " + venta.Total.ToString("N2"),
                        subtitulo,
                        XBrushes.DarkBlue,
                        new XPoint(xSubtotal, y));

                    y += 45;

                    grafico.DrawString(
                        "Gracias por su compra.",
                        pequeno,
                        XBrushes.Gray,
                        new XPoint(margen, y));

                    grafico.Dispose();

                    using (MemoryStream memoria = new MemoryStream())
                    {
                        documento.Save(memoria, false);

                        byte[] archivo = memoria.ToArray();

                        Response.Clear();
                        Response.ContentType = "application/pdf";

                        Response.AddHeader(
                            "Content-Disposition",
                            "attachment; filename=RASTRO_Venta_" +
                            idVenta + ".pdf");

                        Response.BinaryWrite(archivo);
                        Response.Flush();

                        Context.ApplicationInstance.CompleteRequest();
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError(
                    "No se pudo generar la factura: " +
                    HttpUtility.HtmlEncode(ex.Message));
            }
        }

        private void DibujarEncabezadoTabla(
            XGraphics grafico,
            double margen,
            double y,
            double ancho,
            XFont fuente,
            double xProducto,
            double xCantidad,
            double xPrecio,
            double xSubtotal)
        {
            grafico.DrawString(
                "Producto",
                fuente,
                XBrushes.DarkBlue,
                new XPoint(xProducto, y));

            grafico.DrawString(
                "Cant.",
                fuente,
                XBrushes.DarkBlue,
                new XPoint(xCantidad, y));

            grafico.DrawString(
                "Precio",
                fuente,
                XBrushes.DarkBlue,
                new XPoint(xPrecio, y));

            grafico.DrawString(
                "Subtotal",
                fuente,
                XBrushes.DarkBlue,
                new XPoint(xSubtotal, y));

            grafico.DrawLine(
                XPens.DarkBlue,
                margen,
                y + 8,
                margen + ancho,
                y + 8);
        }

    }
}
