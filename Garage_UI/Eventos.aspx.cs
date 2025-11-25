using Garage_Business;
using System;
using System.Linq;

namespace Garage_UI
{
    public partial class Eventos : System.Web.UI.Page
    {
        private readonly EventosController _controller = new EventosController();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarEventos();
        }

        private void CargarEventos()
        {
            var lista = _controller.GetEventos();
            GridEventos.DataSource = lista;
            GridEventos.DataBind();
        }

        protected void GridEventos_RowCommand(object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "VerDetalle")
            {
                int id = int.Parse(e.CommandArgument.ToString());
                Response.Redirect($"DetalleEvento.aspx?id={id}");
            }
        }
    }
}
