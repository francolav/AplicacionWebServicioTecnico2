<%@ Page Title="Crear Usuario" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="CrearUsuario.aspx.cs" Inherits="ServicioTecnico.CrearUsuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-title {
            font-weight: 800;
            letter-spacing: -0.5px;
            color: #0f172a;
        }

        .page-subtitle {
            color: #64748b;
            font-size: 14px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mb-4">
        <h2 class="page-title mb-1">Crear Usuario</h2>
        <p class="page-subtitle mb-0">Asignale acceso al sistema a un empleado existente.</p>
    </div>

    <asp:Panel ID="pnlPrimerAdmin" runat="server" Visible="false" CssClass="alert alert-warning d-flex align-items-center gap-2">
        <i class="bi bi-exclamation-triangle-fill"></i>
        <span><b>Primer usuario del sistema.</b> Creá el administrador principal. Después solo Administración podrá crear usuarios.</span>
    </asp:Panel>

    <div class="card" style="max-width: 600px;">
        <div class="card-header">
            <span><i class="bi bi-person-lock me-2"></i>Nuevo acceso</span>
        </div>
        <div class="card-body">
            <label class="form-label fw-semibold">Empleado *</label>
            <asp:DropDownList ID="ddlEmpleado" runat="server" CssClass="form-select mb-3" DataTextField="NombreCompleto" DataValueField="Legajo" />
            <small class="text-muted d-block mb-3">Solo aparecen empleados sin usuario. Si no aparece nadie, primero dalo de alta en Empleados.</small>

            <label class="form-label fw-semibold">Nombre de Usuario *</label>
            <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control mb-3" placeholder="Ej: admin, m.perez" />

            <div class="row g-3">
                <div class="col-md-6">
                    <label class="form-label fw-semibold">Contraseña *</label>
                    <asp:TextBox ID="txtContrasena" runat="server" CssClass="form-control" placeholder="Mínimo 4 caracteres" TextMode="Password" />
                </div>
                <div class="col-md-6">
                    <label class="form-label fw-semibold">Repetir Contraseña *</label>
                    <asp:TextBox ID="txtRepetir" runat="server" CssClass="form-control" placeholder="Repetila" TextMode="Password" />
                </div>
            </div>

            <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mt-3" style="font-size: 13px;"></asp:Label>
            <asp:Label ID="lblOk" runat="server" CssClass="text-success d-block mt-3 fw-semibold" style="font-size: 13px;"></asp:Label>

            <div class="d-flex gap-2 mt-4 pt-3 border-top">
                <asp:Button ID="btnCrear" runat="server" Text="Crear Usuario" CssClass="btn btn-warning fw-bold" OnClick="btnCrear_Click" />
                <a href="Empleados.aspx" class="btn btn-outline-secondary">Volver a Empleados</a>
                <a href="Login.aspx" class="btn btn-outline-secondary">Ir al Login</a>
            </div>
        </div>
    </div>
</asp:Content>
