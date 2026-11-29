
<%@ Page Title="Reportes | RASTRO" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Reportes.aspx.cs"
    Inherits="Proyecto_Final_Rastro.Reportes"
    MaintainScrollPositionOnPostBack="true" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">

    <style>
        .reports-page {
            padding: 25px;
        }

        .reports-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
            margin-bottom: 25px;
        }

        .reports-header h2 {
            color: #172b4d;
            margin: 0;
            font-size: 26px;
        }

        .reports-header p {
            color: #718096;
            margin: 6px 0 0;
        }

        .reports-cards {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(190px, 1fr));
            gap: 18px;
            margin-bottom: 25px;
        }

        .report-card {
            background: white;
            padding: 22px;
            border-radius: 12px;
            box-shadow: 0 3px 12px rgba(0,0,0,.06);
            border: 1px solid #edf0f5;
        }

        .report-card span {
            color: #718096;
            font-size: 13px;
        }

        .report-card h3 {
            color: #172b4d;
            font-size: 27px;
            margin: 10px 0 0;
        }

        .report-panel {
            background: white;
            padding: 24px;
            border-radius: 12px;
            box-shadow: 0 3px 12px rgba(0,0,0,.06);
            border: 1px solid #edf0f5;
            margin-bottom: 25px;
        }

        .report-panel h3 {
            color: #172b4d;
            margin: 0 0 20px;
        }

        .report-filters {
            display: flex;
            align-items: end;
            flex-wrap: wrap;
            gap: 15px;
            margin-bottom: 20px;
        }

        .report-field {
            display: flex;
            flex-direction: column;
            gap: 7px;
        }

        .report-field label {
            color: #475569;
            font-size: 13px;
            font-weight: 600;
        }

        .report-input {
            min-width: 190px;
            padding: 10px 12px;
            border: 1px solid #dce2ea;
            border-radius: 7px;
            outline: none;
        }

        .report-input:focus {
            border-color: #2563eb;
        }

        .report-button {
            padding: 11px 20px;
            border: none;
            border-radius: 7px;
            background: #1d4ed8;
            color: white;
            cursor: pointer;
            font-weight: 600;
        }

        .report-button:hover {
            background: #1e40af;
        }

        .report-table-container {
            overflow-x: auto;
        }

        .report-table {
            width: 100%;
            border-collapse: collapse;
            min-width: 850px;
        }

        .report-table th {
            background: #172b4d;
            color: white;
            padding: 13px;
            text-align: left;
            font-size: 13px;
        }

        .report-table td {
            padding: 12px;
            border-bottom: 1px solid #edf0f5;
            color: #475569;
            font-size: 13px;
        }

        .report-table tr:hover td {
            background: #f8fafc;
        }

        .report-status {
            padding: 5px 10px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: bold;
        }

        .report-active {
            background: #dcfce7;
            color: #166534;
        }

        .report-inactive {
            background: #fee2e2;
            color: #991b1b;
        }

        .report-message {
            display: block;
            margin-bottom: 15px;
            color: #475569;
        }

        @media(max-width: 600px) {
            .reports-page {
                padding: 15px;
            }

            .report-input {
                min-width: 100%;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="reports-page"
     onkeydown="if(event.key === 'Enter' && event.target.tagName !== 'TEXTAREA') { event.preventDefault(); document.getElementById('<%= btnFiltrar.ClientID %>').click(); }">

        <div class="reports-header">
            <div>
                <h2>Centro de reportes</h2>
                <p>Consulta y analiza la información de RASTRO.</p>
            </div>
        </div>

        <div class="reports-cards">

            <div class="report-card">
                <span>Total de piezas registradas</span>
                <h3>
                    <asp:Label ID="lblTotalPiezas" runat="server" Text="0" />
                </h3>
            </div>

            <div class="report-card">
                <span>Piezas activas</span>
                <h3>
                    <asp:Label ID="lblPiezasActivas" runat="server" Text="0" />
                </h3>
            </div>

            <div class="report-card">
                <span>Unidades disponibles</span>
                <h3>
                    <asp:Label ID="lblUnidades" runat="server" Text="0" />
                </h3>
            </div>

            <div class="report-card">
                <span>Valor del inventario activo</span>
                <h3>
                    $<asp:Label ID="lblValorInventario" runat="server" Text="0.00" />
                </h3>
            </div>

        </div>

        <div class="report-panel">

            <h3>Reporte general de inventario</h3>

            <div class="report-filters">

                <div class="report-field">
                    <label>Categoría</label>

                    <asp:DropDownList ID="ddlCategoria"
                        runat="server"
                        CssClass="report-input"
                        AppendDataBoundItems="true">
                        <asp:ListItem Value="0">Todas las categorías</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="report-field">
                    <label>Estado</label>

                    <asp:DropDownList ID="ddlEstado"
                        runat="server"
                        CssClass="report-input">
                        <asp:ListItem Value="Todos">Todos</asp:ListItem>
                        <asp:ListItem Value="Activo">Activos</asp:ListItem>
                        <asp:ListItem Value="Inactivo">Inactivos</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="report-field">
                    <label>Buscar pieza</label>

                    <asp:TextBox ID="txtBuscar"
                        runat="server"
                        CssClass="report-input"
                        placeholder="Nombre, marca o modelo..." />
                </div>

                <asp:Button ID="btnFiltrar"
                    runat="server"
                    Text="Aplicar filtros"
                    CssClass="report-button"
                    OnClick="btnFiltrar_Click" />
                <asp:Button ID="btnExportarExcel"
                runat="server"
                Text="Exportar a Excel"
                CssClass="report-button"
                OnClick="btnExportarExcel_Click" />

            </div>

            <asp:Label ID="lblMensaje"
                runat="server"
                CssClass="report-message" />

            <div class="report-table-container">

                <asp:GridView ID="gvInventario"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="report-table"
                    GridLines="None"
                    EmptyDataText="No se encontraron piezas para mostrar.">

                    <Columns>

                        <asp:BoundField DataField="IdInventario"
                            HeaderText="ID" />

                        <asp:BoundField DataField="Nombre"
                            HeaderText="Pieza" />

                        <asp:BoundField DataField="NombreCategoria"
                            HeaderText="Categoría" />

                        <asp:BoundField DataField="MarcaVehiculo"
                            HeaderText="Marca" />

                        <asp:BoundField DataField="ModeloVehiculo"
                            HeaderText="Modelo" />

                        <asp:BoundField DataField="AnioVehiculo"
                            HeaderText="Año" />

                        <asp:BoundField DataField="Precio"
                            HeaderText="Precio"
                            DataFormatString="${0:N2}" />

                        <asp:BoundField DataField="Cantidad"
                            HeaderText="Existencias" />

                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class='<%# Convert.ToBoolean(Eval("Estado")) ? "report-status report-active" : "report-status report-inactive" %>'>
                                    <%# Convert.ToBoolean(Eval("Estado")) ? "Activo" : "Inactivo" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

        </div>

    </div>

</asp:Content>
