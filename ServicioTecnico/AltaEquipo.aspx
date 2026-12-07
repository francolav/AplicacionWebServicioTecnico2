<%@ Page Title="Recepción de Equipo" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="AltaEquipo.aspx.cs" Inherits="ServicioTecnico.AltaEquipo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-title{ font-weight:800; letter-spacing:-0.5px; color:#0f172a; }
        .page-subtitle{ color:#64748b; font-size:14px; }
        .section-title{ font-size:13px; font-weight:700; text-transform:uppercase; letter-spacing:.7px; color:#64748b; margin-bottom:14px; display:flex; align-items:center; gap:8px; }
        .section-title::after{ content:""; flex:1; height:1px; background:#e2e8f0; }
        .step{ display:flex; align-items:center; gap:8px; font-size:12.5px; font-weight:600; color:#64748b; }
        .step span{ width:22px; height:22px; border-radius:50%; background:#0f172a; color:#fbbf24; display:flex; align-items:center; justify-content:center; font-size:11px; font-weight:800; }
        .step.active{ color:#0f172a; }
        .hint{ font-size:12px; color:#94a3b8; margin-top:5px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <%-- HEADER --%>
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-3 mb-4">
        <div>
            <h2 class="page-title mb-1">Recepción de Equipo</h2>
            <p class="page-subtitle mb-0">Ingresá el equipo, asigná técnico y registrá la falla para abrir la orden.</p>
        </div>
        <div class="d-flex gap-2">
            <span class="step active"><span>1</span>Recepción</span>
            <span class="step"><span>2</span>Reparación</span>
            <span class="step"><span>3</span>Entrega y Cobro</span>
        </div>
    </div>

    <%-- FORMULARIO --%>
    <div class="card mb-4">
        <div class="card-header">
            <span><i class="bi bi-laptop me-2"></i>Nuevo Ingreso</span>
            <span class="badge bg-light text-dark border" style="font-weight:600;">Alta de Equipo</span>
        </div>
        <div class="card-body">
            <asp:UpdatePanel runat="server">
                <ContentTemplate>
                    <p class="section-title"><i class="bi bi-person"></i>Cliente y Equipo</p>

                    <div class="row g-3 mb-4">
                        <div class="col-12 col-md-6">
                            <label class="form-label">Cliente *</label>
                            <asp:DropDownList ID="ddlCliente" runat="server" CssClass="form-select" OnSelectedIndexChanged="ddlCliente_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                            <div class="hint">Seleccioná el cliente para ver sus equipos.</div>
                        </div>
                        <div class="col-12 col-md-6">
                            <label class="form-label">Equipos del Cliente</label>
                            <asp:DropDownList ID="ddlEquiposCliente" runat="server" CssClass="form-select" OnSelectedIndexChanged="ddlEquiposCliente_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                            <div class="hint">Si ya tiene equipos registrados, se autocompletan los datos.</div>
                        </div>
                    </div>

                    <p class="section-title"><i class="bi bi-pc-display"></i>Datos del Equipo</p>

                    <div class="row g-3 mb-4">
                        <div class="col-12 col-md-4">
                            <label class="form-label">Tipo *</label>
                            <asp:DropDownList ID="ddlTipo" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-12 col-md-4">
                            <label class="form-label">Marca *</label>
                            <asp:TextBox ID="txtMarca" runat="server" CssClass="form-control" placeholder="Ej: HP, Lenovo, Samsung" />
                        </div>
                        <div class="col-12 col-md-4">
                            <label class="form-label">Modelo</label>
                            <asp:TextBox ID="txtModelo" runat="server" CssClass="form-control" placeholder="Ej: Pavilion 15, Galaxy A54" />
                        </div>
                    </div>

                    <p class="section-title"><i class="bi bi-person-badge"></i>Asignación</p>

                    <div class="row g-3">
                        <div class="col-12 col-md-6">
                            <label class="form-label">Técnico Asignado *</label>
                            <asp:DropDownList ID="ddlTecnico" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>

            <p class="section-title mt-4"><i class="bi bi-exclamation-triangle"></i>Diagnóstico Inicial</p>

            <div class="row g-3">
                <div class="col-12 col-md-8">
                    <label class="form-label">Falla al ingresar *</label>
                    <asp:TextBox ID="txtFalla" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" placeholder="Describí lo que reporta el cliente: no enciende, pantalla rota, batería hinchada, etc." />
                </div>
                <div class="col-12 col-md-4">
                    <label class="form-label">Importe Estimado</label>
                    <div class="input-group">
                        <span class="input-group-text" style="border-radius:10px 0 0 10px;">$</span>
                        <asp:TextBox ID="txtImporte" runat="server" CssClass="form-control" placeholder="0.00" TextMode="Number" />
                    </div>
                    <div class="hint">Podés dejarlo en 0 y definirlo luego en Reparaciones.</div>
                </div>
            </div>

            <div class="d-flex gap-2 mt-4 pt-3 border-top flex-wrap">
                <asp:Button ID="btnGuardar" runat="server" Text="Dar de Alta Equipo" CssClass="btn btn-warning" OnClick="btnGuardar_Click" />
                <a href="Reparaciones.aspx" class="btn btn-outline-secondary">Ver Reparaciones</a>
                <a href="Default.aspx" class="btn btn-outline-secondary">Volver al Panel</a>
            </div>
        </div>
    </div>

    <%-- EQUIPOS RECIBIDOS --%>
    <div class="card">
        <div class="card-header">
            <span><i class="bi bi-inbox me-2"></i>Equipos Recibidos</span>
            <span class="text-muted" style="font-size:12.5px;">Últimos ingresos del taller</span>
        </div>
        <div class="card-body p-0">
            <div class="table-responsive">
                <asp:GridView ID="gvEquipos" runat="server" CssClass="table table-hover align-middle mb-0" AutoGenerateColumns="False" GridLines="None" ShowHeaderWhenEmpty="true">
                    <Columns>
                        <asp:BoundField DataField="FechaIngreso" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:TemplateField HeaderText="Cliente">
                            <ItemTemplate>
                                <span class="fw-semibold"><%# Eval("NombreCliente") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="nombreTipo" HeaderText="Tipo" />
                        <asp:BoundField DataField="Marca" HeaderText="Marca" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class="text-muted" style="font-size:13.5px;"><%# Eval("estado") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                    <EmptyDataTemplate>
                        <div class="text-center py-5">
                            <div style="font-size:38px; color:#cbd5e1;"><i class="bi bi-inbox"></i></div>
                            <p class="fw-semibold mt-2 mb-1">Todavía no hay equipos recibidos</p>
                            <p class="text-muted small mb-0">Completá el formulario de arriba para ingresar el primero.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>

</asp:Content>