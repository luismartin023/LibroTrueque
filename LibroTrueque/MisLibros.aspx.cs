using System;
using LibroTrueque.Datos;

namespace LibroTrueque
{
    public partial class MisLibros : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null) { Response.Redirect("Entrar.aspx"); return; }
            if (!IsPostBack) Cargar();
        }

        private int Uid { get { return (int)Session["uid"]; } }

        private void Cargar()
        {
            var libros = new LibroDatos().DeUsuario(Uid, false);
            gridMios.DataSource = libros;
            gridMios.DataBind();
            lblVacio.Visible = libros.Count == 0;
        }

        protected void gridMios_RowCommand(object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Borrar") return;
            new LibroDatos().Eliminar(Convert.ToInt32(e.CommandArgument), Uid);
            Cargar();
        }
    }
}
