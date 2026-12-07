<%@ Page Title="Mis Reparaciones" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="MisReparaciones.aspx.cs" Inherits="ServicioTecnico.MisReparaciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .stat-card {
            border-radius: 14px;
            padding: 16px;
            background: #fff;
            border: 1px solid #e2e8f0;
        }

        .stat-num {
            font-size: 26px;
            font-weight: 800;
            line-height: 1;
        }

        .stat-label {
            font-size: 12px;
            color: #64748b;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: .5px;
        }

        .detalle-cell {
            max-width: 280px;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
        }

        .tabla-reparaciones {
            font-size: 2px;
            font-size-adjust: 0.5;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-3 mb-4">
        <div>
            <h2 class="fw-bold mb-1" style="letter-spacing: -0.5px;">Mis Reparaciones</h2>
            <p class="text-muted mb-0" style="font-size: 14px;">
                <asp:Label ID="lblSubtitulo" runat="server"></asp:Label>
            </p>
        </div>
        <a href="Reparaciones.aspx" class="btn btn-primary"><i class="bi bi-list-ul me-1"></i>Ver Todas</a>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-6 col-md-3">
            <div class="stat-card">
                <div class="stat-num">
                    <asp:Label ID="lblTotal" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stat-label mt-1">Total</div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="stat-card">
                <div class="stat-num text-primary">
                    <asp:Label ID="lblPendientes" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stat-label mt-1">Pendientes</div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="stat-card">
                <div class="stat-num" style="color: #92400e;">
                    <asp:Label ID="lblEnReparacion" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stat-label mt-1">En Reparación</div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="stat-card">
                <div class="stat-num text-success">
                    <asp:Label ID="lblListas" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stat-label mt-1">Listas / Entregadas</div>
            </div>
        </div>
    </div>

    <div class="card mb-4">
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-md-5">
                    <label class="form-label">Buscar</label>
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Equipo, marca, detalle, técnico..." />
                </div>
                <div class="col-md-4">
                    <label class="form-label">Estado</label>
                    <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Todos los estados" Value="" />
                        <asp:ListItem Text="Pendiente" Value="1" />
                        <asp:ListItem Text="En reparacion" Value="2" />
                        <asp:ListItem Text="Listo para retirar" Value="3" />
                        <asp:ListItem Text="Entregado" Value="4" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-warning w-100 fw-bold" OnClick="btnFiltrar_Click" />
                </div>
            </div>
            <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mt-2" Style="font-size: 13px;"></asp:Label>
        </div>
    </div>

    <div class="card">
        <div class="card-header">
            <span><i class="bi bi-tools me-2"></i>Reparaciones asignadas</span>
            <span class="badge bg-light text-dark">
                <asp:Label ID="lblCantidad" runat="server"></asp:Label>
            </span>
        </div>
        <div >
            <asp:GridView ID="gvReparaciones" runat="server" AutoGenerateColumns="false" CssClass="table tabla-reparaciones " GridLines="None"
                DataKeyNames="Id" EmptyDataText="No hay reparaciones con esos filtros." AllowPaging="true" PageSize="5" 
                Onpageindexchanging="gvReparaciones_PageIndexChanging">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="#" />
                    <asp:TemplateField HeaderText="Tipo">
                        <ItemTemplate>
                            <asp:Label ID="lblTipo" runat="server" Text='<%# Eval("equipo.TipoDescripcion") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="EquipoInfo" HeaderText="Equipo" />
                    <asp:BoundField DataField="FechaIngreso" HeaderText="Fecha Ingreso" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="FechaEntrega" HeaderText="Fecha Entrega" DataFormatString="{0:dd/MM/yyyy}" NullDisplayText="No entregado" />
                    <asp:BoundField DataField="EmpleadoNombre" HeaderText="Técnico" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    <asp:TemplateField HeaderText="Detalle">
                        <ItemTemplate>
                            <div  title='<%# Eval("DetalleReparacion") %>'><%# Eval("DetalleReparacion") %></div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones" >
                        <ItemTemplate>
                            <asp:DropDownList ID="ddlCambiarEstado" runat="server" CssClass="form-select form-select-sm" Style="width: 160px; 
                                                font-size: 1em; align-content: center;" AutoPostBack="true" 
                                                OnSelectedIndexChanged="ddlCambiarEstado_SelectedIndexChanged">
                                <asp:ListItem Text="Cambiar estado..." Value="" />
                                <asp:ListItem Text="En Reparación" Value="2" />
                                <asp:ListItem Text="Listo para retirar" Value="3" />
                                <asp:ListItem Text="Entregado" Value="4" />
                            </asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
