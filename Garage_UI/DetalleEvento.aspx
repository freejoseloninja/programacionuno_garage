<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DetalleEvento.aspx.cs" Inherits="Garage_UI.DetalleEvento" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Detalle del Evento</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Detalle del Evento</h2>

        <p><strong>Nombre:</strong> <asp:Label ID="lblNombre" runat="server" /></p>
        <p><strong>Fecha:</strong> <asp:Label ID="lblFecha" runat="server" /></p>
        <p><strong>Capacidad:</strong> <asp:Label ID="lblCapacidad" runat="server" /></p>
        <p><strong>Tipo:</strong> <asp:Label ID="lblTipo" runat="server" /></p>
        <p><strong>Descripción:</strong> <asp:Label ID="lblDescripcion" runat="server" /></p>

        <br />

        <asp:HyperLink 
            ID="hlVolver" 
            runat="server" 
            NavigateUrl="~/Eventos.aspx" 
            Text="&lt; Volver a la lista" />
    </form>
</body>
</html>
