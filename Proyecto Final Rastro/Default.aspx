
<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Proyecto_Final_Rastro._Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .welcome {
            margin-bottom: 30px;
        }

        .welcome h1 {
            font-size: 27px;
            color: #172b45;
            margin-bottom: 8px;
        }

        .welcome p {
            color: #8493a5;
            font-size: 14px;
        }

        .welcome-banner {
            background: linear-gradient(110deg, #103b66, #087bd0);
            border-radius: 13px;
            padding: 30px;
            color: white;
            margin-bottom: 30px;
            position: relative;
            overflow: hidden;
        }

        .welcome-banner h2 {
            font-size: 23px;
            margin-bottom: 10px;
        }

        .welcome-banner p {
            color: #d1e7fa;
            font-size: 14px;
            line-height: 1.7;
            max-width: 600px;
        }

        .section-heading {
            font-size: 16px;
            color: #24364b;
            margin-bottom: 16px;
        }

        .module-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(210px, 1fr));
            gap: 18px;
        }

        .module-card {
            background: white;
            border: 1px solid #e6ebf1;
            border-radius: 11px;
            padding: 22px;
            min-height: 145px;
        }

        .module-icon {
            width: 42px;
            height: 42px;
            background: #e9f4ff;
            color: #1476c7;
            border-radius: 9px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 21px;
            margin-bottom: 15px;
        }

        .module-card h3 {
            color: #26384d;
            font-size: 14px;
            margin-bottom: 7px;
        }

        .module-card p {
            color: #8493a5;
            font-size: 12px;
            line-height: 1.5;
        }

        .status-note {
            margin-top: 25px;
            color: #8493a5;
            font-size: 12px;
        }
    </style>

    <div class="welcome">

        <h1>Panel de inicio</h1>

        <p>
            Bienvenido a RASTRO, tu plataforma de gestión
            de inventario de partes automotrices.
        </p>

    </div>

    <div class="welcome-banner">

        <h2>Todo tu inventario bajo control.</h2>

        <p>
            Administra las partes automotrices, organiza tus
            categorías y controla las operaciones comerciales
            desde un solo lugar.
        </p>

    </div>

    <h2 class="section-heading">Módulos del sistema</h2>

    <div class="module-grid">

        <div class="module-card">
            <div class="module-icon">&#9787;</div>
            <h3>Usuarios</h3>
            <p>
                Administración de usuarios, roles y permisos
                de acceso al sistema.
            </p>
        </div>

        <div class="module-card">
            <div class="module-icon">&#9638;</div>
            <h3>Categorías</h3>
            <p>
                Organización de las piezas y componentes
                según su clasificación.
            </p>
        </div>

        <div class="module-card">
            <div class="module-icon">&#9881;</div>
            <h3>Inventario</h3>
            <p>
                Registro, consulta y control de existencias
                de partes automotrices.
            </p>
        </div>

        <div class="module-card">
            <div class="module-icon">&#128722;</div>
            <h3>Ventas</h3>
            <p>
                Gestión de compras, cantidades, precios
                y facturación.
            </p>
        </div>

        <div class="module-card">
            <div class="module-icon">&#9636;</div>
            <h3>Reportes</h3>
            <p>
                Información estadística y reportes
                del inventario y las ventas.
            </p>
        </div>

    </div>

    <div class="status-note">
        RASTRO · Sistema de gestión de inventario automotriz
    </div>

</asp:Content>
