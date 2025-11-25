using System;
using Garage_Business;
using Garage_Data;

namespace Garage_UI
{
    public partial class DetalleEvento : System.Web.UI.Page
    {
        private readonly EventosController _controller = new EventosController();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarDetalle();
            }
        }

        private void CargarDetalle()
        {
            if (Request.QueryString["id"] == null)
            {
                lblNombre.Text = "Error: no se recibió el ID del evento.";
                return;
            }

            int id;
            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                lblNombre.Text = "Error: ID inválido.";
                return;
            }

            EventoEntity evento = _controller.GetEvento(id);

            if (evento == null)
            {
                lblNombre.Text = "Evento no encontrado.";
                return;
            }


            lblNombre.Text = evento.Nombre;
            lblFecha.Text = evento.Fecha.ToString("dd/MM/yyyy");
            lblCapacidad.Text = evento.Capacidad.ToString();
            lblTipo.Text = evento.Tipo;
            lblDescripcion.Text = evento.Descripcion;
        }
    }
}
