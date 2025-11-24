<%@ Page Title="Detalle del Job" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="JobDetail.aspx.cs" Inherits="ASPWeb.JobDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Detalle del Job</h2>

    <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>

    <br /><br />

    <asp:Label Text="Título:" runat="server" />
    <asp:TextBox ID="txtTitle" runat="server" Width="438px" />
    <br /><br />

    <asp:Label Text="Salario mínimo:" runat="server" />
    <asp:TextBox ID="txtMin" runat="server" />
    <br /><br />

    <asp:Label Text="Salario máximo:" runat="server" />
    <asp:TextBox ID="txtMax" runat="server" />
    <br /><br />

    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
    <asp:Button ID="btnVolver" runat="server" Text="Volver a la lista" OnClick="btnVolver_Click" />

</asp:Content>

