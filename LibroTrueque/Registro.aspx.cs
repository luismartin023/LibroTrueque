using System;
using LibroTrueque.Datos;
using LibroTrueque.Modelos;

namespace LibroTrueque
{
    public partial class Registro : System.Web.UI.Page
    {
        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            if (txtPass.Text.Length < 6)
            {
                lblError.Text = "La contrase&ntilde;a debe tener al menos 6 caracteres.";
                return;
            }
            var datos = new UsuarioDatos();
            if (datos.ExisteEmail(txtEmail.Text.Trim()))
            {
                lblError.Text = "Ese correo ya tiene una cuenta.";
                return;
            }
            var u = new Usuario
            {
                Nombre = txtNombre.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Telefono = txtTelefono.Text.Trim()
            };
            int id = datos.Insertar(u, txtPass.Text);
            Session["uid"] = id;
            Session["nombre"] = u.Nombre;
            Response.Redirect("Default.aspx");
        }
    }
}
