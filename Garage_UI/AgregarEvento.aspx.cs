using System;
using Garage_Data;
using Garage_Business;

namespace Garage_UI
{
    public partial class AgregarEvento : System.Web.UI.Page
    {
        private readonly EventosController _controller = new EventosController();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
           
            if (!Page.IsValid)
                return;

            DateTime fecha;
            if (!DateTime.TryParse(txtFecha.Text, out fecha))
            {
                Response.Write("<script>alert('Formato de fecha incorrecto. Use dd-mm-yyyy');</script>");
                return;
            }

         
            int capacidad;
            if (!int.TryParse(txtCapacidad.Text, out capacidad))
            {
                Response.Write("<script>alert('La capacidad debe ser un número');</script>");
                return;
            }

            if (ddlTipo.SelectedValue == "0")
            {
                Response.Write("<script>alert('Debe seleccionar un tipo de evento');</script>");
                return;
            }

            
            EventoEntity nuevo = new EventoEntity()
            {
                Id = new Random().Next(1000, 9999),
                Nombre = txtNombre.Text,
                Fecha = fecha,
                Capacidad = capacidad,
                Tipo = ddlTipo.SelectedValue,
                Descripcion = txtDescripcion.Text
            };

            
            EventoCollection.Add(nuevo);

            
            Response.Redirect("Eventos.aspx");
        }
    }
}
