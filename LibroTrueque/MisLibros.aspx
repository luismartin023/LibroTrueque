<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="MisLibros.aspx.cs" Inherits="LibroTrueque.MisLibros" Title="Mis libros" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Mis libros <a href="FormLibro.aspx" class="btn btn-primary btn-sm">+ Agregar libro</a></h2>
    <asp:Label ID="lblVacio" runat="server" CssClass="text-muted" Visible="false"
        Text="Todav&iacute;a no has subido libros." />
    <asp:GridView ID="gridMios" runat="server" AutoGenerateColumns="false"
        DataKeyNames="Id" OnRowCommand="gridMios_RowCommand">
        <Columns>
            <asp:BoundField DataField="Titulo" HeaderText="T&iacute;tulo" />
            <asp:BoundField DataField="Autor" HeaderText="Autor" />
            <asp:BoundField DataField="Grado" HeaderText="Grado" />
            <asp:BoundField DataField="Condicion" HeaderText="Estado" />
            <asp:TemplateField HeaderText="">
                <ItemTemplate><%# (bool)Eval("Buscado") ? "Lo busco" : "Lo tengo" %></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Disponible">
                <ItemTemplate><%# (bool)Eval("Buscado") ? "-" : ((bool)Eval("Disponible") ? "S&iacute;" : "Intercambiado") %></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <ItemTemplate>
                    <a href='<%# "FormLibro.aspx?id=" + Eval("Id") %>' class="btn btn-sm btn-outline-primary">Editar</a>
                    <asp:Button ID="btnBorrar" runat="server" Text="Eliminar"
                        CssClass="btn btn-sm btn-outline-danger" CommandName="Borrar"
                        CommandArgument='<%# Eval("Id") %>'
                        OnClientClick="return confirm('&iquest;Eliminar este libro?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
