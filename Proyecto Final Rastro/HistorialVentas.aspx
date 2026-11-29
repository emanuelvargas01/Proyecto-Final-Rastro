
<%@ Page Title="Historial de ventas | RASTRO" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="HistorialVentas.aspx.cs"
    Inherits="Proyecto_Final_Rastro.HistorialVentas" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .history-page {
            padding: 10px;
        }

        .history-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
            flex-wrap: wrap;
            gap: 15px;
        }

        .history-header h2 {
            margin: 0;
            color: #172554;
        }

        .history-header p {
            color: #64748b;
            margin: 6px 0 0;
        }

        .history-panel {
            background: white;
            padding: 25px;
            border-radius: 12px;
            box-shadow: 0 3px 12px rgba(0,0,0,0.05);
        }

        .history-table {
            width: 100%;
            border-collapse: collapse;
        }

        .history-table th {
            background: #172554;
            color: white;
            padding: 13px;
            text-align: left;
        }

        .history-table td {
            padding: 13px;
            border-bottom: 1px solid #e2e8f0;
        }

        .history-message {
            display: block;
            margin-bottom: 15px;
        }

        .history-back {
            display: inline-block;
            padding: 10px 18px;
            background: #2563eb;
            color: white;
            text-decoration: none;
            border-radius: 7px;
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="history-page">

        <div class="history-header">
            <div>
                <h2>Historial de ventas</h2>
                <p>Consulta las operaciones comerciales registradas en RASTRO.</p>
            </div>

            <a href="Ventas.aspx" class="history-back">
                Nueva venta
            </a>
        </div>

        <div class="history-panel">

            <asp:Label ID="lblMensaje"
                runat="server"
                CssClass="history-message" />

            <asp:GridView ID="gvVentas"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="history-table"
                GridLines="None"
                EmptyDataText="Todavía no hay ventas registradas."
                OnRowCommand="gvVentas_RowCommand">

                <Columns>

                    <asp:BoundField DataField="IdVenta"
                        HeaderText="N.º Venta" />

                    <asp:BoundField DataField="FechaVenta"
                        HeaderText="Fecha"
                        DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                    <asp:BoundField DataField="NombreCliente"
                        HeaderText="Cliente" />

                    <asp:BoundField DataField="NombreUsuario"
                        HeaderText="Vendedor" />

                    <asp:BoundField DataField="Subtotal"
                        HeaderText="Subtotal (B/.)"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField DataField="Itbms"
                        HeaderText="ITBMS (B/.)"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField DataField="Total"
                        HeaderText="Total (B/.)"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField DataField="Estado"
                        HeaderText="Estado" />
                    <asp:TemplateField HeaderText="Acción">
                    <ItemTemplate>
                        <asp:Button ID="btnVerDetalle"
                            runat="server"
                            Text="Ver detalle"
                            CssClass="sales-btn sales-btn-primary"
                            CommandName="VerDetalle"
                            CommandArgument='<%# Eval("IdVenta") %>' />
                         </ItemTemplate>
                    </asp:TemplateField>
                </Columns>

            </asp:GridView>

        </div>

    </div>

</asp:Content>
