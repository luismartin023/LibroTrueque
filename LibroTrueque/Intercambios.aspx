<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Intercambios.aspx.cs" Inherits="LibroTrueque.Intercambios" Title="Intercambios" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Intercambios</h2>
    <h4>Recibidas <small class="text-muted">(te las proponen a ti)</small></h4>
    <asp:GridView ID="gridRecibidos" runat="server" AutoGenerateColumns="false" OnRowCommand="grid_RowCommand"
        OnRowDataBound="grid_RowDataBound">
        <Columns>
            <asp:TemplateField HeaderText="Propuesta">
                <ItemTemplate>
                    <strong><%# Eval("NombreProponente") %></strong> te ofrece
                    <strong>&laquo;<%# Eval("TituloPropio") %>&raquo;</strong> a cambio de tu
                    <strong>&laquo;<%# Eval("TituloAjeno") %>&raquo;</strong>
                    <span class="badge bg-secondary"><%# Eval("Estado") %></span>
                    <asp:Panel ID="panelTel" runat="server" Visible="false" CssClass="alert alert-success mt-2 mb-0">
                        Tel&eacute;fono de <%# Eval("NombreProponente") %>:
                        <strong><%# Eval("TelProponente") %></strong>
                    </asp:Panel>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button ID="btnSi" runat="server" Text="Aceptar" CssClass="btn btn-sm btn-success"
                        CommandName="Aceptar" CommandArgument='<%# Eval("Id") %>'
                        Visible='<%# (string)Eval("Estado") == "pendiente" %>' />
                    <asp:Button ID="btnNo" runat="server" Text="Rechazar" CssClass="btn btn-sm btn-outline-danger"
                        CommandName="Rechazar" CommandArgument='<%# Eval("Id") %>'
                        Visible='<%# (string)Eval("Estado") == "pendiente" %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <h4 class="mt-4">Enviadas <small class="text-muted">(las que t&uacute; propones)</small></h4>
    <asp:GridView ID="gridEnviados" runat="server" AutoGenerateColumns="false" OnRowDataBound="grid_RowDataBound">
        <Columns>
            <asp:TemplateField HeaderText="Propuesta">
                <ItemTemplate>
                    Ofreces <strong>&laquo;<%# Eval("TituloPropio") %>&raquo;</strong> a
                    <strong><%# Eval("NombreReceptor") %></strong> por su
                    <strong>&laquo;<%# Eval("TituloAjeno") %>&raquo;</strong>
                    <span class="badge bg-secondary"><%# Eval("Estado") %></span>
                    <asp:Panel ID="panelTel" runat="server" Visible="false" CssClass="alert alert-success mt-2 mb-0">
                        Tel&eacute;fono de <%# Eval("NombreReceptor") %>:
                        <strong><%# Eval("TelReceptor") %></strong>
                    </asp:Panel>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
