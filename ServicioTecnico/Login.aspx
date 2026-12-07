<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ServicioTecnico.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Login - Servicio Técnico</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <style>
        body{ background:#0f172a; min-height:100vh; display:flex; align-items:center; justify-content:center; font-family:'Segoe UI', sans-serif; }
        .login-card{ background:#fff; border-radius:16px; padding:32px; width:100%; max-width:400px; box-shadow:0 20px 40px rgba(0,0,0,.35); }
        .logo{ width:56px; height:56px; background:#fbbf24; border-radius:12px; display:flex; align-items:center; justify-content:center; font-size:28px; color:#0f172a; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-card">
            <div class="d-flex align-items-center gap-3 mb-4">
                <div class="logo"><i class="bi bi-wrench-adjustable"></i></div>
                <div>
                    <h4 class="fw-bold mb-0">Servicio Técnico</h4>
                    <small class="text-muted">Ingresá para continuar</small>
                </div>
            </div>

            <label class="form-label fw-semibold">Usuario</label>
            <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control mb-3" placeholder="Ej: admin" />

            <label class="form-label fw-semibold">Contraseña</label>
            <asp:TextBox ID="txtContrasena" runat="server" CssClass="form-control mb-2" placeholder="••••••••" TextMode="Password" />

            <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mb-2" style="font-size:13px;"></asp:Label>

            <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn btn-warning w-100 fw-bold py-2" OnClick="btnIngresar_Click" />

            <p class="text-muted text-center mt-3 mb-0" style="font-size:12px;">Si no tenés usuario, pedile a Administración que te cree uno.</p>
        </div>
    </form>
</body>
</html>
