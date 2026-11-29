using System;
using LibroTrueque.Datos;

namespace LibroTrueque
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Cargar();
        }

        private void Cargar()
        {
            int? uid = Session["uid"] as int?;
            var libros = new LibroDatos().Buscar(txtBuscar.Text.Trim(), uid);
            gridLibros.DataSource = libros;
            gridLibros.DataBind();
            lblVacio.Visible = libros.Count == 0;
        }

        protected void btnBuscar_Click(object sender, EventArgs e) => Cargar();

        protected void gridLibros_RowDataBound(object sender,
            System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.RowType != System.Web.UI.WebControls.DataControlRowType.DataRow) return;
            var libro = (LibroTrueque.Modelos.Libro)e.Row.DataItem;
            var lnk = (System.Web.UI.WebControls.HyperLink)e.Row.FindControl("lnkProponer");
            if (Session["uid"] == null)
            {
                lnk.Text = "Entra para intercambiar";
                lnk.NavigateUrl = "Entrar.aspx";
                lnk.CssClass = "btn btn-sm btn-outline-secondary";
            }
            else if (libro.UsuarioId == (int)Session["uid"])
            {
                lnk.Visible = false;
            }
        }
    }
}
