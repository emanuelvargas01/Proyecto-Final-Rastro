
<%@ Page Title="Inventario | RASTRO" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Inventario.aspx.cs"
    Inherits="Proyecto_Final_Rastro.Inventario" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .inventory-page {
            padding: 10px 5px 30px;
        }

        .inventory-heading {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
            margin-bottom: 25px;
        }

        .inventory-heading h2 {
            color: #172b4d;
            font-size: 25px;
            font-weight: 700;
            margin: 0 0 5px;
        }

        .inventory-heading p {
            color: #718096;
            margin: 0;
        }

        .inventory-panel {
            background: #fff;
            border: 1px solid #e5eaf1;
            border-radius: 12px;
            padding: 24px;
            margin-bottom: 22px;
            box-shadow: 0 3px 12px rgba(20, 40, 70, .04);
        }

        .inventory-panel h3 {
            color: #203653;
            font-size: 17px;
            font-weight: 700;
            margin: 0 0 20px;
        }

        .inventory-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 17px 20px;
        }

        .inventory-field label {
            display: block;
            color: #42536a;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 7px;
        }

        .inventory-input {
            width: 100%;
            box-sizing: border-box;
            border: 1px solid #d8e0ea;
            border-radius: 7px;
            padding: 10px 12px;
            font-size: 14px;
            color: #26364a;
            background: #fff;
        }

        .inventory-input:focus {
            outline: none;
            border-color: #2875c7;
            box-shadow: 0 0 0 3px rgba(40,117,199,.10);
        }

        .inventory-full {
            grid-column: 1 / -1;
        }

        .inventory-help {
            color: #8190a3;
            font-size: 12px;
            margin-top: 5px;
        }

        .inventory-actions {
            display: flex;
            gap: 10px;
            flex-wrap: wrap;
            margin-top: 20px;
        }

        .inventory-btn {
            border: none;
            border-radius: 7px;
            padding: 10px 17px;
            font-weight: 600;
            cursor: pointer;
            font-size: 13px;
        }

        .inventory-primary {
            background: #1769aa;
            color: #fff;
        }

        .inventory-secondary {
            background: #edf1f6;
            color: #40516a;
        }

        .inventory-search {
            display: flex;
            gap: 10px;
            flex-wrap: wrap;
            align-items: end;
        }

        .inventory-search .inventory-field {
            flex: 1;
            min-width: 180px;
        }

        .inventory-message {
            display: block;
            margin: 12px 0;
            font-size: 13px;
            font-weight: 600;
        }

        .inventory-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
        }

        .inventory-table th {
            background: #f3f6fa;
            color: #45566d;
            text-align: left;
            padding: 13px 10px;
            white-space: nowrap;
        }

        .inventory-table td {
            border-bottom: 1px solid #edf0f4;
            padding: 12px 10px;
            color: #40516a;
            vertical-align: middle;
        }

        .inventory-photo {
            width: 65px;
            height: 55px;
            object-fit: cover;
            border-radius: 7px;
            border: 1px solid #e2e8f0;
        }

        .inventory-no-photo {
            width: 65px;
            height: 55px;
            border-radius: 7px;
            background: #f0f3f7;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #94a3b8;
            font-size: 11px;
        }

        .inventory-status {
            display: inline-block;
            border-radius: 20px;
            padding: 5px 9px;
            font-size: 11px;
            font-weight: 700;
        }

        .inventory-active {
            background: #dcfce7;
            color: #166534;
        }

        .inventory-inactive {
            background: #fee2e2;
            color: #991b1b;
        }

        .inventory-link {
            color: #1769aa;
            font-weight: 600;
            text-decoration: none;
            margin-right: 9px;
        }

        .inventory-link-danger {
            color: #c24141;
        }

        .inventory-table-wrap {
            overflow-x: auto;
        }
        .inventory-detail-grid {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 14px 22px;
}

.inventory-detail-item {
    padding: 11px 13px;
    background: #f7f9fc;
    border: 1px solid #e8edf4;
    border-radius: 8px;
}

.inventory-detail-label {
    display: block;
    color: #718096;
    font-size: 11px;
    font-weight: 700;
    text-transform: uppercase;
    margin-bottom: 5px;
}

.inventory-detail-value {
    color: #26364a;
    font-size: 14px;
    overflow-wrap: anywhere;
}

.inventory-gallery {
    display: grid;
    grid-template-columns: repeat(auto-fill, minmax(150px, 1fr));
    gap: 14px;
    margin-top: 15px;
}

.inventory-gallery-item {
    background: #f7f9fc;
    border: 1px solid #e5eaf1;
    border-radius: 9px;
    padding: 8px;
}

