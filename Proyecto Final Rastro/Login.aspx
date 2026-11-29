
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Proyecto_Final_Rastro.Login" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>RASTRO | Gestión Vehicular</title>

    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Segoe UI', Arial, sans-serif;
            min-height: 100vh;
            background: #071426;
            color: white;
        }

        .page {
            min-height: 100vh;
            display: grid;
            grid-template-columns: 1.1fr 0.9fr;
            overflow: hidden;
        }

        /* PANEL IZQUIERDO */

        .hero {
            position: relative;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            padding: 55px 8%;
            overflow: hidden;
            background:
                radial-gradient(circle at 15% 80%, #124b83 0, transparent 38%),
                linear-gradient(135deg, #102e52, #071426 75%);
        }

        .hero::before {
            content: "";
            position: absolute;
            width: 550px;
            height: 550px;
            border: 1px solid rgba(70, 160, 255, 0.16);
            border-radius: 50%;
            right: -220px;
            top: 10%;
            box-shadow:
                0 0 0 45px rgba(70, 160, 255, 0.035),
                0 0 0 95px rgba(70, 160, 255, 0.025);
        }

        .hero-content,
        .hero-footer,
        .brand {
            position: relative;
            z-index: 1;
        }

        .brand {
            display: flex;
            align-items: center;
            gap: 16px;
        }

        .brand-logo {
            width: 65px;
            height: 65px;
            flex-shrink: 0;
        }

        .brand-name {
            font-size: 35px;
            font-weight: 800;
            letter-spacing: 4px;
        }

        .brand-name span {
            color: #28a5ff;
        }

        .brand-description {
            color: #a8bfd8;
            font-size: 12px;
            letter-spacing: 2px;
            margin-top: 3px;
        }

        .hero-content {
            max-width: 570px;
            margin: auto 0;
            padding: 65px 0;
        }

        .hero-tag {
            display: inline-block;
            color: #63bdff;
            background: rgba(36, 139, 230, 0.13);
            border: 1px solid rgba(69, 166, 255, 0.25);
            border-radius: 30px;
            padding: 9px 16px;
            font-size: 12px;
            letter-spacing: 1px;
            margin-bottom: 25px;
        }

        .hero-content h1 {
            font-size: clamp(38px, 4.5vw, 60px);
            line-height: 1.12;
            font-weight: 700;
            margin-bottom: 22px;
        }

        .hero-content h1 span {
            color: #36aaff;
        }

        .hero-content p {
            color: #afc1d6;
            font-size: 16px;
            line-height: 1.8;
            max-width: 460px;
        }

        .hero-features {
            display: flex;
            flex-wrap: wrap;
            gap: 25px;
            margin-top: 40px;
        }

        .feature {
            display: flex;
            align-items: center;
            gap: 10px;
            color: #dceaff;
            font-size: 13px;
        }

        .feature-icon {
            color: #35aaff;
            font-size: 22px;
        }

        .hero-footer {
            color: #7891ac;
            font-size: 12px;
            border-top: 1px solid rgba(255,255,255,0.12);
            padding-top: 22px;
        }

        /* PANEL DERECHO */

        .login-area {
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 45px;
            background: linear-gradient(145deg, #0c1c30, #101f34);
        }

        .login-card {
            width: 100%;
            max-width: 430px;
            padding: 45px 40px;
            background: rgba(255,255,255,0.045);
            border: 1px solid rgba(255,255,255,0.12);
            border-radius: 18px;
            box-shadow: 0 25px 70px rgba(0,0,0,0.25);
        }

        .login-header {
            margin-bottom: 35px;
        }

        .login-header h2 {
            font-size: 28px;
            margin-bottom: 9px;
        }

        .login-header p {
            color: #8fa5bd;
            font-size: 14px;
            line-height: 1.6;
        }

        .form-group {
            margin-bottom: 23px;
        }

        .form-group label {
            display: block;
            color: #d5e3f2;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 10px;
        }

        .form-control {
            width: 100%;
            height: 51px;
            padding: 0 16px;
            border: 1px solid #304761;
            border-radius: 9px;
            background: #132942;
            color: white;
            font-size: 14px;
            outline: none;
            transition: all 0.25s ease;
        }

        .form-control::placeholder {
            color: #71869d;
        }

        .form-control:focus {
            border-color: #249cff;
            box-shadow: 0 0 0 3px rgba(36,156,255,0.13);
        }

        .btn-login {
            width: 100%;
            height: 52px;
            border: none;
            border-radius: 9px;
            color: white;
            background: linear-gradient(100deg, #0877dc, #159eff);
            font-size: 15px;
            font-weight: 700;
            cursor: pointer;
            margin-top: 8px;
            transition: all 0.25s ease;
        }

        .btn-login:hover {
            transform: translateY(-2px);
            box-shadow: 0 9px 25px rgba(0,132,255,0.25);
            background: linear-gradient(100deg, #0867c0, #087fdf);
        }

        .message {
            display: block;
            color: #ff8585;
            font-size: 13px;
            text-align: center;
            margin-top: 18px;
        }

        .login-security {
            display: flex;
            justify-content: center;
            align-items: center;
            gap: 8px;
            color: #8298b0;
            font-size: 12px;
            margin-top: 30px;
        }

        .security-icon {
            color: #35aaff;
            font-size: 17px;
        }

        .copyright {
            color: #637b95;
            font-size: 11px;
            text-align: center;
            margin-top: 35px;
        }

        /* ADAPTACIÓN A CELULARES Y TABLETS */

        @media (max-width: 900px) {
            .page {
                grid-template-columns: 1fr;
            }

            .hero {
                min-height: 330px;
                padding: 35px 8%;
            }

            .hero-content {
                padding: 40px 0 20px;
            }

            .hero-content h1 {
                font-size: 38px;
            }

            .hero-features {
                margin-top: 25px;
            }

            .hero-footer {
                margin-top: 25px;
            }

            .login-area {
                padding: 45px 20px;
            }
        }

        @media (max-width: 480px) {
            .login-card {
                padding: 32px 24px;
            }

            .brand-name {
                font-size: 28px;
            }

            .hero-content h1 {
                font-size: 32px;
            }

            .hero-features {
                gap: 15px;
            }
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">

        <main class="page">

            <!-- PANEL DE IDENTIDAD -->
            <section class="hero">

                <div class="brand">

                    <svg class="brand-logo" viewBox="0 0 100 100"
                         xmlns="http://www.w3.org/2000/svg">

                        <path d="M50 5 L88 20 V49
                                 C88 71 71 88 50 96
                                 C29 88 12 71 12 49 V20 Z"
                              fill="none" stroke="#32aaff"
                              stroke-width="5"/>

                        <path d="M24 56 L31 43 H69 L78 56
                                 L75 68 H25 Z"
                              fill="none" stroke="#ffffff"
                              stroke-width="4" stroke-linejoin="round"/>

                        <path d="M36 43 L42 33 H60 L68 43"
                              fill="none" stroke="#ffffff"
                              stroke-width="4"/>

                        <circle cx="34" cy="68" r="5" fill="#32aaff"/>
                        <circle cx="66" cy="68" r="5" fill="#32aaff"/>

                        <path d="M41 78 L48 84 L61 70"
                              fill="none" stroke="#32aaff"
                              stroke-width="4" stroke-linecap="round"
                              stroke-linejoin="round"/>
                    </svg>

                    <div>
                        <div class="brand-name">RAS<span>TRO</span></div>
                        <div class="brand-description">
                            SISTEMA DE GESTIÓN VEHICULAR
                        </div>
                    </div>

                </div>

                <div class="hero-content">

                    <div class="hero-tag">
                        PLATAFORMA DE CONTROL VEHICULAR
                    </div>

                    <h1>
                        Tu inventario vehicular,
                        <span>bajo control.</span>
                    </h1>

                    <p>
                        Administra y supervisa la información de tus
                        vehículos desde una plataforma centralizada,
                        diseñada para ofrecer mayor control,
                        seguridad y eficiencia.
                    </p>

                    <div class="hero-features">

                        <div class="feature">
                            <span class="feature-icon">&#9670;</span>
                            Control
                        </div>

                        <div class="feature">
                            <span class="feature-icon">&#9670;</span>
                            Seguridad
                        </div>

                        <div class="feature">
                            <span class="feature-icon">&#9670;</span>
                            Organización
                        </div>

                    </div>

                </div>

                <div class="hero-footer">
                    RASTRO · Sistema de gestión y control vehicular
                </div>

            </section>

            <!-- PANEL DE INICIO DE SESIÓN -->
            <section class="login-area">

                <div class="login-card">

                    <div class="login-header">
                        <h2>Bienvenido</h2>
                        <p>
                            Ingresa tus credenciales para acceder
                            a la plataforma.
                        </p>
                    </div>

                    <div class="form-group">
                        <label for="txtUsuario">Nombre de usuario</label>

                        <asp:TextBox
                            ID="txtUsuario"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Escribe tu usuario"
                            MaxLength="50"
                            autocomplete="username">
                        </asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label for="txtPassword">Contraseña</label>

                        <asp:TextBox
                            ID="txtPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="form-control"
                            placeholder="Escribe tu contraseña"
                            MaxLength="100"
                            autocomplete="current-password">
                        </asp:TextBox>
                    </div>

                    <asp:Button
                        ID="btnIngresar"
                        runat="server"
                        Text="Iniciar sesión"
                        CssClass="btn-login"
                        OnClick="btnIngresar_Click" />

                    <asp:Label
                        ID="lblMensaje"
                        runat="server"
                        CssClass="message">
                    </asp:Label>

                    <div class="login-security">
                        <span class="security-icon">&#9670;</span>
                        Acceso protegido · RASTRO
                    </div>

                    <div class="copyright">
                        © 2026 RASTRO. Todos los derechos reservados.
                    </div>

                </div>

            </section>

        </main>

    </form>
</body>
</html>
