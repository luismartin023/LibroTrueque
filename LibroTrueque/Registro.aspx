<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Registro.aspx.cs" Inherits="LibroTrueque.Registro" Title="Registro" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div>
            <h2>Crear cuenta</h2>
            <div class="mb-3">
                <label>Nombre completo</label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre"
                    ErrorMessage="El nombre es obligatorio" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="mb-3">
                <label>Correo electr&oacute;nico</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail"
                    ErrorMessage="El correo es obligatorio" CssClass="text-danger" Display="Dynamic" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail"
                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    ErrorMessage="Correo inv&aacute;lido" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="mb-3">
                <label>Tel&eacute;fono</label>
                <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTelefono"
                    ErrorMessage="El tel&eacute;fono es obligatorio" CssClass="text-danger" Display="Dynamic" />
                <small class="text-muted">Solo se muestra a quien acepte un intercambio contigo.</small>
            </div>
            <div class="mb-3">
                <label>Contrase&ntilde;a</label>
                <asp:TextBox ID="txtPass" runat="server" TextMode="Password" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPass"
                    ErrorMessage="La contrase&ntilde;a es obligatoria" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="mb-3">
                <label>Repetir contrase&ntilde;a</label>
                <asp:TextBox ID="txtPass2" runat="server" TextMode="Password" CssClass="form-control" />
                <asp:CompareValidator runat="server" ControlToValidate="txtPass2" ControlToCompare="txtPass"
                    ErrorMessage="Las contrase&ntilde;as no coinciden" CssClass="text-danger" Display="Dynamic" />
            </div>
            <asp:Label ID="lblError" runat="server" CssClass="text-danger" />
            <br />
            <asp:Button ID="btnRegistrar" runat="server" Text="Registrarme"
                CssClass="btn btn-primary" OnClick="btnRegistrar_Click" />

</asp:Content>
