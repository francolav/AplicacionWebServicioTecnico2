<%@ Page Title="Clientes" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Clientes.aspx.cs" Inherits="ServicioTecnico.Clientes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-title{ font-weight:800; letter-spacing:-0.5px; color:#0f172a; }
        .page-subtitle{ color:#64748b; font-size:14px; }
        .section-title{ font-size:13px; font-weight:700; text-transform:uppercase; letter-spacing:.7px; color:#64748b; margin-bottom:14px; display:flex; align-items:center; gap:8px; }
        .section-title::after{ content:""; flex:1; height:1px; background:#e2e8f0; }
        .cliente-avatar{ width:36px; height:36px; border-radius:50%; background:#fef3c7; color:#92400e; font-weight:800; font-size:13px; display:flex; align-items:center; justify-content:center; flex-shrink:0; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%-- HEADER --%>
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-3 mb-4">
        <div>
            <h2 class="page-title mb-1">Clientes</h2>
            <p class="page-subtitle mb-0">Alta, búsqueda de historial y listado de clientes del taller.</p>
        </div>
        <a href="AltaEquipo.aspx" class="btn btn-warning"><i class="bi bi-plus-lg me-1"></i>Recepcionar Equipo</a>
    </div>

    <%-- ALTA DE CLIENTE --%>
    <div class="card mb-4">
        <div class="card-header">
            <span><i class="bi bi-person-plus me-2"></i>Alta de Cliente</span>
            <span class="badge bg-light text-dark border" style="font-weight:600;">Nuevo Cliente</span>
        </div>
        <div class="card-body">
            <p class="section-title"><i class="bi bi-person"></i>Datos Personales</p>
            <div class="row g-3">
                <div class="col-12 col-md-3">
                    <label class="form-label">CUIT *</label>
                    <asp:TextBox ID="txtCuit" runat="server" CssClass="form-control" placeholder="20-12345678-9" />
                </div>
                <div class="col-12 col-md-3">
                    <label class="form-label">Apellido *</label>
                    <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control" placeholder="Ej: González" />
                </div>
                <div class="col-12 col-md-3">
                    <label class="form-label">Nombre *</label>
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" placeholder="Ej: Juan" />
                </div>
                <div class="col-12 col-md-3">
                    <label class="form-label">Tipo Cliente</label>
                    <asp:DropDownList ID="ddlTipoCliente" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Cliente" Value="1" />
                        <asp:ListItem Text="Cliente Recurrente" Value="2" />
                        <asp:ListItem Text="Cliente Vip" Value="3" />
                    </asp:DropDownList>
                </div>
            </div>

            <p class="section-title mt-4"><i class="bi bi-telephone"></i>Contacto</p>
            <div class="row g-3">
                <div class="col-12 col-md-4">
                    <label class="form-label">Teléfono</label>
                    <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" placeholder="Ej: 11 1234-5678" TextMode="Phone" />
                </div>
                <div class="col-12 col-md-4">
                    <label class="form-label">Dirección</label>
                    <asp:TextBox ID="txtDireccion" runat="server" CssClass="form-control" placeholder="Calle y número" />
                </div>
                <div class="col-12 col-md-4">
                    <label class="form-label">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="cliente@mail.com" TextMode="Email" />
                </div>
            </div>

            <div class="d-flex align-items-center gap-3 mt-4 pt-3 border-top flex-wrap">
                <asp:Button ID="btnGuardarCliente" runat="server" Text="Guardar Cliente" CssClass="btn btn-warning" OnClick="btnGuardarCliente_Click" />
                <asp:Label ID="lblMensaje" runat="server" CssClass="text-success fw-semibold mb-0" style="font-size:14px;"></asp:Label>
            </div>
        </div>
    </div>

    <%-- BUSCAR HISTORIAL --%>
    <div class="card mb-4">
        <div class="card-header">
            <span><i class="bi bi-search me-2"></i>Buscar Historial por Cliente</span>
            <span class="text-muted" style="font-size:12.5px;">Reparaciones anteriores</span>
        </div>
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-12 col-md-6">
                    <label class="form-label">Buscar por Nro Cliente</label>
                    <asp:TextBox ID="txtBuscarHistorial" runat="server" CssClass="form-control" placeholder="Ej: 12" TextMode="Number" />
                </div>
                <div class="col-12 col-md-6">
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-primary flex-fill" OnClick="btnBuscar_Click" />
                        <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-outline-secondary" OnClick="btnLimpiar_Click" />
                    </div>
                </div>
            </div>

            <asp:Label runat="server" ID="lbBusqueda" CssClass="d-block mt-3 fw-semibold" style="font-size:14px;" Text=""></asp:Label>

            <div class="table-responsive mt-3">
                <asp:GridView ID="gvBusqueda" runat="server" CssClass="table table-hover align-middle mb-0" AutoGenerateColumns="False" GridLines="None" ShowHeaderWhenEmpty="true">
                    <Columns>
                        <asp:TemplateField HeaderText="N° Orden">
                            <ItemTemplate><span class="fw-bold">#<%# Eval("NroOrden") %></span></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Cuit" HeaderText="CUIT" />
                        <asp:BoundField DataField="Cliente" HeaderText="Cliente" />
                        <asp:BoundField DataField="TipoEquipo" HeaderText="Tipo Equipo" />
                        <asp:BoundField DataField="Marca" HeaderText="Marca" />
                        <asp:BoundField DataField="Equipo" HeaderText="Equipo" />
                        <asp:BoundField DataField="Tecnico" HeaderText="Técnico" />
                        <asp:BoundField DataField="FechaIngreso" HeaderText="Fecha Ingreso" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="FechaEntrega" HeaderText="Fecha Entrega" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class="estado <%# ClaseEstado(Eval("Estado")) %>"><%# Eval("Estado") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="text-center py-4">
                            <div style="font-size:30px; color:#cbd5e1;"><i class="bi bi-search"></i></div>
                            <p class="text-muted small mb-0 mt-2">Ingresá un Nro de Cliente y presioná Buscar para ver su historial.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>

    <%-- LISTA DE CLIENTES --%>
    <div class="card">
        <div class="card-header">
            <span><i class="bi bi-people me-2"></i>Lista de Clientes</span>
            <span class="badge bg-light text-dark border" style="font-weight:600;">Todos los clientes</span>
        </div>
        <div class="card-body p-0">
            <div class="table-responsive">
                <asp:GridView ID="gvClientes" runat="server" CssClass="table table-hover align-middle mb-0" AutoGenerateColumns="False" GridLines="None" ShowHeaderWhenEmpty="true">
                    <Columns>
                        <asp:TemplateField HeaderText="Nro Cliente">
                            <ItemTemplate><span class="badge bg-light text-dark border">#<%# Eval("Id") %></span></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Cuit" HeaderText="CUIT" />
                        <asp:TemplateField HeaderText="Cliente">
                            <ItemTemplate>
                                <div class="d-flex align-items-center gap-2">
                                    <div class="cliente-avatar"><%# Eval("Apellido").ToString().Substring(0,1).ToUpper() %></div>
                                    <span class="fw-semibold"><%# Eval("Apellido") %>, <%# Eval("Nombre") %></span>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="text-center py-5">
                            <div style="font-size:38px; color:#cbd5e1;"><i class="bi bi-people"></i></div>
                            <p class="fw-semibold mt-2 mb-1">Sin clientes todavía</p>
                            <p class="text-muted small mb-0">Dá de alta el primer cliente con el formulario de arriba.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>

</asp:Content>