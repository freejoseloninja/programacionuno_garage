<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Eventos.aspx.cs" Inherits="Garage_UI.Eventos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Lista de Eventos</title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>Lista de TODOS los eventos</h2>

<asp:GridView ID="GridEventos" runat="server" AutoGenerateColumns="false">
    <Columns>
        <asp:BoundField DataField="Id" HeaderText="ID" />
        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
        <asp:BoundField DataField="Fecha" HeaderText="Fecha" 
                        DataFormatString="{0:dd/MM/yyyy}" />
        <asp:BoundField DataField="Capacidad" HeaderText="Capacidad" />
        <asp:BoundField DataField="Tipo" HeaderText="Tipo" />

        <asp:TemplateField HeaderText="Acciones">
            <ItemTemplate>
                <asp:Button ID="btnVer" runat="server"
                            Text="Ver Detalle"
                            CommandArgument='<%# Eval("Id") %>'
                            CommandName="VerDetalle" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>


    </form>
</body>
</html>
