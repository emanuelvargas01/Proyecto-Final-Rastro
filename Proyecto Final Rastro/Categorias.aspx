
<%@ Page Title="Categorías" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Categorias.aspx.cs"
    Inherits="Proyecto_Final_Rastro.Categorias" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="HeadContent" runat="server">

    <style>
        .categoria-page { max-width: 1400px; margin: 0 auto; }

        .page-heading {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 16px;
            margin-bottom: 24px;
        }

        .page-heading h1 {
            color: #172b4d;
            font-size: 27px;
            margin-bottom: 6px;
        }

        .page-heading p { color: #718096; font-size: 14px; }

        .panel-custom {
            background: white;
            border: 1px solid #e5ebf2;
            border-radius: 13px;
            padding: 23px;
            margin-bottom: 22px;
            box-shadow: 0 3px 12px rgba(20,45,75,.04);
        }

        .panel-title {
            color: #172b4d;
            font-size: 17px;
            font-weight: 700;
            margin-bottom: 19px;
        }

        .btn-primary-custom {
            border: none;
            border-radius: 9px;
            padding: 11px 18px;
            background: #1269b5;
            color: white;
            font-weight: 600;
            cursor: pointer;
        }

        .btn-primary-custom:hover { background: #0d5798; }

        .btn-secondary-custom {
            border: 1px solid #d7e0ea;
            border-radius: 9px;
            padding: 10px 17px;
            background: white;
            color: #425466;
            font-weight: 600;
            cursor: pointer;
        }

        .form-grid {
            display: grid;
            grid-template-columns: repeat(2,minmax(0,1fr));
            gap: 17px 20px;
        }

        .form-group-custom {
            display: flex;
            flex-direction: column;
            gap: 7px;
        }

        .form-group-custom.full { grid-column: 1 / -1; }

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
        }

        .form-control-custom:focus {
            border-color: #2691dc;
            box-shadow: 0 0 0 3px rgba(38,145,220,.12);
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
            flex-wrap: wrap;
        }

        .search-row .form-control-custom { max-width: 330px; }

        .message {
            display: block;
            margin-bottom: 17px;
            padding: 11px 14px;
            border-radius: 8px;
            font-size: 13px;
        }

        .message:empty { display: none; }

        .message-success { background: #eaf8ef; color: #267344; }
        .message-error { background: #fff0f0; color: #a83232; }

        .table-container { width: 100%; overflow-x: auto; }

        .categories-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
        }

        .categories-table th {
            background: #f5f8fc;
            color: #52647a;
            text-align: left;
            padding: 13px 12px;
            white-space: nowrap;
            border-bottom: 1px solid #e5ebf2;
        }

        .categories-table td {
            color: #35465c;
            padding: 13px 12px;
            border-bottom: 1px solid #edf1f5;
            vertical-align: middle;
        }

        .action-link {
            border: none;
            background: none;
            color: #1269b5;
            font-weight: 600;
            cursor: pointer;
            padding: 4px 7px;
        }

        .action-link.danger { color: #c34848; }
        .action-link.success { color: #21834b; }

        .status-active {
            color: #21834b;
            background: #eaf8ef;
            padding: 5px 9px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 700;
        }

        .status-inactive {
            color: #a05b32;
            background: #fff3e8;
            padding: 5px 9px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 700;
        }

        @media(max-width:700px) {
            .page-heading { align-items: flex-start; flex-direction: column; }
            .form-grid { grid-template-columns: 1fr; }
            .form-group-custom.full { grid-column: auto; }
        }
    </style>

</asp:Content>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">

    <div class="categoria-page">

        <div class="page-heading">
            <div>
                <h1>Gestión de categorías</h1>
                <p>Organiza y administra los tipos de partes automotrices.</p>
            </div>

            <asp:Button ID="btnNuevo" runat="server"
                Text="+ Nueva categoría"
                CssClass="btn-primary-custom"
                OnClick="btnNuevo_Click" />
        </div>

        <asp:Label ID="lblMensaje" runat="server"
            CssClass="message" EnableViewState="false" />

        <!-- FORMULARIO -->
        <asp:Panel ID="pnlFormulario" runat="server"
            CssClass="panel-custom" Visible="false">

            <h2 class="panel-title">
                <asp:Label ID="lblFormularioTitulo" runat="server"
                    Text="Registrar categoría" />
            </h2>

            <asp:HiddenField ID="hfIdCategoria" runat="server" />

            <asp:Label ID="lblMensajeFormulario" runat="server"
                CssClass="message" EnableViewState="false" />

            <div class="form-grid">

                <div class="form-group-custom">
                    <label for="<%= txtNombre.ClientID %>">Nombre *</label>
                    <asp:TextBox ID="txtNombre" runat="server"
                        CssClass="form-control-custom"
                        MaxLength="100"
                        placeholder="Ej. Motores" />
                </div>

                <div class="form-group-custom full">
                    <label for="<%= txtDescripcion.ClientID %>">Descripción</label>
                    <asp:TextBox ID="txtDescripcion" runat="server"
                        CssClass="form-control-custom"
                        MaxLength="255"
                        TextMode="MultiLine"
                        Rows="3"
                        placeholder="Describe qué tipo de piezas pertenecen a esta categoría." />
                </div>

            </div>

            <div class="form-actions">

                <asp:Button ID="btnCancelar" runat="server"
                    Text="Cancelar"
                    CssClass="btn-secondary-custom"
                    CausesValidation="false"
                    OnClick="btnCancelar_Click" />

                <asp:Button ID="btnGuardar" runat="server"
                    Text="Guardar categoría"
                    CssClass="btn-primary-custom"
                    OnClick="btnGuardar_Click" />

            </div>

        </asp:Panel>

        <!-- LISTADO -->
        <div class="panel-custom">

            <h2 class="panel-title">Categorías registradas</h2>

            <div class="search-row">

                <asp:TextBox ID="txtBuscar" runat="server"
                    CssClass="form-control-custom"
                    placeholder="Buscar por nombre..." />

                <asp:DropDownList ID="ddlEstado" runat="server"
                    CssClass="form-control-custom"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlEstado_SelectedIndexChanged">
                    <asp:ListItem Text="Activas" Value="true" />
                    <asp:ListItem Text="Inactivas" Value="false" />
                </asp:DropDownList>

                <asp:Button ID="btnBuscar" runat="server"
                    Text="Buscar"
                    CssClass="btn-primary-custom"
                    OnClick="btnBuscar_Click" />

                <asp:Button ID="btnLimpiar" runat="server"
                    Text="Limpiar"
                    CssClass="btn-secondary-custom"
                    CausesValidation="false"
                    OnClick="btnLimpiar_Click" />

            </div>

            <div class="table-container">

                <asp:GridView ID="gvCategorias" runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="IdCategoria"
                    CssClass="categories-table"
                    GridLines="None"
                    OnRowCommand="gvCategorias_RowCommand"
                    EmptyDataText="No se encontraron categorías.">

                    <Columns>

                        <asp:BoundField DataField="IdCategoria"
                            HeaderText="ID" />

                        <asp:BoundField DataField="Nombre"
                            HeaderText="Nombre" />

                        <asp:BoundField DataField="Descripcion"
                            HeaderText="Descripción" />

                        <asp:BoundField DataField="FechaCreacion"
                            HeaderText="Fecha de creación"
                            DataFormatString="{0:dd/MM/yyyy}" />

                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <asp:Label runat="server"
                                    Text='<%# Convert.ToBoolean(Eval("Estado")) ? "Activa" : "Inactiva" %>'
                                    CssClass='<%# Convert.ToBoolean(Eval("Estado")) ? "status-active" : "status-inactive" %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>

                                <asp:LinkButton runat="server"
                                    Text="Editar"
                                    CssClass="action-link"
                                    CommandName="EditarCategoria"
                                    CommandArgument="<%# ((GridViewRow)Container).RowIndex %>"
                                    CausesValidation="false" />

                                <asp:LinkButton runat="server"
                                    Text='<%# Convert.ToBoolean(Eval("Estado")) ? "Desactivar" : "Reactivar" %>'
                                    CssClass='<%# Convert.ToBoolean(Eval("Estado")) ? "action-link danger" : "action-link success" %>'
                                    CommandName="CambiarEstado"
                                    CommandArgument="<%# ((GridViewRow)Container).RowIndex %>"
                                    CausesValidation="false"
                                    OnClientClick='<%# Convert.ToBoolean(Eval("Estado")) ? "return confirm(\"¿Desea desactivar esta categoría?\");" : "return confirm(\"¿Desea reactivar esta categoría?\");" %>' />

                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>
        </div>

    </div>

</asp:Content>
