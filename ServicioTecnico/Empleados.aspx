<%@ Page Title="Empleados" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Empleados.aspx.cs" Inherits="ServicioTecnico.Empleados" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-title{ font-weight:800; letter-spacing:-0.5px; color:#0f172a; }
        .page-subtitle{ color:#64748b; font-size:14px; }
        .section-title{ font-size:13px; font-weight:700; text-transform:uppercase; letter-spacing:.7px; color:#64748b; margin-bottom:14px; display:flex; align-items:center; gap:8px; }
        .section-title::after{ content:""; flex:1; height:1px; background:#e2e8f0; }
        .emp-avatar{ width:38px; height:38px; border-radius:50%; background:#0f172a; color:#fbbf24; font-weight:800; font-size:13px; display:flex; align-items:center; justify-content:center; flex-shrink:0; }
        .rol-badge{ display:inline-flex; align-items:center; gap:6px; padding:5px 10px; border-radius:99px; font-size:12px; font-weight:700; }
        .rol-recepcionista{ background:#dbeafe; color:#1e40af; }
        .rol-tecnico{ background:#d1fae5; color:#065f46; }
        .rol-administracion{ background:#fef3c7; color:#92400e; }
        .rol-otro{ background:#f1f5f9; color:#475569; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-3 mb-4">
        <div>
            <h2 class="page-title mb-1">Empleados</h2>
            <p class="page-subtitle mb-0">Equipo del taller. Alta, rol y listado.</p>
        </div>
        <a href="Reparaciones.aspx" class="btn btn-warning"><i class="bi bi-wrench-adjustable me-1"></i>Ver Reparaciones</a>
    </div>

    <%-- ALTA --%>
    <div class="card mb-4">
        <div class="card-header">
            <span><i class="bi bi-person-badge me-2"></i>Alta de Empleado</span>
            <span class="badge bg-light text-dark border" style="font-weight:600;">Nuevo Empleado</span>
        </div>
        <div class="card-body">
            <p class="section-title"><i class="bi bi-person"></i>Datos del Empleado</p>
            <div class="row g-3">
                <div class="col-12 col-md-4">
                    <label class="form-label">Nombre *</label>
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" placeholder="Ej: Martín" />
                </div>
                <div class="col-12 col-md-4">
                    <label class="form-label">Apellido *</label>
                    <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control" placeholder="Ej: Pérez" />
                </div>
                <div class="col-12 col-md-4">
                    <label class="form-label">Rol *</label>
                    <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Recepcionista" Value="RECEPCIONISTA" />
                        <asp:ListItem Text="Técnico" Value="TECNICO" Selected="True" />
                        <asp:ListItem Text="Administración" Value="ADMINISTRACION" />
                    </asp:DropDownList>
                </div>
            </div>
            <div class="d-flex gap-2 mt-4 pt-3 border-top flex-wrap">
                <asp:Button ID="btnGuardarEmpleado" runat="server" Text="Guardar Empleado" CssClass="btn btn-warning" OnClick="btnGuardarEmpleado_Click" />
                <a href="Default.aspx" class="btn btn-outline-secondary">Volver al Panel</a>
            </div>
        </div>
    </div>

    <%-- LISTA --%>
    <div class="card">
        <div class="card-header">
            <span><i class="bi bi-people me-2"></i>Equipo</span>
            <span class="badge bg-light text-dark border" style="font-weight:600;">Empleados activos</span>
        </div>
        <div class="card-body p-0">
            <div class="table-responsive">
                <asp:GridView ID="gvEmpleados" runat="server" CssClass="table table-hover align-middle mb-0" AutoGenerateColumns="False" GridLines="None" ShowHeaderWhenEmpty="true">
                    <Columns>
                        <asp:TemplateField HeaderText="Empleado">
                            <ItemTemplate>
                                <div class="d-flex align-items-center gap-2">
                                    <div class="emp-avatar"><%# Inicial(Eval("Apellido")) %></div>
                                    <div>
                                        <div class="fw-semibold" style="line-height:1.2;"><%# Eval("NombreCompleto") %></div>
                                        <small class="text-muted">Legajo: <%# Eval("Legajo") %></small>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Rol">
                            <ItemTemplate>
                                <span class="rol-badge <%# ClaseRol(Eval("Rol")) %>"><%# Eval("Rol") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Legajo" HeaderText="Legajo" />
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="text-center py-5">
                            <div style="font-size:38px; color:#cbd5e1;"><i class="bi bi-person-badge"></i></div>
                            <p class="fw-semibold mt-2 mb-1">Sin empleados todavía</p>
                            <p class="text-muted small mb-0">Dá de alta el primer empleado con el formulario de arriba.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>