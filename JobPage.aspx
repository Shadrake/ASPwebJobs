<%@ Page Title="Jobs" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="JobPage.aspx.cs" Inherits="ASPWeb.JobPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Gestión de Jobs</h2>

    <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
    <hr />

    <hr />

    <h3>Insertar Job</h3>

    <p>Título: <asp:TextBox ID="txtTitle" runat="server" /></p>
    <p>Min Salary: <asp:TextBox ID="txtMin" runat="server" /></p>
    <p>Max Salary: <asp:TextBox ID="txtMax" runat="server" /></p>

    <asp:Button ID="btnInsert1" runat="server" Text="Insert 1" OnClick="btnInsert1_Click" />
    <asp:Button ID="btnInsert2" runat="server" Text="Insert 2" OnClick="btnInsert2_Click" />
    <asp:Button ID="btnInsert3" runat="server" Text="Insert 3" OnClick="btnInsert3_Click" />
    <asp:Button ID="btnInsert4" runat="server" Text="Insert 4" OnClick="btnInsert4_Click" />

    <hr />

    <h3>Listado de Jobs</h3>

    <asp:ListBox ID="listBoxJobs" runat="server" Width="250px" Height="200px"></asp:ListBox>
    <br />

    <asp:Button ID="btnLoadJobs" runat="server" Text="Cargar Jobs" OnClick="btnLoadJobs_Click" />
    <asp:Button ID="btnUpdateJob" runat="server" Text="Actualizar Job" OnClick="btnUpdateJob_Click" />

</asp:Content>

