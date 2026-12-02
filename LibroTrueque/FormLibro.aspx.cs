using System;
using LibroTrueque.Datos;

namespace LibroTrueque
{
    public partial class FormLibro : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null) { Response.Redirect("Entrar.aspx"); return; }
            if (!IsPostBack)
            {
                ddlGrado.Items.Add(new System.Web.UI.WebControls.ListItem("— elegir —", ""));
                foreach (var g in new[] { "1ro primaria","2do primaria","3ro primaria","4to primaria",
                    "5to primaria","6to primaria","1ro secundaria","2do secundaria","3ro secundaria",
                    "4to secundaria","5to secundaria","6to secundaria" })
                    ddlGrado.Items.Add(g);
                if (Request.QueryString["id"] != null) CargarLibro();
            }
        }

        private int Uid { get { return (int)Session["uid"]; } }

        private void CargarLibro()
        {
            int id = int.Parse(Request.QueryString["id"]);
            var libro = new LibroDatos().Obtener(id);
            if (libro == null || libro.UsuarioId != Uid) { Response.Redirect("MisLibros.aspx"); return; }
            hidId.Value = id.ToString();
            lblTituloPagina.Text = "Editar libro";
            txtTitulo.Text = libro.Titulo;
            txtAutor.Text = libro.Autor;
            ddlGrado.SelectedValue = libro.Grado;
            ddlCondicion.SelectedValue = libro.Condicion;
            ddlTipo.SelectedValue = libro.Buscado ? "1" : "0";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            int? id = string.IsNullOrEmpty(hidId.Value) ? (int?)null : int.Parse(hidId.Value);
            new LibroDatos().Guardar(id, Uid, txtTitulo.Text.Trim(), txtAutor.Text.Trim(),
                ddlGrado.SelectedValue, ddlCondicion.SelectedValue, ddlTipo.SelectedValue == "1");
            Response.Redirect("MisLibros.aspx");
        }
    }
}
