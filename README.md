# RASTRO — Sistema de Gestión de Inventario Vehicular

**Tu inventario vehicular, bajo control.**

![C#](https://img.shields.io/badge/C%23-239120)
![ASP.NET Web Forms](https://img.shields.io/badge/ASP.NET-Web%20Forms-512BD4)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4)
![MySQL](https://img.shields.io/badge/MySQL-8.0-4479A1)
![Licencia](https://img.shields.io/badge/Licencia-MIT-green)

## Descripción del proyecto

RASTRO es una aplicación web orientada a la administración de inventarios de partes automotrices y al control de las operaciones de venta. Centraliza la información de las piezas, categorías, clientes, usuarios y transacciones comerciales, permitiendo consultar existencias, registrar ventas y generar reportes desde una misma plataforma.

El sistema incorpora autenticación de usuarios, control de acceso según el rol, validaciones de negocio y mecanismos criptográficos para proteger las contraseñas y comprobar la integridad de determinados datos del inventario.

## Objetivos

- Centralizar el registro y la consulta de partes automotrices.
- Organizar las piezas por categorías y características del vehículo.
- Controlar las existencias y actualizar el inventario al registrar una venta.
- Administrar clientes y usuarios con diferentes niveles de acceso.
- Facilitar el seguimiento de las operaciones comerciales mediante historiales y reportes.
- Incorporar mecanismos de seguridad e integridad de la información.

## Funcionalidades

| Módulo | Funcionalidades |
| --- | --- |
| Inicio de sesión | Validación de credenciales, comprobación de cuentas activas, manejo de sesión y cierre de sesión. |
| Panel de inicio | Acceso a los módulos del sistema mediante una interfaz centralizada. |
| Usuarios | Registro, búsqueda, edición, cambio de contraseña, asignación de roles y activación o desactivación de cuentas. |
| Clientes | Registro, búsqueda, edición y desactivación de clientes; gestión de nombre, cédula, teléfono y correo. |
| Categorías | Registro, búsqueda, edición, filtrado por estado y activación o desactivación de categorías. |
| Inventario | Registro, consulta, edición y cambio de estado de piezas; control de precios, existencias, marca, modelo, año y fotografías. |
| Ventas | Selección del cliente, búsqueda de productos, carrito de venta, cálculo del subtotal, ITBMS y total, y registro de la transacción. |
| Historial de ventas | Consulta de transacciones, detalle de los productos vendidos y generación de documentos PDF. |
| Reportes | Indicadores de inventario, filtros y exportación de información a Excel. |

### Roles y permisos

El acceso a determinadas funciones se controla según el rol del usuario autenticado.

| Funcionalidad | Administrador | Operador | Vendedor |
| --- | :---: | :---: | :---: |
| Inicio de sesión y panel principal | Sí | Sí | Sí |
| Administración de usuarios | Sí | No | No |
| Gestión de clientes | Sí | Sí | Sí |
| Consulta de categorías e inventario | Sí | Sí | Sí |
| Modificación de categorías e inventario | Sí | Sí | No |
| Registro y consulta de ventas | Sí | Sí | Sí |
| Reportes y exportación a Excel | Sí | Sí | No |

### Gestión de ventas

El proceso de venta permite seleccionar un cliente, agregar piezas al carrito, indicar las cantidades y calcular automáticamente el importe de la operación con un ITBMS del 7 %. El sistema valida la disponibilidad de los productos antes de confirmar la venta.

El registro de la venta, sus detalles y el descuento de existencias se realizan dentro de una transacción de base de datos. Si ocurre un error, la transacción se revierte para evitar actualizaciones parciales.

Una vez registrada, la venta puede consultarse en el historial y exportarse como documento PDF desde su detalle.

### Reportes

El centro de reportes presenta indicadores como el total de piezas registradas, piezas activas, unidades disponibles y valor del inventario activo. Permite filtrar el inventario por categoría, estado y texto de búsqueda.

La exportación a Excel genera un libro con cuatro hojas:

- Inventario.
- Ventas mensuales.
- Ventas por categoría.
- Piezas más vendidas.

## Tecnologías utilizadas

| Tecnología | Aplicación en el proyecto |
| --- | --- |
| C# | Desarrollo de la lógica de la aplicación. |
| ASP.NET Web Forms | Construcción de páginas web y manejo de eventos del lado del servidor. |
| .NET Framework 4.7.2 | Plataforma de ejecución de los cuatro proyectos de la solución. |
| HTML, CSS y JavaScript | Estructura, diseño y comportamiento de la interfaz web. |
| Bootstrap 5.2.3 y jQuery 3.7.0 | Estilos y componentes de la interfaz. |
| MySQL 8.0 | Persistencia y administración de los datos. El respaldo fue generado con MySQL 8.0.46. |
| MySql.Data | Conexión y ejecución de operaciones sobre MySQL desde C#. |
| ClosedXML 0.102.3 | Generación de reportes en Excel (.xlsx). |
| PDFsharp-gdi 1.50.5147 | Generación de documentos de venta en PDF. |
| Visual Studio e IIS Express | Desarrollo, compilación y ejecución local. |
| Git y GitHub | Control de versiones y almacenamiento del código fuente. |

## Arquitectura del sistema

RASTRO utiliza una **arquitectura por capas**, con cuatro proyectos que separan la presentación, las reglas de negocio, el acceso a datos y las entidades del sistema.

```mermaid
flowchart TD
    U[Usuario / navegador] --> P[Presentación - ASP.NET Web Forms]
    P --> N[Negocio]
    N --> D[Datos]
    D --> M[(MySQL)]
    P -.-> E[Entidades]
    N -.-> E
    D -.-> E
```

| Proyecto | Responsabilidad |
| --- | --- |
| `Proyecto Final Rastro` | Capa de presentación: páginas `.aspx`, código asociado, navegación, formularios y visualización de resultados. |
| `Negocio` | Reglas de negocio, validaciones, cálculos de ventas, autenticación y criptografía. Incluye clases `C_` e interfaces `I_`. |
| `Datos` | Conexión a MySQL, consultas parametrizadas, operaciones de persistencia y transacciones. Incluye clases `D_`. |
| `Entidades` | Modelos de usuarios, clientes, categorías, inventario, fotografías, ventas, detalles y reportes. Incluye clases `E_`. |

## Base de datos

El esquema relacional `db_rastro` contiene las siguientes siete tablas:

| Tabla | Descripción |
| --- | --- |
| `usuarios` | Cuentas, hashes de contraseñas, roles y estados. |
| `clientes` | Información de los clientes. |
| `categorias` | Clasificación de las partes automotrices. |
| `inventario` | Información de las piezas, precios, existencias, estados y firmas digitales. |
| `inventario_fotos` | Rutas de las fotografías asociadas a las piezas. |
| `ventas` | Encabezado de cada venta, cliente, usuario responsable e importes. |
| `detalle_ventas` | Productos, cantidades, precios unitarios e importes de cada venta. |

### Relaciones principales

```mermaid
erDiagram
    categorias ||--o{ inventario : clasifica
    usuarios ||--o{ inventario : registra
    usuarios o|--o{ inventario : modifica
    inventario ||--o{ inventario_fotos : contiene
    clientes ||--o{ ventas : realiza
    usuarios ||--o{ ventas : registra
    ventas ||--o{ detalle_ventas : contiene
    inventario ||--o{ detalle_ventas : incluye
```

El respaldo de la estructura y los datos se encuentra en [`Proyecto Final Base de Datos Final.sql`](Proyecto%20Final%20Base%20de%20Datos%20Final.sql). Las tablas utilizan claves primarias y foráneas para mantener las relaciones y restricciones de integridad referencial.

## Seguridad e integridad

- **Contraseñas:** hash mediante PBKDF2 con HMAC-SHA256, 150 000 iteraciones, salt aleatorio de 16 bytes y resultado de 32 bytes. No se almacenan contraseñas de acceso de los usuarios en texto plano.
- **Sesiones y roles:** almacenamiento de la sesión del usuario autenticado y restricciones de acceso a funciones administrativas y reportes.
- **Firmas digitales:** generación de firmas RSA de 2048 bits con SHA-256 al registrar o actualizar piezas; la capa de negocio también incluye un método de verificación de firmas. La firma cubre campos seleccionados, como nombre, descripción, categoría, características del vehículo, precio y usuario creador.
- **Protección de claves:** la clave privada RSA se protege mediante Windows DPAPI (`LocalMachine`) y se almacena en `App_Data`.
- **Acceso a datos:** consultas parametrizadas y una cuenta MySQL con permisos específicos sobre el esquema.
- **Validaciones:** comprobación de campos obligatorios, cantidades, disponibilidad de piezas y archivos de imagen (JPG, JPEG o PNG; máximo cinco archivos por selección, de hasta 5 MB cada uno).

## Estructura del repositorio

```text
Proyecto-Final-Rastro/
├── Datos/
│   ├── D_Conexion.cs
│   └── D_*.cs
├── Entidades/
│   └── E_*.cs
├── Negocio/
│   ├── C_*.cs
│   └── I_*.cs
├── Proyecto Final Rastro/
│   ├── App_Data/
│   ├── Content/
│   ├── Imagenes/Inventario/
│   ├── Scripts/
│   ├── Login.aspx
│   ├── Default.aspx
│   ├── Usuarios.aspx
│   ├── Clientes.aspx
│   ├── Categorias.aspx
│   ├── Inventario.aspx
│   ├── Ventas.aspx
│   ├── HistorialVentas.aspx
│   ├── DetalleVenta.aspx
│   ├── Reportes.aspx
│   ├── Site.Master
│   └── Web.config
├── Proyecto Final Base de Datos Final.sql
├── Proyecto Final Rastro.slnx
├── LICENSE.txt
└── README.md
```

## Instalación y ejecución local

### Requisitos previos

- Windows.
- Visual Studio con soporte para soluciones `.slnx` y la carga de trabajo **ASP.NET and web development**.
- .NET Framework 4.7.2 Developer Pack.
- MySQL Server 8.0 y MySQL Workbench (o un cliente SQL equivalente).
- IIS Express y acceso a NuGet para restaurar dependencias.


## Resultados

Capturas de algunos procesos al ejecutar el programa.
<br><br>

Página de inicio de sesión

<img width="975" height="516" alt="image" src="https://github.com/user-attachments/assets/c29d36b3-311a-47c8-893e-90a94c41eee9" />
<br><br>
 
Credenciales incorrectos

<img width="371" height="511" alt="image" src="https://github.com/user-attachments/assets/0590798d-95ab-42b7-8687-a4b9144e2903" />
<br><br>


### Ingresar como operador
<br><br>
Panel de inicio del operador
<img width="975" height="515" alt="image" src="https://github.com/user-attachments/assets/43d90d77-8322-4460-a843-f696099047e0" />
<br><br>
 
Gestión de clientes
<img width="975" height="517" alt="image" src="https://github.com/user-attachments/assets/7ff13f6e-6349-44c1-b042-9eaab4bb75c1" />
<br><br>
 
Gestión de categorías
<img width="975" height="515" alt="image" src="https://github.com/user-attachments/assets/1b5d3d0b-ce5f-49c9-a4e0-4604e1c01533" />
<br><br>
 
Inventario de partes
<img width="975" height="515" alt="image" src="https://github.com/user-attachments/assets/e6507e8c-a701-4371-b38a-86a499676689" />
<br><br>
 
Registrar venta
<img width="975" height="516" alt="image" src="https://github.com/user-attachments/assets/e1095e39-1b71-42a4-8c6b-d64773ae881f" />
<br><br>
 
Historial de ventas
<img width="975" height="353" alt="image" src="https://github.com/user-attachments/assets/2ecd709d-971d-44fc-873a-95deee2e0a75" />
<br><br>
 
Centro de reportes
<img width="975" height="523" alt="image" src="https://github.com/user-attachments/assets/52342fb0-7590-4b38-b632-b68bb5005a07" />
<br><br>


### Ingresar como administrador
<br><br>
Panel de inicio del administrador
<img width="975" height="517" alt="image" src="https://github.com/user-attachments/assets/059f1a09-58a2-4bc7-b611-7e8f36240cc8" />
<br><br>
 
Creación de nuevo usuario
<img width="975" height="381" alt="image" src="https://github.com/user-attachments/assets/928f3a08-c21a-40b9-96bf-33932ea03cce" />
<br><br>
 
Mensaje de éxito al crear un usuario nuevo
<img width="975" height="430" alt="image" src="https://github.com/user-attachments/assets/f7705fdc-e1bd-42bd-9961-cb0753cea087" />
<br><br>
 
Desactivar un usuario
<img width="975" height="51" alt="image" src="https://github.com/user-attachments/assets/370de392-309a-434a-991d-915ca5edfc0b" />
<br><br>
 
Revisar detalle de venta previa
<img width="975" height="551" alt="image" src="https://github.com/user-attachments/assets/c028f3bc-c4f3-4280-81ce-eed89092d6a7" />
<br><br>
 
Generar factura de venta a PDF
<img width="865" height="546" alt="image" src="https://github.com/user-attachments/assets/4f40008b-1ba4-4779-a5d1-dd9b19c3a953" />
<br><br>


### Ingresar como vendedor
<br><br>
 
Panel de inicio de vendedor
<img width="975" height="506" alt="image" src="https://github.com/user-attachments/assets/261842b0-be98-4d77-905e-13a9dce49b06" />
<br><br>

# Conclusión

El desarrollo del proyecto RASTRO permitió implementar un sistema web orientado a la gestión y comercialización de piezas automotrices, centralizando la administración de usuarios, clientes, categorías, inventario, ventas y reportes en una sola plataforma. Mediante la implementación de estos módulos, se busca facilitar el control de las existencias, mejorar la organización de la información y agilizar los procesos administrativos y comerciales del negocio, proporcionando una herramienta funcional y de fácil utilización.
Durante el desarrollo del sistema se pusieron en práctica los conocimientos adquiridos sobre programación web, bases de datos, arquitectura por capas y seguridad informática. La implementación de mecanismos de autenticación, asignación de permisos según el rol del usuario, cifrado de contraseñas mediante funciones hash y firmas digitales contribuyó a fortalecer la seguridad e integridad de la información. Asimismo, la elaboración de los diferentes modelos y diagramas permitió comprender mejor la estructura, el comportamiento y la interacción entre los componentes del sistema.
En conclusión, RASTRO representa una solución tecnológica que responde a las necesidades identificadas en la gestión de un inventario de piezas automotrices. El proyecto permitió integrar diferentes conocimientos técnicos en una aplicación funcional, además de fortalecer las capacidades de análisis, diseño, programación y trabajo en equipo. Su arquitectura proporciona una base para futuras mejoras y la incorporación de nuevas funcionalidades conforme evolucionen las necesidades del negocio.



# Referencias 

Deitel, H. M., & Deitel, P. J. (2007). C# cómo programar (2.ª ed.). Pearson Educación. https://profesorezequielruizgarcia.wordpress.com/wp-content/uploads/2016/06/como-programar-en-c-segunda-edicion-deitel.pdf

D’Andrea, E. (2021). MySQL 8: Lenguaje y diseño de bases de datos. https://www.edgardandrea.com/mysql-8-lenguaje-diseno-datos/

Material didáctico proporcionado por la docente durante todo el curso.

# Autores

Anria, Ellis (8-1028-1825)

Matias, Aimee (4-751-2038)

Vargas, Emanuel (8-1029-1000)


## Fecha

11 de diciembre de 2026, II semestre del año 2026
