
<%@ Page Title="Clientes" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Clientes.aspx.cs"
    Inherits="Proyecto_Final_Rastro.Clientes" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .clientes-page {
            max-width: 1400px;
            margin: 0 auto;
        }

        .page-heading {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 16px;
            margin-bottom: 24px;
        }

        .page-heading h1 {
            margin: 0 0 6px;
            color: #172b4d;
            font-size: 27px;
            font-weight: 700;
        }

        .page-heading p {
            margin: 0;
            color: #718096;
            font-size: 14px;
        }

        .btn-primary-custom {
            border: none;
            border-radius: 9px;
            padding: 11px 18px;
            background: #1269b5;
            color: white;
            font-weight: 600;
            cursor: pointer;
            transition: .2s;
        }

        .btn-primary-custom:hover {
            background: #0d5798;
        }

        .btn-secondary-custom {
            border: 1px solid #d7e0ea;
            border-radius: 9px;
            padding: 10px 17px;
            background: white;
            color: #425466;
            font-weight: 600;
            cursor: pointer;
        }

        .panel-custom {
            background: white;
            border: 1px solid #e5ebf2;
            border-radius: 13px;
            padding: 23px;
            margin-bottom: 22px;
            box-shadow: 0 3px 12px rgba(20, 45, 75, .04);
        }

        .panel-title {
            color: #172b4d;
            font-size: 17px;
            font-weight: 700;
            margin: 0 0 19px;
        }

        .form-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 17px 20px;
        }

        .form-group-custom {
            display: flex;
            flex-direction: column;
            gap: 7px;
        }

        .form-group-custom.full {
            grid-column: 1 / -1;
        }

        .form-group-custom label {
            color: #40536b;
            font-size: 13px;
            font-weight: 600;
        }

        .form-control-custom {
            width: 100%;
            box-sizing: border-box;
            border: 1px solid #dce4ed;
            border-radius: 8px;
            padding: 11px 12px;
            color: #26384d;
            font-family: inherit;
            font-size: 14px;
            outline: none;
            transition: .2s;
        }

        .form-control-custom:focus {
            border-color: #2691dc;
            box-shadow: 0 0 0 3px rgba(38, 145, 220, .12);
        }

        .form-actions {
            display: flex;
            justify-content: flex-end;
            gap: 10px;
            margin-top: 21px;
        }

        .search-row {
            display: flex;
            gap: 10px;
            margin-bottom: 18px;
        }

        .search-row .form-control-custom {
            max-width: 430px;
        }

        .message {
            display: block;
            margin: 0 0 17px;
            padding: 11px 14px;
            border-radius: 8px;
            font-size: 13px;
        }

        .message:empty {
            display: none;
        }

        .message-info {
            background: #eaf4ff;
            color: #155b91;
        }

        .message-error {
            background: #fff0f0;
            color: #a83232;
        }

        .message-success {
            background: #eaf8ef;
            color: #267344;
        }

        .table-container {
            width: 100%;
            overflow-x: auto;
        }

        .clients-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
        }

        .clients-table th {
            background: #f5f8fc;
            color: #52647a;
            text-align: left;
            padding: 13px 12px;
            font-weight: 700;
            white-space: nowrap;
            border-bottom: 1px solid #e5ebf2;
        }

        .clients-table td {
            color: #35465c;
            padding: 13px 12px;
            border-bottom: 1px solid #edf1f5;
            vertical-align: middle;
        }

        .clients-table tr:hover td {
            background: #fafcff;
        }

        .action-link {
            border: none;
            background: none;
            color: #1269b5;
            font-weight: 600;
            cursor: pointer;
            padding: 4px 7px;
        }

        .action-link.danger {
            color: #c34848;
        }

        .empty-message {
            color: #7b8999;
            padding: 25px !important;
            text-align: center !important;
        }

        @media (max-width: 700px) {
            .page-heading {
                align-items: flex-start;
                flex-direction: column;
            }

            .form-grid {
                grid-template-columns: 1fr;
            }

            .form-group-custom.full {
                grid-column: auto;
            }

            .search-row {
                flex-wrap: wrap;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">

    <div class="clientes-page">

        <div class="page-heading">
            <div>
                <h1>Gestión de clientes</h1>
                <p>Registra, consulta y administra los clientes de RASTRO.</p>
            </div>

            <asp:Button ID="btnNuevo" runat="server"
                Text="+ Nuevo cliente"
                CssClass="btn-primary-custom"
                OnClick="btnNuevo_Click" />
        </div>

        <asp:Label ID="lblMensaje" runat="server"
            CssClass="message" EnableViewState="false" />

        <!-- FORMULARIO DE CLIENTE -->
        <asp:Panel ID="pnlFormulario" runat="server"
            CssClass="panel-custom" Visible="false">

            <h2 class="panel-title">
                <asp:Label ID="lblFormularioTitulo" runat="server"
                    Text="Registrar cliente" />
            </h2>

            <asp:HiddenField ID="hfIdCliente" runat="server" />

            <asp:Label ID="lblMensajeFormulario" runat="server"
                CssClass="message" EnableViewState="false" />

            <div class="form-grid">

                <div class="form-group-custom">
                    <label for="<%= txtNombreCompleto.ClientID %>">Nombre completo *</label>
                    <asp:TextBox ID="txtNombreCompleto" runat="server"
                        CssClass="form-control-custom"
                        MaxLength="150"
                        placeholder="Nombre y apellido" />
                </div>

                <div class="form-group-custom">
                    <label for="<%= txtCedula.ClientID %>">Cédula *</label>
                    <asp:TextBox ID="txtCedula" runat="server"
                        CssClass="form-control-custom"
                        MaxLength="30"
                        placeholder="Ej. 8-888-888" />
                </div>

                <div class="form-group-custom">
                    <label for="<%= txtTelefono.ClientID %>">Teléfono *</label>
                    <asp:TextBox ID="txtTelefono" runat="server"
                        CssClass="form-control-custom"
                        MaxLength="25"
                        placeholder="Número de teléfono" />
                </div>

                <div class="form-group-custom">
                    <label for="<%= txtCorreo.ClientID %>">Correo electrónico</label>
                    <asp:TextBox ID="txtCorreo" runat="server"
                        CssClass="form-control-custom"
                        MaxLength="150"
                        TextMode="Email"
                        placeholder="correo@ejemplo.com" />
                </div>

                <div class="form-group-custom full">
                    <label for="<%= txtDireccion.ClientID %>">Dirección</label>
                    <asp:TextBox ID="txtDireccion" runat="server"
                        CssClass="form-control-custom"
                        MaxLength="250"
                        TextMode="MultiLine"
                        Rows="3"
                        placeholder="Dirección del cliente" />
                </div>

            </div>

            <div class="form-actions">
                <asp:Button ID="btnCancelar" runat="server"
                    Text="Cancelar"
                    CssClass="btn-secondary-custom"
                    CausesValidation="false"
                    OnClick="btnCancelar_Click" />

                <asp:Button ID="btnGuardar" runat="server"
                    Text="Guardar cliente"
                    CssClass="btn-primary-custom"
                    OnClick="btnGuardar_Click" />
            </div>

        </asp:Panel>

        <!-- LISTADO DE CLIENTES -->
        <div class="panel-custom">

            <h2 class="panel-title">Clientes registrados</h2>

            <div class="search-row">

                <asp:TextBox ID="txtBuscar" runat="server"
                    CssClass="form-control-custom"
                    placeholder="Buscar por nombre, cédula o teléfono..." />

                <asp:Button ID="btnBuscar" runat="server"
                    Text="Buscar"
                    CssClass="btn-primary-custom"
                    OnClick="btnBuscar_Click" />

                <asp:Button ID="btnLimpiarBusqueda" runat="server"
                    Text="Limpiar"
                    CssClass="btn-secondary-custom"
                    CausesValidation="false"
                    OnClick="btnLimpiarBusqueda_Click" />

            </div>

            <div class="table-container">

                <asp:GridView ID="gvClientes" runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="IdCliente"
                    CssClass="clients-table"
                    GridLines="None"
                    OnRowCommand="gvClientes_RowCommand"
                    EmptyDataText="No se encontraron clientes registrados.">

                    <Columns>

                        <asp:BoundField DataField="IdCliente"
                            HeaderText="ID" />

                        <asp:BoundField DataField="NombreCompleto"
                            HeaderText="Nombre completo" />

                        <asp:BoundField DataField="Cedula"
                            HeaderText="Cédula" />

                        <asp:BoundField DataField="Telefono"
                            HeaderText="Teléfono" />

                        <asp:BoundField DataField="Correo"
                            HeaderText="Correo" />

                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>

                                <asp:LinkButton ID="btnEditarCliente" runat="server"
                                    Text="Editar"
                                    CssClass="action-link"
                                    CommandName="EditarCliente"
                                    CommandArgument="<%# ((GridViewRow)Container).RowIndex %>"
                                    CausesValidation="false" />

                                <asp:LinkButton ID="btnDesactivarCliente" runat="server"
                                    Text="Desactivar"
                                    CssClass="action-link danger"
                                    CommandName="DesactivarCliente"
                                    CommandArgument="<%# ((GridViewRow)Container).RowIndex %>"
                                    CausesValidation="false"
                                    OnClientClick="return confirm('¿Está seguro de desactivar este cliente?');" />

                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                    <EmptyDataRowStyle CssClass="empty-message" />

                </asp:GridView>

            </div>

        </div>

    </div>

</asp:Content>