.inventory-gallery-photo {
    width: 100%;
    height: 145px;
    object-fit: contain;
    background: #fff;
    border-radius: 6px;
}

.inventory-gallery-caption {
    display: block;
    color: #526176;
    font-size: 11px;
    margin-top: 7px;
    margin-bottom: 9px;
    font-weight: 600;
}

.inventory-gallery-action {
    display: inline-block;
    margin: 4px 10px 4px 0;
    font-size: 12px;
    font-weight: 600;
    text-decoration: none;
}

.inventory-gallery-action-primary {
    color: #1769aa;
}

.inventory-gallery-action-danger {
    color: #c24141;
}
        @media (max-width: 700px) {
            .inventory-grid,
            .inventory-detail-grid {
                grid-template-columns: 1fr;
            }

            .inventory-full {
                grid-column: auto;
            }

            .inventory-panel {
                padding: 17px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="inventory-page">

        <div class="inventory-heading">
            <div>
                <h2>Inventario de partes</h2>
                <p>Administración de piezas automotrices y existencias.</p>
            </div>

         <asp:Button ID="btnNuevo" runat="server"
            Text="+ Nueva pieza"
            CssClass="inventory-btn inventory-primary"
             OnClick="btnNuevo_Click" />
        </div>

        <asp:Label ID="lblMensaje" runat="server"
            CssClass="inventory-message" />

        <!-- FORMULARIO -->
        <asp:Panel ID="pnlFormulario" runat="server"
            CssClass="inventory-panel" Visible="false">

            <h3>
                <asp:Label ID="lblFormularioTitulo" runat="server"
                    Text="Registrar pieza" />
            </h3>

            <asp:HiddenField ID="hfIdInventario" runat="server" />

            <asp:Label ID="lblMensajeFormulario" runat="server"
                CssClass="inventory-message" />

            <div class="inventory-grid">

                <div class="inventory-field">
                    <label>Nombre de la pieza *</label>
                    <asp:TextBox ID="txtNombre" runat="server"
                        CssClass="inventory-input"
                        MaxLength="150"
                        placeholder="Ej. Retrovisor izquierdo" />
                </div>

                <div class="inventory-field">
                    <label>Categoría *</label>
                    <asp:DropDownList ID="ddlCategoria" runat="server"
                        CssClass="inventory-input"
                        AppendDataBoundItems="true">
                        <asp:ListItem Value="">Seleccione una categoría</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="inventory-field inventory-full">
                    <label>Descripción</label>
                    <asp:TextBox ID="txtDescripcion" runat="server"
                        CssClass="inventory-input"
                        TextMode="MultiLine"
                        Rows="3"
                        MaxLength="5000"
                        placeholder="Detalles y características de la pieza..." />
                </div>

                <div class="inventory-field">
                    <label>Marca del vehículo *</label>
                    <asp:TextBox ID="txtMarca" runat="server"
                        CssClass="inventory-input"
                        MaxLength="80"
                        placeholder="Ej. Toyota" />
                </div>

                <div class="inventory-field">
                    <label>Modelo del vehículo *</label>
                    <asp:TextBox ID="txtModelo" runat="server"
                        CssClass="inventory-input"
                        MaxLength="80"
                        placeholder="Ej. Corolla" />
                </div>

                <div class="inventory-field">
                    <label>Año del vehículo *</label>
                    <asp:TextBox ID="txtAnio" runat="server"
                        CssClass="inventory-input"
                        TextMode="Number"
                        placeholder="Ej. 2020" />
                </div>

                <div class="inventory-field">
                    <label>Precio de venta (B/.) *</label>
                    <asp:TextBox ID="txtPrecio" runat="server"
                        CssClass="inventory-input"
                        TextMode="Number"
                        placeholder="Ej. 125.00" />
                </div>

                <div class="inventory-field">
                    <label>Cantidad disponible *</label>
                    <asp:TextBox ID="txtCantidad" runat="server"
                        CssClass="inventory-input"
                        TextMode="Number"
                        placeholder="Ej. 5" />
                </div>

                <div class="inventory-field inventory-full">
                    <label>Fotografías de la pieza</label>
                    <asp:FileUpload ID="fuFotos" runat="server"
                        CssClass="inventory-input"
                        AllowMultiple="true" />
                    <div class="inventory-help">
                        Formatos permitidos: JPG, JPEG y PNG. Máximo 5 MB por fotografía y 5 fotografías por pieza.
                        La primera fotografía será la principal.
                    </div>
                </div>

            </div>

            <div class="inventory-actions">
                <asp:Button ID="btnGuardar" runat="server"
                    Text="Guardar pieza"
                    CssClass="inventory-btn inventory-primary"
                    OnClick="btnGuardar_Click" />

                <asp:Button ID="btnCancelar" runat="server"
                    Text="Cancelar"
                    CssClass="inventory-btn inventory-secondary"
                    CausesValidation="false"
                    OnClick="btnCancelar_Click" />
            </div>

        </asp:Panel>

        <!-- BUSCADOR Y FILTRO -->
        <div class="inventory-panel">

            <h3>Buscar piezas</h3>

            <div class="inventory-search">

                <div class="inventory-field">
                    <label>Nombre, marca, modelo o año</label>
                    <asp:TextBox ID="txtBuscar" runat="server"
                        CssClass="inventory-input"
                        placeholder="Escriba para buscar..." />
                </div>

                <div class="inventory-field">
                    <label>Estado</label>
                    <asp:DropDownList ID="ddlEstado" runat="server"
                        CssClass="inventory-input"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlEstado_SelectedIndexChanged">
                        <asp:ListItem Value="true" Selected="True">Activas</asp:ListItem>
                        <asp:ListItem Value="false">Inactivas</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <asp:Button ID="btnBuscar" runat="server"
                    Text="Buscar"
                    CssClass="inventory-btn inventory-primary"
                    OnClick="btnBuscar_Click" />

                <asp:Button ID="btnLimpiar" runat="server"
                    Text="Limpiar"
                    CssClass="inventory-btn inventory-secondary"
                    CausesValidation="false"
                    OnClick="btnLimpiar_Click" />

            </div>
        </div>
        <!-- DETALLE DE LA PIEZA -->
<asp:Panel ID="pnlDetalle" runat="server"
    CssClass="inventory-panel" Visible="false">
    <asp:HiddenField ID="hfIdDetalleInventario" runat="server" />
    <div class="inventory-heading">
        <div>
            <h2>Detalle de la pieza</h2>
            <p>Información completa y fotografías registradas.</p>
        </div>

        <asp:Button ID="btnCerrarDetalle" runat="server"
            Text="Cerrar detalle"
            CssClass="inventory-btn inventory-secondary"
            CausesValidation="false"
            OnClick="btnCerrarDetalle_Click" />
    </div>

    <div class="inventory-detail-grid">

        <div class="inventory-detail-item">
            <span class="inventory-detail-label">Nombre</span>
            <asp:Label ID="lblDetalleNombre" runat="server"
                CssClass="inventory-detail-value" />
        </div>

        <div class="inventory-detail-item">
            <span class="inventory-detail-label">Categoría</span>
            <asp:Label ID="lblDetalleCategoria" runat="server"
                CssClass="inventory-detail-value" />
        </div>

        <div class="inventory-detail-item">
            <span class="inventory-detail-label">Marca</span>
            <asp:Label ID="lblDetalleMarca" runat="server"
                CssClass="inventory-detail-value" />
        </div>

        <div class="inventory-detail-item">
            <span class="inventory-detail-label">Modelo</span>
            <asp:Label ID="lblDetalleModelo" runat="server"
                CssClass="inventory-detail-value" />
        </div>

        <div class="inventory-detail-item">
            <span class="inventory-detail-label">Año</span>
            <asp:Label ID="lblDetalleAnio" runat="server"
                CssClass="inventory-detail-value" />
        </div>

        <div class="inventory-detail-item">
            <span class="inventory-detail-label">Precio</span>
            <asp:Label ID="lblDetallePrecio" runat="server"
                CssClass="inventory-detail-value" />
        </div>

        <div class="inventory-detail-item">
            <span class="inventory-detail-label">Existencias</span>
            <asp:Label ID="lblDetalleCantidad" runat="server"
                CssClass="inventory-detail-value" />
        </div>

        <div class="inventory-detail-item">
            <span class="inventory-detail-label">Estado</span>
            <asp:Label ID="lblDetalleEstado" runat="server"
                CssClass="inventory-detail-value" />
        </div>

        <div class="inventory-detail-item"
            style="grid-column: 1 / -1;">

            <span class="inventory-detail-label">Descripción</span>

            <asp:Label ID="lblDetalleDescripcion" runat="server"
                CssClass="inventory-detail-value" />
        </div>

    </div>

    <h3 style="margin-top:24px;">Fotografías de la pieza</h3>

    <asp:Label ID="lblDetalleSinFotos" runat="server"
        CssClass="inventory-help"
        Text="Esta pieza todavía no tiene fotografías registradas." />

    <div class="inventory-gallery">

        <asp:Repeater ID="rptFotos" runat="server" OnItemCommand="rptFotos_ItemCommand">
            <ItemTemplate>

                <div class="inventory-gallery-item">

                    <asp:Image ID="imgGaleria" runat="server"
                        CssClass="inventory-gallery-photo"
                        ImageUrl='<%# ResolveUrl(Convert.ToString(Eval("RutaArchivo"))) %>'
                        AlternateText="Fotografía de la pieza" />

                    <asp:Label ID="lblFotoPrincipal" runat="server"
                        CssClass="inventory-gallery-caption"
                        Text='<%# Convert.ToBoolean(Eval("EsPrincipal")) ? "Fotografía principal" : "Fotografía adicional" %>' />

                    <asp:LinkButton ID="btnEstablecerPrincipal" runat="server"
                        Text="Establecer como principal"
                        CssClass="inventory-gallery-action inventory-gallery-action-primary"
                        CommandName="EstablecerPrincipal"
                        CommandArgument='<%# Eval("IdFoto") %>'
                        CausesValidation="false" />

                    <asp:LinkButton ID="btnEliminarFoto" runat="server"
                        Text="Eliminar fotografía"
                        CssClass="inventory-gallery-action inventory-gallery-action-danger"
                        CommandName="EliminarFoto"
                        CommandArgument='<%# Eval("IdFoto") %>'
                        CausesValidation="false"
                        OnClientClick="return confirm('¿Estás seguro de eliminar esta fotografía?');" />
                </div>

            </ItemTemplate>
        </asp:Repeater>

    </div>

</asp:Panel>
        <!-- TABLA -->
        <div class="inventory-panel">

            <h3>Listado de piezas</h3>

            <div class="inventory-table-wrap">

                <asp:GridView ID="gvInventario" runat="server"
                    AutoGenerateColumns="false"
                    CssClass="inventory-table"
                    GridLines="None"
                    DataKeyNames="IdInventario"
                    EmptyDataText="No se encontraron piezas."
                    OnRowCommand="gvInventario_RowCommand">

                    <Columns>

                        <asp:TemplateField HeaderText="Foto">
                            <ItemTemplate>
                                <asp:Image ID="imgPieza" runat="server"
                                    CssClass="inventory-photo"
                                    ImageUrl='<%# ResolveUrl(Convert.ToString(Eval("RutaFotoPrincipal"))) %>'
                                    Visible='<%# !string.IsNullOrEmpty(Convert.ToString(Eval("RutaFotoPrincipal"))) %>' />

                                <asp:Panel ID="pnlSinFoto" runat="server"
                                    CssClass="inventory-no-photo"
                                    Visible='<%# string.IsNullOrEmpty(Convert.ToString(Eval("RutaFotoPrincipal"))) %>'>
                                    Sin foto
                                </asp:Panel>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Nombre"
                            HeaderText="Pieza" />

                        <asp:BoundField DataField="NombreCategoria"
                            HeaderText="Categoría" />

                        <asp:TemplateField HeaderText="Vehículo">
                            <ItemTemplate>
                                <%# Eval("MarcaVehiculo") %>
                                <%# Eval("ModeloVehiculo") %>
                                (<%# Eval("AnioVehiculo") %>)
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Precio"
                            HeaderText="Precio"
                            DataFormatString="B/. {0:N2}" />

                        <asp:BoundField DataField="Cantidad"
                            HeaderText="Existencias" />

                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class='<%# Convert.ToBoolean(Eval("Estado")) ? "inventory-status inventory-active" : "inventory-status inventory-inactive" %>'>
                                    <%# Convert.ToBoolean(Eval("Estado")) ? "Activa" : "Inactiva" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>

                                <asp:LinkButton ID="btnEditar" runat="server"
                                    Text="Editar"
                                    CssClass="inventory-link"
                                    CommandName="Editar"
                                    CommandArgument='<%# Container.DataItemIndex %>'
                                    CausesValidation="false" />

                                <asp:LinkButton ID="btnEstado" runat="server"
                                    Text='<%# Convert.ToBoolean(Eval("Estado")) ? "Desactivar" : "Activar" %>'
                                    CssClass="inventory-link inventory-link-danger"
                                    CommandName="CambiarEstado"
                                    CommandArgument='<%# Container.DataItemIndex %>'
                                    CausesValidation="false"
                                    OnClientClick="return confirm('¿Desea cambiar el estado de esta pieza?');" />
                                <asp:LinkButton ID="btnVerDetalle" runat="server"
                                 Text="Ver detalle"
                                 CssClass="inventory-link"
                                 CommandName="VerDetalle"
                                 CommandArgument='<%# Container.DataItemIndex %>'
                                 CausesValidation="false" />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>
        </div>

    </div>

</asp:Content>
