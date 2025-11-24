<%@ Page Title="Iniciar Sesión" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="LogIn.aspx.cs" Inherits="ASPwebJobs.LogIn" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Iniciar Sesión</h2>

    <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
    <br />

    <p>Usuario: <asp:TextBox ID="txtUsuario" runat="server" Width="200px" /></p>

    <p>
        <asp:Button ID="btnLogin" runat="server" Text="Iniciar sesión" OnClick="btnLogin_Click" />
    </p>

</asp:Content>
