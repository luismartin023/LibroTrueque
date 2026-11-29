using System;
using LibroTrueque.Datos;

namespace LibroTrueque
{
    public partial class Entrar : System.Web.UI.Page
    {
        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            var u = new UsuarioDatos().Validar(txtEmail.Text.Trim(), txtPass.Text);
            if (u == null)
            {
                lblError.Text = "Correo o contrase&ntilde;a incorrectos.";
                return;
            }
            Session["uid"] = u.Id;
            Session["nombre"] = u.Nombre;
            Response.Redirect("Default.aspx");
        }
    }
}
