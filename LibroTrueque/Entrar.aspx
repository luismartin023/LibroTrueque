<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Entrar.aspx.cs" Inherits="LibroTrueque.Entrar" Title="Iniciar sesion" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div>
            <h2>Iniciar sesi&oacute;n</h2>
            <div class="mb-3">
                <label>Correo electr&oacute;nico</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail"
                    ErrorMessage="El correo es obligatorio" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="mb-3">
                <label>Contrase&ntilde;a</label>
                <asp:TextBox ID="txtPass" runat="server" TextMode="Password" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPass"
                    ErrorMessage="La contrase&ntilde;a es obligatoria" CssClass="text-danger" Display="Dynamic" />
            </div>
            <asp:Label ID="lblError" runat="server" CssClass="text-danger" />
            <br />
            <asp:Button ID="btnEntrar" runat="server" Text="Entrar"
                CssClass="btn btn-primary" OnClick="btnEntrar_Click" />
            <p class="mt-3">&iquest;No tienes cuenta? <a href="Registro.aspx">Reg&iacute;strate aqu&iacute;</a></p>

</asp:Content>
