<%@ Page Title="Agregar Detalle" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="AgregarDetalle.aspx.cs" Inherits="ServicioTecnico.AgregarDetalle" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Agregar Detalle de Reparación</h2>
    <hr />

    <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false"></asp:Label>
    <asp:Label ID="lblExito" runat="server" ForeColor="Green" Visible="false"></asp:Label>

    <div class="form-group">
        <label>ID Reparación:</label>
        <asp:TextBox ID="txtId" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
    </div>
    <br />

    <div class="form-group">
        <label>Estado Actual:</label>
        <asp:TextBox ID="txtEstadoActual" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
    </div>
    <br />

    <div class="form-group">
        <label>Nuevo Estado:</label>
        <asp:TextBox ID="txtNuevoEstado" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
    </div>
    <br />

    <div class="form-group">
        <label>Detalle a Agregar: *</label>
        <asp:TextBox ID="txtDetalle" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Ej: Se cambió placa madre, se limpió ventilador..."></asp:TextBox>

    </div>
    <br />

    <div class="form-group">
        <label>Importe: *</label>
        <asp:TextBox ID="txtImporte" runat="server" CssClass="form-control" TextMode="Number" step="0.01" placeholder="0.00"></asp:TextBox>
    </div>
    <br />

    <asp:Button ID="btnGuardar" runat="server" Text="Guardar Cambios" CssClass="btn btn-success" OnClick="btnGuardar_Click" />
    &nbsp;
    <asp:Button ID="btnVolver" runat="server" Text="Volver" CssClass="btn btn-secondary" OnClick="btnVolver_Click" CausesValidation="false" />

</asp:Content>