<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Proponer.aspx.cs" Inherits="LibroTrueque.Proponer" Title="Proponer intercambio" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div>
            <h2>Proponer intercambio</h2>
            <div class="card mb-3 border-success">
                <div class="card-body">
                    <h5>Quieres: <asp:Label ID="lblTituloAjeno" runat="server" /></h5>
                    <p class="text-muted mb-0"><asp:Label ID="lblDetalleAjeno" runat="server" /></p>
                </div>
            </div>
            <asp:Panel ID="panelForm" runat="server">
                <p><strong>&iquest;Cu&aacute;l de tus libros ofreces a cambio?</strong></p>
                <asp:RadioButtonList ID="radioMios" runat="server" CssClass="mb-2" />
                <asp:Label ID="lblError" runat="server" CssClass="text-danger" />
                <br />
                <asp:Button ID="btnEnviar" runat="server" Text="Enviar propuesta"
                    CssClass="btn btn-success" OnClick="btnEnviar_Click" />
                <a href="Default.aspx" class="btn btn-outline-secondary">Cancelar</a>
            </asp:Panel>
            <asp:Panel ID="panelSinLibros" runat="server" Visible="false">
                <div class="alert alert-warning">
                    Para proponer un intercambio primero sube un libro tuyo.
                    <a href="FormLibro.aspx">Agregar libro</a>
                </div>
            </asp:Panel>

</asp:Content>
