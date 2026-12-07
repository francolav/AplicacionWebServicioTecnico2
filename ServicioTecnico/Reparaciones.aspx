<%@ Page Title="Gestión de Reparaciones" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Reparaciones.aspx.cs" Inherits="ServicioTecnico.Reparaciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-title{ font-weight:800; letter-spacing:-0.5px; color:#0f172a; }
        .page-subtitle{ color:#64748b; font-size:14px; }
        .num-badge{ display:inline-flex; align-items:center; justify-content:center; min-width:32px; height:28px; padding:0 9px; border-radius:99px; font-weight:700; font-size:13px; }
        .num-blue{ background:#dbeafe; color:#1e40af; }
        .num-green{ background:#d1fae5; color:#065f46; }
        .num-dark{ background:#0f172a; color:#fbbf24; }
        .orden{ font-weight:700; color:#0f172a; }
        .importe{ font-weight:700; color:#0f172a; white-space:nowrap; }
        .cliente-cell{ font-weight:600; color:#0f172a; }
        .cliente-cell small{ display:block; font-weight:400; color:#64748b; font-size:12px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <%-- HEADER --%>
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-3 mb-4">
        <div>
            <h2 class="page-title mb-1">Gestión de Reparaciones</h2>
            <p class="page-subtitle mb-0">Órdenes de trabajo, estados, entregas e importes. Rendimiento del equipo técnico.</p>
        </div>
        <a href="AltaEquipo.aspx" class="btn btn-warning"><i class="bi bi-plus-lg me-1"></i>Recepcionar Equipo</a>
    </div>

    <%-- RESUMEN DE REPARACIONES --%>
    <div class="card mb-4">
        <div class="card-header">
            <span><i class="bi bi-wrench-adjustable me-2"></i>Resumen de Reparaciones</span>
            <span class="badge bg-light text-dark border" style="font-weight:600;"><i class="bi bi-list-ul me-1"></i>Órdenes activas y finalizadas</span>
        </div>
        <div class="card-body p-0">
            <div class="table-responsive">
                <asp:GridView ID="gvReparaciones" runat="server"
                    CssClass="table table-hover align-middle mb-0"
                    AutoGenerateColumns="False"
                    GridLines="None"
                    ShowHeaderWhenEmpty="true">
                    <Columns>
                        <asp:TemplateField HeaderText="N° Orden">
                            <ItemTemplate>
                                <span class="orden">#<%# Eval("NroOrden") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cliente">
                            <ItemTemplate>
                                <div class="cliente-cell"><%# Eval("Cliente") %><small>CUIT: <%# Eval("CuitCliente") %></small></div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="TipoEquipo" HeaderText="Tipo" />
                        <asp:BoundField DataField="Marca" HeaderText="Marca" />
                        <asp:BoundField DataField="Equipo" HeaderText="Equipo" />
                        <asp:BoundField DataField="Tecnico" HeaderText="Técnico" />
                        <asp:BoundField DataField="FechaIngreso" HeaderText="Ingreso" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="FechaEntrega" HeaderText="Entrega" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class="estado <%# ClaseEstado(Eval("EstadoActual")) %>"><%# Eval("EstadoActual") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Importe">
                            <ItemTemplate>
                                <span class="importe"><%# Eval("ImporteTotal", "{0:C2}") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="text-center py-5">
                            <div style="font-size:38px; color:#cbd5e1;"><i class="bi bi-wrench-adjustable"></i></div>
                            <p class="fw-semibold mt-2 mb-1">Sin reparaciones registradas</p>
                            <p class="text-muted small mb-3">Creá la primera orden desde Recepcionar Equipo.</p>
                            <a href="AltaEquipo.aspx" class="btn btn-warning btn-sm">Nueva Reparación</a>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>

    <%-- RENDIMIENTO DE TECNICOS --%>
    <div class="card mb-4">
        <div class="card-header">
            <span><i class="bi bi-people me-2"></i>Rendimiento de Técnicos</span>
            <span class="text-muted" style="font-size:12.5px;">En curso vs finalizadas</span>
        </div>
        <div class="card-body p-0">
            <div class="table-responsive">
                <asp:GridView ID="gvRendimientoTecnicos" runat="server"
                    CssClass="table table-hover align-middle mb-0 text-center"
                    AutoGenerateColumns="False"
                    GridLines="None"
                    ShowHeaderWhenEmpty="true">
                    <Columns>
                        <asp:BoundField DataField="Legajo" HeaderText="Legajo" />
                        <asp:TemplateField HeaderText="Técnico">
                            <ItemTemplate>
                                <div class="d-flex align-items-center gap-2 justify-content-center">
                                    <div style="width:32px;height:32px;border-radius:50%;background:#0f172a;color:#fbbf24;font-weight:800;font-size:12px;display:flex;align-items:center;justify-content:center;"><%# Eval("Tecnico").ToString().Substring(0,1).ToUpper() %></div>
                                    <span class="fw-semibold"><%# Eval("Tecnico") %></span>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="En Curso">
                            <ItemTemplate>
                                <span class="num-badge num-blue"><%# Eval("ReparacionesEnCurso") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Finalizadas">
                            <ItemTemplate>
                                <span class="num-badge num-green"><%# Eval("ReparacionesFinalizadas") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total Asignadas">
                            <ItemTemplate>
                                <span class="num-badge num-dark"><%# Eval("TotalAsignadas") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="text-center py-4">
                            <p class="text-muted small mb-0">No hay técnicos registrados.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>

</asp:Content>