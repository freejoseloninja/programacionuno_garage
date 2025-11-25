<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AgregarEvento.aspx.cs" Inherits="Garage_UI.AgregarEvento" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Agregar Evento</title>
</head>
<body>
    <form id="form1" runat="server">

    <h2>Agregar Nuevo Evento</h2>

    <p>
        <strong>Nombre:</strong>
        <asp:TextBox ID="txtNombre" runat="server" />
        <asp:RequiredFieldValidator 
            ID="rfvNombre" 
            runat="server"
            ControlToValidate="txtNombre"
            ErrorMessage="El nombre es requerido"
            ForeColor="Red" />
    </p>

    <p>
        <strong>Fecha (dd-mm-yyyy):</strong>
        <asp:TextBox ID="txtFecha" runat="server" />
        <asp:RequiredFieldValidator 
            ID="rfvFecha" 
            runat="server"
            ControlToValidate="txtFecha"
            ErrorMessage="La fecha es requerida"
            ForeColor="Red" />
        <asp:RegularExpressionValidator 
            ID="revFecha"
            runat="server"
            ControlToValidate="txtFecha"
            ValidationExpression="^\d{2}-\d{2}-\d{4}$"
            ErrorMessage="Formato incorrecto (use dd-mm-yyyy)"
            ForeColor="Red" />
    </p>

    <p>
        <strong>Capacidad:</strong>
        <asp:TextBox ID="txtCapacidad" runat="server" />
        <asp:RequiredFieldValidator 
            ID="rfvCapacidad" 
            runat="server"
            ControlToValidate="txtCapacidad"
            ErrorMessage="La capacidad es obligatoria"
            ForeColor="Red" />
        <asp:RegularExpressionValidator 
            ID="revCapacidad"
            runat="server"
            ControlToValidate="txtCapacidad"
            ValidationExpression="^\d+$"
            ErrorMessage="Ingrese solo números"
            ForeColor="Red" />
    </p>

    <p>
        <strong>Tipo:</strong>
        <asp:DropDownList ID="ddlTipo" runat="server">
            <asp:ListItem Value="">Seleccionar</asp:ListItem>
            <asp:ListItem Value="Concierto">Concierto</asp:ListItem>
            <asp:ListItem Value="Exposición">Exposición</asp:ListItem>
        </asp:DropDownList>

        <asp:RequiredFieldValidator
            ID="rfvTipo"
            runat="server"
            ControlToValidate="ddlTipo"
            InitialValue=""
            ErrorMessage="Debe seleccionar un tipo"
            ForeColor="Red" />
    </p>

    <p>
        <strong>Descripción:</strong><br />
        <asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="4" Columns="50" />
        <asp:RequiredFieldValidator
            ID="rfvDescripcion"
            runat="server"
            ControlToValidate="txtDescripcion"
            ErrorMessage="La descripción es obligatoria"
            ForeColor="Red" />
    </p>

    <p>
        <asp:Button 
            ID="btnAgregar" 
            runat="server" 
            Text="Agregar Evento" 
            OnClick="btnAgregar_Click" />
    </p>

</form>

</body>
</html>
