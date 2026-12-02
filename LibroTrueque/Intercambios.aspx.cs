using System;
using LibroTrueque.Datos;

namespace LibroTrueque
{
    public partial class Intercambios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null) { Response.Redirect("Entrar.aspx"); return; }
            if (!IsPostBack) Cargar();
        }

        private int Uid { get { return (int)Session["uid"]; } }

        private void Cargar()
        {
            var datos = new IntercambioDatos();
            gridRecibidos.DataSource = datos.Listar(Uid, true);
            gridRecibidos.DataBind();
            gridEnviados.DataSource = datos.Listar(Uid, false);
            gridEnviados.DataBind();
        }

        protected void grid_RowCommand(object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            new IntercambioDatos().Responder(id, Uid, e.CommandName == "Aceptar");
            Cargar();
        }

        protected void grid_RowDataBound(object sender,
            System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.RowType != System.Web.UI.WebControls.DataControlRowType.DataRow) return;
            var inter = (Modelos.Intercambio)e.Row.DataItem;
            var panel = (System.Web.UI.WebControls.Panel)e.Row.FindControl("panelTel");
            if (panel != null) panel.Visible = inter.Estado == "aceptado";
        }
    }
}
