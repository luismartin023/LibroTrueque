using System;
using LibroTrueque.Datos;

namespace LibroTrueque
{
    public partial class Proponer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null) { Response.Redirect("Entrar.aspx"); return; }
            if (!IsPostBack) Cargar();
        }

        private int Uid { get { return (int)Session["uid"]; } }
        private Modelos.Libro _ajeno;

        private void Cargar()
        {
            if (Request.QueryString["ajeno"] == null) { Response.Redirect("Default.aspx"); return; }
            int ajenoId = int.Parse(Request.QueryString["ajeno"]);
            _ajeno = new LibroDatos().Obtener(ajenoId);
            if (_ajeno == null || _ajeno.UsuarioId == Uid) { Response.Redirect("Default.aspx"); return; }
            lblTituloAjeno.Text = _ajeno.Titulo;
            lblDetalleAjeno.Text = _ajeno.Grado + " &middot; estado " + _ajeno.Condicion +
                " &middot; de " + _ajeno.NombreDueno;
            var mios = new LibroDatos().DeUsuario(Uid, true);
            panelSinLibros.Visible = mios.Count == 0;
            panelForm.Visible = mios.Count > 0;
            foreach (var l in mios)
                radioMios.Items.Add(new System.Web.UI.WebControls.ListItem(
                    l.Titulo + " — " + l.Grado + " (" + l.Condicion + ")", l.Id.ToString()));
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            if (radioMios.SelectedValue == "")
            {
                lblError.Text = "Elige uno de tus libros.";
                return;
            }
            int ajenoId = int.Parse(Request.QueryString["ajeno"]);
            var ajeno = new LibroDatos().Obtener(ajenoId);
            new IntercambioDatos().Proponer(int.Parse(radioMios.SelectedValue), ajenoId, Uid, ajeno.UsuarioId);
            Response.Redirect("Intercambios.aspx");
        }
    }
}
