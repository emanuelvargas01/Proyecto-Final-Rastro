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

### 1. Clonar el repositorio

```bash
git clone https://github.com/emanuelvargas01/Proyecto-Final-Rastro.git
cd Proyecto-Final-Rastro
```

También se puede descargar el código desde **Code > Download ZIP** en GitHub.

### 2. Configurar la base de datos

1. Iniciar MySQL Server y conectarse desde MySQL Workbench con una cuenta que tenga permisos de creación de esquemas y usuarios.
2. Abrir el archivo `Proyecto Final Base de Datos Final.sql`.
3. Revisar la sección de creación del esquema y del usuario `app_rastro`. Sustituir la contraseña incluida por una propia y utilizar el nombre `db_rastro` de forma consistente, incluso en la instrucción `GRANT`.
4. Agregar `USE db_rastro;` después de crear el esquema y antes de las instrucciones de creación de tablas, ya que el respaldo no incluye esa selección explícita.
5. Ejecutar el script y comprobar que las siete tablas se hayan creado correctamente.

> **Precaución:** el respaldo contiene instrucciones `DROP TABLE IF EXISTS` y datos iniciales. Ejecutarlo sobre una base existente puede reemplazar su contenido. Usar una base de pruebas o realizar un respaldo previo.

### 3. Configurar la conexión

Abrir `Datos/D_Conexion.cs` y ajustar la cadena de conexión a los valores de la instalación local. Por ejemplo:

```csharp
private static readonly string CadenaConexion =
    "Server=localhost;" +
    "Port=3306;" +
    "Database=db_rastro;" +
    "Uid=app_rastro;" +
    "Pwd=TU_CONTRASENA_LOCAL;";
```

La contraseña debe coincidir con la configurada para la cuenta MySQL. No publicar las credenciales reales en GitHub.

### 4. Configurar las claves RSA

La clave privada incluida en `App_Data` está protegida para el equipo donde se generó. Por ello, no necesariamente podrá utilizarse en otra computadora.

En una instalación nueva de pruebas, respaldar y apartar **ambos** archivos (`rastro_private.key` y `rastro_public.key`) para que el sistema genere un nuevo par de claves cuando se requiera una operación criptográfica. Asegurar permisos de escritura en `App_Data` e `Imagenes/Inventario`.

> Las firmas existentes fueron generadas con el par de claves original y no podrán verificarse con una nueva clave pública. Una migración que deba conservar su validez requiere preservar la clave original mediante un procedimiento seguro; no sustituirla sin planificación.

### 5. Ejecutar la aplicación

1. Abrir `Proyecto Final Rastro.slnx` en Visual Studio.
2. Restaurar los paquetes NuGet de la solución.
3. Establecer `Proyecto Final Rastro` como proyecto de inicio.
4. Compilar la solución y ejecutarla con **IIS Express (F5)**.
5. Acceder a `Login.aspx` e iniciar sesión con una cuenta activa registrada en la base de datos.

El respaldo incluye cuentas iniciales con contraseñas almacenadas como hashes. Para acceder se necesita una credencial válida proporcionada por el equipo del proyecto; no es posible recuperar la contraseña original a partir del hash.

## Interfaz y evidencias de funcionamiento

Las siguientes pantallas fueron documentadas en el archivo de evidencias `Screenshots.docx` suministrado con el proyecto:

| Pantalla | Evidencia documentada |
| --- | --- |
| Inicio de sesión | Formulario de acceso y mensaje de credenciales incorrectas (págs. 1–2). |
| Panel del operador y clientes | Acceso al panel principal y listado de clientes con opciones de gestión (pág. 3). |
| Categorías e inventario | Listados, filtros de búsqueda, estados, precios, existencias y fotografías (pág. 4). |
| Ventas | Formulario de nueva venta e historial de transacciones (pág. 5). |
| Reportes y panel del administrador | Indicadores, reporte general de inventario y opción de exportación a Excel (pág. 6). |
| Administración de usuarios | Registro de usuarios, asignación de roles, listado y cambios de estado (pág. 7). |
| Panel del vendedor | Inicio de sesión con el rol Vendedor y navegación correspondiente (pág. 8). |

Estas evidencias ilustran el funcionamiento observado en el entorno de desarrollo; no sustituyen una ejecución o una suite de pruebas automatizadas.

## Consideraciones para publicación y despliegue

Antes de utilizar el sistema fuera de un entorno de desarrollo, se recomienda retirar las credenciales del código fuente y del respaldo SQL, rotarlas si ya se publicaron, excluir las claves privadas del repositorio y sustituir los datos personales o de prueba por información ficticia. También conviene desactivar el modo de depuración, configurar HTTPS para el despliegue y revisar los permisos del servidor y la gestión de claves.

## Repositorio y licencia

Código fuente: [Proyecto-Final-Rastro](https://github.com/emanuelvargas01/Proyecto-Final-Rastro).

El repositorio incluye una licencia [MIT](LICENSE.txt).
