<%@ Page Title="Panel Principal" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ServicioTecnico.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .stat-card{ background:#fff; border:1px solid #e2e8f0; border-radius:16px; padding:20px; height:100%; display:flex; align-items:flex-start; justify-content:space-between; transition:.2s; }
        .stat-card:hover{ transform:translateY(-2px); box-shadow:0 8px 24px rgba(15,23,42,.08); }
        .stat-card .label{ font-size:12.5px; font-weight:700; text-transform:uppercase; letter-spacing:.7px; color:#64748b; margin:0; }
        .stat-card .value{ font-size:32px; font-weight:800; letter-spacing:-1px; color:#0f172a; line-height:1.1; margin:4px 0 0 0; }
        .stat-card .sub{ font-size:12.5px; color:#94a3b8; margin:4px 0 0 0; }
        .stat-icon{ width:46px; height:46px; border-radius:12px; display:flex; align-items:center; justify-content:center; font-size:20px; flex-shrink:0; }
        .icon-amber{ background:#fef3c7; color:#d97706; }
        .icon-blue{ background:#dbeafe; color:#2563eb; }
        .icon-green{ background:#d1fae5; color:#059669; }
        .icon-dark{ background:#0f172a; color:#fbbf24; }
        .page-title{ font-weight:800; letter-spacing:-0.5px; color:#0f172a; }
        .page-subtitle{ color:#64748b; font-size:14px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-start flex-wrap gap-3 mb-4">
        <div>
            <h2 class="page-title mb-1">Panel Principal</h2>
            <p class="page-subtitle mb-0">Resumen del taller en tiempo real. Equipos, estados y pendientes.</p>
        </div>
        <a href="AltaEquipo.aspx" class="btn btn-warning"><i class="bi bi-plus-lg me-1"></i>Recepcionar Equipo</a>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-12 col-sm-6 col-lg-3">
            <div class="stat-card">
                <div>
                    <p class="label">Pendientes</p>
                    <p class="value"><asp:Label ID="lblPendientes" runat="server" Text="0"></asp:Label></p>
                    <p class="sub">Esperando diagnóstico</p>
                </div>
                <div class="stat-icon icon-amber"><i class="bi bi-inbox"></i></div>
            </div>
        </div>
        <div class="col-12 col-sm-6 col-lg-3">
            <div class="stat-card">
                <div>
                    <p class="label">En Proceso</p>
                    <p class="value"><asp:Label ID="lblEnProceso" runat="server" Text="0"></asp:Label></p>
                    <p class="sub">En taller ahora</p>
                </div>
                <div class="stat-icon icon-blue"><i class="bi bi-wrench-adjustable"></i></div>
            </div>
        </div>
        <div class="col-12 col-sm-6 col-lg-3">
            <div class="stat-card">
                <div>
                    <p class="label">Para Retirar</p>
                    <p class="value"><asp:Label ID="lblRetiro" runat="server" Text="0"></asp:Label></p>
                    <p class="sub">Listos para entregar</p>
                </div>
                <div class="stat-icon icon-green"><i class="bi bi-check-circle"></i></div>
            </div>
        </div>
        <div class="col-12 col-sm-6 col-lg-3">
            <div class="stat-card">
                <div>
                    <p class="label">Total</p>
                    <p class="value"><asp:Label ID="lblTotal" runat="server" Text="0"></asp:Label></p>
                    <p class="sub">Reparaciones registradas</p>
                </div>
                <div class="stat-icon icon-dark"><i class="bi bi-laptop"></i></div>
            </div>
        </div>
    </div>



    <div class="card">
        <div class="card-header">
            <span><i class="bi bi-list-task me-2"></i>Equipos Pendientes de Reparación</span>
            <a href="Reparaciones.aspx" class="btn btn-outline-secondary btn-sm" style="padding:6px 12px !important;">Ver todas <i class="bi bi-arrow-right ms-1"></i></a>
        </div>
        <div class="card-body p-0">
            <div class="table-responsive">
                <asp:GridView ID="gvPendientes" runat="server" CssClass="table table-hover align-middle mb-0" AutoGenerateColumns="False" GridLines="None" ShowHeaderWhenEmpty="true">
                    <Columns>
                        <asp:BoundField DataField="FechaIngreso" HeaderText="Ingreso" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Apellido_nombre_Cliente" HeaderText="Cliente" />
                        <asp:BoundField DataField="Marca" HeaderText="Marca" />
                        <asp:BoundField DataField="Descripcion" HeaderText="Falla / Descripción" />
                        <asp:BoundField DataField="Tecnico" HeaderText="Técnico Asignado" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class="estado <%# ClaseEstado(Eval("estado")) %>"><%# Eval("estado") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="text-center py-5">
                            <div style="font-size:38px; color:#cbd5e1;"><i class="bi bi-inbox"></i></div>
                            <p class="fw-semibold mt-2 mb-1">Sin equipos pendientes</p>
                            <p class="text-muted small mb-3">Cuando ingrese un equipo nuevo, va a aparecer acá.</p>
                            <a href="AltaEquipo.aspx" class="btn btn-warning btn-sm">Recepcionar Equipo</a>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>

</asp:Content>