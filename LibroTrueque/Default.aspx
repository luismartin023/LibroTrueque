<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Default.aspx.cs" Inherits="LibroTrueque._Default" Title="Catalogo" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Cat&aacute;logo de libros</h2>
    <div>
            <div class="input-group">
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control"
                    placeholder="Buscar por t&iacute;tulo, autor o grado" />
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar"
                    CssClass="btn btn-outline-primary" OnClick="btnBuscar_Click" />
            </div>
        </div>
    </div>
    <asp:Label ID="lblVacio" runat="server" CssClass="text-muted" Visible="false"
        Text="No hay libros que coincidan con la b&uacute;squeda." />
    <asp:GridView ID="gridLibros" runat="server" AutoGenerateColumns="false"
        OnRowDataBound="gridLibros_RowDataBound">
        <Columns>
            <asp:BoundField DataField="Titulo" HeaderText="T&iacute;tulo" />
            <asp:BoundField DataField="Autor" HeaderText="Autor" />
            <asp:BoundField DataField="Grado" HeaderText="Grado" />
            <asp:BoundField DataField="Condicion" HeaderText="Estado" />
            <asp:BoundField DataField="NombreDueno" HeaderText="De" />
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:HyperLink ID="lnkProponer" runat="server" CssClass="btn btn-sm btn-success"
                        NavigateUrl='<%# "Proponer.aspx?ajeno=" + Eval("Id") %>'
                        Text="Proponer intercambio" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
