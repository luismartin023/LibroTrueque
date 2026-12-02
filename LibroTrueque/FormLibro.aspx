<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="FormLibro.aspx.cs" Inherits="LibroTrueque.FormLibro" Title="Libro" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div>
            <h2><asp:Label ID="lblTituloPagina" runat="server" Text="Agregar libro" /></h2>
            <asp:HiddenField ID="hidId" runat="server" />
            <div class="mb-3">
                <label>T&iacute;tulo del libro</label>
                <asp:TextBox ID="txtTitulo" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitulo"
                    ErrorMessage="El t&iacute;tulo es obligatorio" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="mb-3">
                <label>Autor o editorial</label>
                <asp:TextBox ID="txtAutor" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAutor"
                    ErrorMessage="El autor es obligatorio" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="mb-3">
                <label>Grado</label>
                <asp:DropDownList ID="ddlGrado" runat="server" CssClass="form-select" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlGrado"
                    ErrorMessage="Elige el grado" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="mb-3">
                <label>Estado del libro</label>
                <asp:DropDownList ID="ddlCondicion" runat="server" CssClass="form-select">
                    <asp:ListItem Value="">— elegir —</asp:ListItem>
                    <asp:ListItem>nuevo</asp:ListItem>
                    <asp:ListItem>bueno</asp:ListItem>
                    <asp:ListItem>usado</asp:ListItem>
                </asp:DropDownList>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlCondicion"
                    ErrorMessage="Elige el estado" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="mb-3">
                <label>&iquest;Lo tienes o lo buscas?</label>
                <asp:DropDownList ID="ddlTipo" runat="server" CssClass="form-select">
                    <asp:ListItem Value="0">Lo tengo</asp:ListItem>
                    <asp:ListItem Value="1">Lo busco</asp:ListItem>
                </asp:DropDownList>
            </div>
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar"
                CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
            <a href="MisLibros.aspx" class="btn btn-outline-secondary">Cancelar</a>
    </div>
</asp:Content>
