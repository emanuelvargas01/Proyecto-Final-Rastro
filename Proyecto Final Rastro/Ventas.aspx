
<%@ Page Title="Ventas | RASTRO" Language="C#"
    MaintainScrollPositionOnPostBack="true"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Ventas.aspx.cs"
    Inherits="Proyecto_Final_Rastro.Ventas" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">

    <style>
        .sales-page {
            padding: 10px;
        }

        .sales-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
            flex-wrap: wrap;
            gap: 12px;
        }

        .sales-header h2 {
            color: #172b4d;
            margin: 0;
            font-size: 26px;
        }

        .sales-header p {
            color: #718096;
            margin: 6px 0 0;
        }

        .sales-panel {
            background: #fff;
            border: 1px solid #e5eaf0;
            border-radius: 12px;
            padding: 22px;
            margin-bottom: 22px;
            box-shadow: 0 3px 12px rgba(0,0,0,.04);
        }

        .sales-panel h3 {
            color: #172b4d;
            font-size: 18px;
            margin: 0 0 18px;
        }

        .sales-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 18px;
        }

        .sales-field {
            display: flex;
            flex-direction: column;
            gap: 7px;
        }

        .sales-field label {
            font-size: 13px;
            font-weight: 600;
            color: #42526e;
        }

        .sales-input {
            width: 100%;
            box-sizing: border-box;
            padding: 11px 12px;
            border: 1px solid #dce2ea;
            border-radius: 7px;
            outline: none;
            font-size: 14px;
        }

        .sales-input:focus {
            border-color: #1769aa;
            box-shadow: 0 0 0 2px rgba(23,105,170,.10);
        }

        .sales-search {
            display: flex;
            gap: 10px;
            margin-bottom: 18px;
        }

        .sales-search .sales-input {
            flex: 1;
        }

        .sales-btn {
            border: none;
            border-radius: 7px;
            padding: 10px 17px;
            font-weight: 600;
            cursor: pointer;
            font-size: 13px;
        }

        .sales-btn-primary {
            background: #1769aa;
            color: white;
        }

        .sales-btn-secondary {
            background: #e9eef5;
            color: #344563;
        }

        .sales-btn-success {
            background: #16845b;
            color: white;
        }

        .sales-btn-danger {
            background: #c9372c;
            color: white;
        }

        .sales-table-container {
            width: 100%;
            overflow-x: auto;
        }

        .sales-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
        }

        .sales-table th {
            background: #f4f6f9;
            color: #42526e;
            text-align: left;
            padding: 13px;
            white-space: nowrap;
        }

        .sales-table td {
            padding: 13px;
            border-bottom: 1px solid #edf0f4;
            color: #344563;
        }

        .sales-table tr:hover td {
            background: #f8fafc;
        }

        .sales-totals {
            max-width: 360px;
            margin-left: auto;
            margin-top: 20px;
        }

        .sales-total-row {
            display: flex;
            justify-content: space-between;
            padding: 9px 0;
            color: #42526e;
        }

        .sales-total-final {
            border-top: 1px solid #dce2ea;
            margin-top: 8px;
            padding-top: 15px;
            font-size: 21px;
            font-weight: 700;
            color: #172b4d;
        }

        .sales-actions {
            display: flex;
            justify-content: flex-end;
            gap: 10px;
            flex-wrap: wrap;
            margin-top: 22px;
        }

        .sales-message {
            display: block;
            margin-bottom: 15px;
            font-size: 13px;
            font-weight: 600;
        }

        @media (max-width: 700px) {
            .sales-grid {
                grid-template-columns: 1fr;
            }

            .sales-search {
                flex-direction: column;
            }

            .sales-panel {
                padding: 15px;
            }
        }
    </style>

</asp:Content>


