<%@ Page Title="Jobs" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="JobPage.aspx.cs" Inherits="ASPWeb.JobPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Listado de Jobs</h2>

<asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
<hr />

<asp:TextBox ID="txtNewTitle" runat="server" Width="250px" Placeholder="Nuevo título de Job" />
<asp:Button ID="btnAgregar" runat="server" Text="Agregar Job" OnClick="btnAgregar_Click" />
<asp:Button ID="btnEliminar" runat="server" Text="Eliminar Job seleccionado" OnClick="btnEliminar_Click" />

<br /><br />

<asp:ListBox ID="listBoxJobs" runat="server" Width="350px" Height="250px"></asp:ListBox>
<br /><br />

<asp:Button ID="btnLoadJobs" runat="server" Text="Cargar Jobs" OnClick="btnLoadJobs_Click" />
<asp:Button ID="btnVerDetalle" runat="server" Text="Ver detalle" OnClick="btnVerDetalle_Click" />

</asp:Content>
