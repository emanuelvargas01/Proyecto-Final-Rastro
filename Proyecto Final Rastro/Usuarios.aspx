
<%@ Page Title="Usuarios" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="Proyecto_Final_Rastro.Usuarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .page-heading {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            flex-wrap: wrap;
            margin-bottom: 25px;
        }

        .page-heading h1 {
            font-size: 25px;
            color: #172b45;
            margin-bottom: 7px;
        }

        .page-heading p {
            color: #8493a5;
            font-size: 13px;
        }

        .btn-primary {
            background: #1479c9;
            color: white;
            border: none;
            padding: 12px 18px;
            border-radius: 8px;
            font-size: 13px;
            font-weight: 600;
            cursor: pointer;
        }

        .btn-primary:hover {
            background: #0865ad;
        }

        .btn-secondary {
            background: white;
            color: #475467;
            border: 1px solid #dce3eb;
            padding: 11px 17px;
            border-radius: 8px;
            cursor: pointer;
        }

        .users-card {
            background: white;
            border: 1px solid #e6ebf1;
            border-radius: 11px;
            padding: 23px;
            margin-bottom: 22px;
        }

        .search-container {
            display: flex;
            gap: 10px;
            flex-wrap: wrap;
            margin-bottom: 22px;
        }

        .search-input {
            flex: 1;
            min-width: 200px;
            height: 43px;
            border: 1px solid #dce3eb;
            border-radius: 7px;
            padding: 0 13px;
            outline: none;
            font-size: 13px;
        }

        .search-input:focus,
        .input-control:focus {
            border-color: #1688df;
            box-shadow: 0 0 0 3px rgba(22,136,223,.10);
        }

        .btn-search {
            background: #edf5fc;
            color: #1269b5;
            border: none;
            border-radius: 7px;
            padding: 0 19px;
            cursor: pointer;
            font-weight: 600;
        }

        .table-container {
            overflow-x: auto;
        }

        .users-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
        }

        .users-table th {
            text-align: left;
            color: #718096;
            background: #f8fafc;
            padding: 14px 12px;
            font-size: 11px;
            text-transform: uppercase;
            letter-spacing: .5px;
            white-space: nowrap;
        }

        .users-table td {
            padding: 15px 12px;
            border-bottom: 1px solid #edf0f4;
            color: #344054;
        }

        .users-table tr:hover td {
            background: #fbfdff;
        }

        .status {
            display: inline-block;
            padding: 5px 10px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
        }

        .status-active {
            background: #e8f7ee;
            color: #16834a;
        }

        .status-inactive {
            background: #fff0ed;
            color: #c44735;
        }

        .role {
            color: #2567a5;
            font-weight: 600;
        }

        .action-button {
            background: transparent;
            border: none;
            color: #1479c9;
            font-size: 12px;
            font-weight: 600;
            cursor: pointer;
            margin-right: 10px;
        }

        .action-button:hover {
            text-decoration: underline;
        }

        .action-danger {
            color: #d04444;
        }

        .form-title {
            color: #172b45;
            font-size: 17px;
            margin-bottom: 22px;
        }

        .form-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px;
        }

        .field label {
            display: block;
            color: #475467;
            font-size: 12px;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .input-control {
            width: 100%;
            height: 43px;
            border: 1px solid #dce3eb;
            border-radius: 7px;
            padding: 0 12px;
            font-size: 13px;
            outline: none;
        }

        .check-field {
            display: flex;
            align-items: center;
            gap: 9px;
            margin-top: 25px;
            color: #475467;
            font-size: 13px;
        }

        .form-actions {
            display: flex;
            justify-content: flex-end;
            gap: 10px;
            margin-top: 25px;
        }

        .message {
            display: block;
            margin: 15px 0;
            color: #16834a;
            font-size: 13px;
        }

        .message-error {
            color: #c0392b;
        }

        .password-note {
            color: #8493a5;
            font-size: 11px;
            margin-top: 6px;
        }

        @media (max-width: 650px) {
            .form-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>

    <!-- ENCABEZADO -->
    <div class="page-heading">

        <div>
            <h1>Administración de usuarios</h1>
            <p>Gestiona los usuarios y sus accesos al sistema RASTRO.</p>
        </div>

        <asp:Button
            ID="btnNuevo"
            runat="server"
            Text="+ Nuevo usuario"
            CssClass="btn-primary"
            CausesValidation="false"
            OnClick="btnNuevo_Click" />

    </div>

    <!-- MENSAJES -->
    <asp:Label
        ID="lblMensaje"
        runat="server"
        CssClass="message">
    </asp:Label>

    <!-- FORMULARIO -->
    <asp:Panel ID="pnlFormulario" runat="server" Visible="false"
        CssClass="users-card">

        <h2 class="form-title">
            <asp:Label ID="lblFormularioTitulo" runat="server"
                Text="Nuevo usuario">
            </asp:Label>
        </h2>

        <asp:HiddenField ID="hfIdUsuario" runat="server" />

        <div class="form-grid">

            <div class="field">
                <label>Nombre de usuario</label>

                <asp:TextBox
                    ID="txtNombreUsuario"
                    runat="server"
                    CssClass="input-control"
                    MaxLength="50">
                </asp:TextBox>
            </div>

            <div class="field">
                <label>Nombre completo</label>

                <asp:TextBox
                    ID="txtNombreCompleto"
                    runat="server"
                    CssClass="input-control"
                    MaxLength="100">
                </asp:TextBox>
            </div>
            <!--Aqui se agregan los roles de usuario-->
            <div class="field">
                <label>Rol del usuario</label>

                <asp:DropDownList
                    ID="ddlRol"
                    runat="server"
                    CssClass="input-control">

                    <asp:ListItem Text="Seleccione un rol"
                        Value="">
                    </asp:ListItem>

                    <asp:ListItem Text="Administrador"
                        Value="Administrador">
                    </asp:ListItem>

                    <asp:ListItem Text="Operador"
                        Value="Operador">
                    </asp:ListItem>
                    <asp:ListItem Text="Vendedor"
                     Value="Vendedor">
                    </asp:ListItem>

                </asp:DropDownList>
            </div>

            <div class="field">
                <label>Estado</label>

                <div class="check-field">
                    <asp:CheckBox
                        ID="chkEstado"
                        runat="server"
                        Text="Usuario activo"
                        Checked="true" />
                </div>
            </div>

            <div class="field">
                <label>Contraseña</label>

                <asp:TextBox
                    ID="txtPassword"
                    runat="server"
                    TextMode="Password"
                    CssClass="input-control"
                    MaxLength="100">
                </asp:TextBox>

                <div class="password-note">
                    En edición, déjala vacía si no deseas cambiarla.
                </div>
            </div>

            <div class="field">
                <label>Confirmar contraseña</label>

                <asp:TextBox
                    ID="txtConfirmarPassword"
                    runat="server"
                    TextMode="Password"
                    CssClass="input-control"
                    MaxLength="100">
                </asp:TextBox>
            </div>

        </div>

        <asp:Label
            ID="lblMensajeFormulario"
            runat="server"
            CssClass="message message-error">
        </asp:Label>

        <div class="form-actions">

            <asp:Button
                ID="btnCancelar"
                runat="server"
                Text="Cancelar"
                CssClass="btn-secondary"
                CausesValidation="false"
                OnClick="btnCancelar_Click" />

            <asp:Button
                ID="btnGuardar"
                runat="server"
                Text="Guardar usuario"
                CssClass="btn-primary"
                OnClick="btnGuardar_Click" />

        </div>

    </asp:Panel>

    <!-- LISTADO -->
    <div class="users-card">

        <h2 class="form-title">Usuarios registrados</h2>

        <div class="search-container">

            <asp:TextBox
                ID="txtBuscar"
                runat="server"
                CssClass="search-input"
                placeholder="Buscar por usuario o nombre completo...">
            </asp:TextBox>

            <asp:Button
                ID="btnBuscar"
                runat="server"
                Text="Buscar"
                CssClass="btn-search"
                OnClick="btnBuscar_Click" />

            <asp:Button
                ID="btnLimpiarBusqueda"
                runat="server"
                Text="Limpiar"
                CssClass="btn-secondary"
                CausesValidation="false"
                OnClick="btnLimpiarBusqueda_Click" />

        </div>

        <div class="table-container">

            <asp:GridView
                ID="gvUsuarios"
                runat="server"
                AutoGenerateColumns="false"
                DataKeyNames="IdUsuario"
                CssClass="users-table"
                GridLines="None"
                EmptyDataText="No se encontraron usuarios."
                OnRowCommand="gvUsuarios_RowCommand">

                <Columns>

                    <asp:BoundField
                        DataField="IdUsuario"
                        HeaderText="ID" />

                    <asp:BoundField
                        DataField="NombreUsuario"
                        HeaderText="Usuario" />

                    <asp:BoundField
                        DataField="NombreCompleto"
                        HeaderText="Nombre completo" />

                    <asp:BoundField
                        DataField="Rol"
                        HeaderText="Rol" />

                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>

                            <span class='<%# Convert.ToBoolean(Eval("Estado")) ? "status status-active" : "status status-inactive" %>'>
                                <%# Convert.ToBoolean(Eval("Estado")) ? "Activo" : "Inactivo" %>
                            </span>

                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>

                            <asp:LinkButton
                                ID="btnEditar"
                                runat="server"
                                Text="Editar"
                                CssClass="action-button"
                                CommandName="EditarUsuario"
                                CommandArgument='<%# Eval("IdUsuario") %>'
                                CausesValidation="false">
                            </asp:LinkButton>

                            <asp:LinkButton
                                ID="btnEstado"
                                runat="server"
                                Text='<%# Convert.ToBoolean(Eval("Estado")) ? "Desactivar" : "Activar" %>'
                                CssClass='<%# Convert.ToBoolean(Eval("Estado")) ? "action-button action-danger" : "action-button" %>'
                                CommandName="CambiarEstado"
                                CommandArgument='<%# Eval("IdUsuario") %>'
                                CausesValidation="false"
                                OnClientClick="return confirm('¿Deseas cambiar el estado de este usuario?');">
                            </asp:LinkButton>

                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

    </div>

</asp:Content>
