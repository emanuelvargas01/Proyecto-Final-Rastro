
<%@ Page Title="Detalle de venta | RASTRO" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="DetalleVenta.aspx.cs"
    Inherits="Proyecto_Final_Rastro.DetalleVenta" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .detail-page {
            padding: 10px;
        }

        .detail-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
            margin-bottom: 25px;
        }

        .detail-header h2 {
            color: #172554;
            margin: 0;
        }

        .detail-header p {
            color: #64748b;
            margin: 6px 0 0;
        }

        .detail-panel {
            background: white;
            padding: 25px;
            border-radius: 12px;
            box-shadow: 0 3px 12px rgba(0,0,0,0.05);
            margin-bottom: 20px;
        }

        .detail-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(210px, 1fr));
            gap: 20px;
        }

        .detail-field span {
            display: block;
            color: #64748b;
            font-size: 13px;
            margin-bottom: 5px;
        }

        .detail-field strong {
            color: #172554;
        }

        .detail-table {
            width: 100%;
            border-collapse: collapse;
        }

        .detail-table th {
            background: #172554;
            color: white;
            padding: 13px;
            text-align: left;
        }

        .detail-table td {
            padding: 13px;
            border-bottom: 1px solid #e2e8f0;
        }

        .detail-totals {
            max-width: 350px;
            margin: 20px 0 0 auto;
        }

        .detail-total-row {
            display: flex;
            justify-content: space-between;
            padding: 9px 0;
            color: #475569;
        }

        .detail-total-final {
            border-top: 2px solid #172554;
            margin-top: 8px;
            padding-top: 15px;
            color: #172554;
            font-size: 19px;
            font-weight: bold;
        }

        .detail-back {
            display: inline-block;
            padding: 10px 18px;
            background: #2563eb;
            color: white;
            text-decoration: none;
            border-radius: 7px;
        }

        .detail-message {
            display: block;
            margin-bottom: 15px;
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="detail-page">

        <div class="detail-header">
            <div>
                <h2>Detalle de venta</h2>
                <p>Consulta los productos y valores de esta operación.</p>
            </div>

            <a href="HistorialVentas.aspx" class="detail-back">
                Volver al historial
            </a>
        </div>

        <asp:Label ID="lblMensaje"
            runat="server"
            CssClass="detail-message" />

        <asp:Panel ID="pnlDetalle" runat="server">

            <div class="detail-panel">

                <h3>Información de la venta</h3>
                <asp:Button ID="btnGenerarPDF"
                runat="server"
                Text="Generar factura PDF"
                CssClass="detail-back"
                OnClick="btnGenerarPDF_Click" />
                <div class="detail-grid">

                    <div class="detail-field">
                        <span>Número de venta</span>
                        <strong>
                            <asp:Label ID="lblIdVenta" runat="server" />
                        </strong>
                    </div>

                    <div class="detail-field">
                        <span>Fecha</span>
                        <strong>
                            <asp:Label ID="lblFecha" runat="server" />
                        </strong>
                    </div>

                    <div class="detail-field">
                        <span>Cliente</span>
                        <strong>
                            <asp:Label ID="lblCliente" runat="server" />
                        </strong>
                    </div>

                    <div class="detail-field">
                        <span>Vendedor</span>
                        <strong>
                            <asp:Label ID="lblVendedor" runat="server" />
                        </strong>
                    </div>

                    <div class="detail-field">
                        <span>Estado</span>
                        <strong>
                            <asp:Label ID="lblEstado" runat="server" />
                        </strong>
                    </div>

                </div>

            </div>

            <div class="detail-panel">

                <h3>Productos vendidos</h3>

                <asp:GridView ID="gvDetalles"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="detail-table"
                    GridLines="None"
                    EmptyDataText="Esta venta no contiene productos.">

                    <Columns>

                        <asp:BoundField DataField="NombreProducto"
                            HeaderText="Producto" />

                        <asp:BoundField DataField="Cantidad"
                            HeaderText="Cantidad" />

                        <asp:BoundField DataField="PrecioUnitario"
                            HeaderText="Precio unitario"
                            DataFormatString="B/. {0:N2}" />

                        <asp:BoundField DataField="SubtotalLinea"
                            HeaderText="Subtotal"
                            DataFormatString="B/. {0:N2}" />

                    </Columns>

                </asp:GridView>

                <div class="detail-totals">

                    <div class="detail-total-row">
                        <span>Subtotal</span>
                        <asp:Label ID="lblSubtotal" runat="server" />
                    </div>

                    <div class="detail-total-row">
                        <span>ITBMS</span>
                        <asp:Label ID="lblItbms" runat="server" />
                    </div>

                    <div class="detail-total-row detail-total-final">
                        <span>Total</span>
                        <asp:Label ID="lblTotal" runat="server" />
                    </div>

                </div>

            </div>

        </asp:Panel>

    </div>

</asp:Content>