<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sales-page">

        <!-- ENCABEZADO -->
        <div class="sales-header">
            <div>
                <h2>Nueva venta</h2>
                <p>Registra ventas y administra los productos del carrito.</p>
            </div>
            <a href="HistorialVentas.aspx" class="sales-btn sales-btn-secondary">
                Historial de ventas
            </a>
        </div>

        <asp:Label ID="lblMensaje" runat="server"
            CssClass="sales-message" />

        <!-- CLIENTE -->
        <div class="sales-panel">

            <h3>Información del cliente</h3>

            <div class="sales-grid">

                <div class="sales-field">
                    <label>Seleccionar cliente</label>

                    <asp:DropDownList ID="ddlCliente"
                        runat="server"
                        CssClass="sales-input">
                    </asp:DropDownList>
                </div>

                <div class="sales-field">
                    <label>Usuario responsable</label>

                    <asp:TextBox ID="txtUsuario"
                        runat="server"
                        CssClass="sales-input"
                        ReadOnly="true">
                    </asp:TextBox>
                </div>

            </div>

        </div>

        <!-- BUSCAR PRODUCTOS -->
        <div class="sales-panel">

            <h3>Buscar productos</h3>

            <div class="sales-search">

                <asp:TextBox ID="txtBuscarProducto"
                    runat="server"
                    CssClass="sales-input"
                    placeholder="Buscar por nombre, marca o modelo...">
                </asp:TextBox>

               <asp:Button ID="btnBuscarProducto"
                runat="server"
                Text="Buscar"
                CssClass="sales-btn sales-btn-primary"
                OnClick="btnBuscarProducto_Click" />

            </div>

            <div class="sales-table-container">

                <asp:GridView ID="gvProductos"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="sales-table"
                    GridLines="None"
                    EmptyDataText="No se encontraron productos disponibles." 
                    OnRowCommand="gvProductos_RowCommand">

                    <Columns>

                        <asp:BoundField DataField="IdInventario"
                            HeaderText="Código" />

                        <asp:BoundField DataField="Nombre"
                            HeaderText="Producto" />

                        <asp:BoundField DataField="MarcaVehiculo"
                            HeaderText="Marca" />

                        <asp:BoundField DataField="ModeloVehiculo"
                            HeaderText="Modelo" />

                        <asp:BoundField DataField="Precio"
                            HeaderText="Precio"
                            DataFormatString="{0:C2}" />

                        <asp:BoundField DataField="Cantidad"
                            HeaderText="Existencias" />

                        <asp:TemplateField HeaderText="Acción">
                            <ItemTemplate>
                                <asp:Button ID="btnAgregarProducto"
                                    runat="server"
                                    Text="Agregar"
                                    CssClass="sales-btn sales-btn-primary"
                                    CommandName="Agregar"
                                    CommandArgument='<%# Eval("IdInventario") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

        </div>

        <!-- CARRITO -->
        <div class="sales-panel">

            <h3>Productos de la venta</h3>

            <div class="sales-table-container">

                <asp:GridView ID="gvCarrito"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="sales-table"
                    GridLines="None"
                    EmptyDataText="Todavía no has agregado productos al carrito."
                    OnRowCommand="gvCarrito_RowCommand">

                    <Columns>

                        <asp:BoundField DataField="NombreProducto"
                            HeaderText="Producto" />

                        <asp:BoundField DataField="Cantidad"
                            HeaderText="Cantidad" />

                        <asp:BoundField DataField="PrecioUnitario"
                            HeaderText="Precio unitario"
                            DataFormatString="{0:C2}" />

                        <asp:BoundField DataField="SubtotalLinea"
                            HeaderText="Subtotal"
                            DataFormatString="{0:C2}" />

                        <asp:TemplateField HeaderText="Acción">
                            <ItemTemplate>
                                <asp:Button ID="btnEliminarProducto"
                                    runat="server"
                                    Text="Eliminar"
                                    CssClass="sales-btn sales-btn-danger"
                                    CommandName="Eliminar"
                                    CommandArgument='<%# Eval("IdInventario") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

            <!-- TOTALES -->
            <div class="sales-totals">

                <div class="sales-total-row">
                    <span>Subtotal</span>

                    <asp:Label ID="lblSubtotal"
                        runat="server"
                        Text="B/. 0.00" />
                </div>

                <div class="sales-total-row">
                    <span>ITBMS (7 %)</span>

                    <asp:Label ID="lblItbms"
                        runat="server"
                        Text="B/. 0.00" />
                </div>

                <div class="sales-total-row sales-total-final">
                    <span>Total</span>

                    <asp:Label ID="lblTotal"
                        runat="server"
                        Text="B/. 0.00" />
                </div>

            </div>

            <!-- BOTONES -->
            <div class="sales-actions">

               <asp:Button ID="btnLimpiarCarrito"
                    runat="server"
                    Text="Limpiar carrito"
                    CssClass="sales-btn sales-btn-secondary"
                    OnClick="btnLimpiarCarrito_Click" />

                  <asp:Button ID="btnRegistrarVenta"
                    runat="server"
                    Text="Confirmar venta"
                    CssClass="sales-btn sales-btn-primary"
                    OnClick="btnRegistrarVenta_Click" />

            </div>

        </div>

    </div>

</asp:Content>
