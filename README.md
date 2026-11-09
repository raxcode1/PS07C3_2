# PS07C3 — Sistema de Punto de Venta e Inventario

> Aplicación de escritorio para la gestión de una tienda: autenticación de usuarios, menú con permisos por usuario, catálogo de categorías/subcategorías y consulta de productos con existencias por sucursal y ofertas.
>
> Proyecto académico — **Programación 1**.

| | |
|---|---|
| **Tipo** | Aplicación de escritorio (Windows Forms) |
| **Lenguaje / Plataforma** | C# 7.3 · .NET Framework 4.7.2 |
| **Base de datos** | Microsoft SQL Server (Express) — `DBPOSS` |
| **Estado** | En desarrollo — Login, Menú y Categorías funcionales; Productos en modo consulta; POS y Cajas pendientes |
| **Última revisión de este documento** | 2026-11-09 |

---

## Tabla de contenido

1. [Stack tecnológico](#1-stack-tecnológico)
2. [Puesta en marcha](#2-puesta-en-marcha)
3. [Estructura del proyecto](#3-estructura-del-proyecto)
4. [Arquitectura](#4-arquitectura)
5. [Flujo de la aplicación](#5-flujo-de-la-aplicación)
6. [Módulos funcionales](#6-módulos-funcionales)
7. [Modelo de datos](#7-modelo-de-datos)
8. [Sistema de diseño (UI)](#8-sistema-de-diseño-ui)
9. [Evaluación arquitectónica](#9-evaluación-arquitectónica)
10. [Hoja de ruta recomendada](#10-hoja-de-ruta-recomendada)
11. [Convenciones para contribuir](#11-convenciones-para-contribuir)
12. [Bitácora de cambios](#12-bitácora-de-cambios)

---

## 1. Stack tecnológico

| Componente | Tecnología | Uso en el proyecto |
|---|---|---|
| UI | Windows Forms | Todos los formularios (`Formulario/`) |
| Acceso a datos | ADO.NET (`System.Data.SqlClient`) | Consultas SQL parametrizadas con `SqlConnection` / `SqlCommand` / `SqlDataReader` |
| Base de datos | SQL Server Express | Instancia `DESKTOP-4C7J89I\SQLEXPRESS`, catálogo `DBPOSS`, autenticación de Windows |
| Códigos de barra | **iTextSharp 5.5.13.3** (`Barcode128`) | Generación de Code128 en `frmProductos` |
| Criptografía (dependencia transitiva) | BouncyCastle 1.8.9 | Requerida por iTextSharp |
| Gráficos | GDI+ (`System.Drawing`) + Win32 (`user32`, `dwmapi`) | Estilo moderno: degradados, esquinas redondeadas, sombras, ventanas sin borde |

Paquetes NuGet declarados en `PS07C3/packages.config`.

---

## 2. Puesta en marcha

### Requisitos

- Windows 10/11
- Visual Studio 2019+ con la carga de trabajo **Desarrollo de escritorio de .NET**
- SQL Server (Express o superior) con la base de datos `DBPOSS` restaurada

### Pasos

1. **Clonar** el repositorio y abrir `PS07C3.slnx` en Visual Studio.
2. **Restaurar paquetes NuGet** (clic derecho en la solución → *Restaurar paquetes NuGet*).
3. **Configurar la conexión** en `PS07C3/Clases/cnn.cs`:
   ```csharp
   public static string db = "Data Source=<SU_PC>\\SQLEXPRESS;Initial Catalog=DBPOSS;Integrated Security=True;...";
   ```
   > ⚠️ La cadena actual apunta al equipo `DESKTOP-4C7J89I`. Cada desarrollador debe ajustarla (ver [deuda técnica](#94-deuda-técnica-y-riesgos)).
4. **Permisos en SQL Server**: el script `PS07C3/Clases/GrantAccess.sql` otorga `db_datareader`/`db_datawriter` a la cuenta de Windows.
   > ⚠️ El script usa el nombre de base de datos `PS07C3`, pero la aplicación se conecta a `DBPOSS`. Ajuste el nombre antes de ejecutarlo.
5. **Compilar y ejecutar** (`F5`). El punto de entrada es `Program.Main()`, que abre `frmLogin`.

Compilación por línea de comandos:

```powershell
msbuild PS07C3\PS07C3.csproj /p:Configuration=Debug
```

---

## 3. Estructura del proyecto

```
PS07C3/
├── PS07C3.slnx                     Solución
├── README.md                       Este documento
└── PS07C3/
    ├── Program.cs                  Punto de entrada → frmLogin
    ├── App.config                  Runtime .NET 4.7.2
    ├── packages.config             iTextSharp, BouncyCastle
    │
    ├── Formulario/                 ── CAPA DE PRESENTACIÓN ──
    │   ├── frmLogin                Autenticación
    │   ├── frmMenu                 Menú principal + permisos
    │   ├── frmCategorias           Mantenimiento maestro-detalle de categorías
    │   ├── frmProductos            Consulta de productos (MVP con IArticuloView)
    │   ├── frmVEN*                 Ventanas emergentes de búsqueda (lookups)
    │   ├── frmPOS, frmCajas,       Esqueletos (sin implementar)
    │   │   frmCajasMvto
    │   └── frmArticulos            ⚠️ No incluido en el .csproj (código legado)
    │
    ├── Controller/                 ── CAPA DE CONTROL / SERVICIOS ──
    │   ├── ArticuloController.cs   Presenter de frmProductos (MVP)
    │   └── CategoriasController.cs CRUD + transacción de categorías
    │
    ├── Data/
    │   └── LoginController.cs      Acceso a USUARIO e INFOCIA
    │
    ├── Modelo/                     ── ENTIDADES ──
    │   ├── LoginModel.cs           LoginModel, InfoCiaModel
    │   ├── CategoriaModel.cs       CategoriaModel, CategoriaSubModel
    │   ├── IArticulos.cs           Interfaz IArticuloView (contrato de la vista)
    │   └── ArticuloModel.cs        ArticuloModel + ArticuloRepositorio (⚠️ sin uso)
    │
    ├── Clases/                     ── UTILIDADES TRANSVERSALES ──
    │   ├── cnn.cs                  Cadena de conexión + estado de sesión global
    │   ├── Articulo.cs             Entidades Articulo/SucursalStock/Oferta + ArticuloRepository
    │   ├── Buscar.cs / Busco.cs    Consultas puntuales estáticas (secuencias, nombres)
    │   ├── Txt.cs                  Helpers de captura (Enter → siguiente, sólo números)
    │   ├── ConvertImagen.cs        byte[] ⇄ Image
    │   ├── Diseno.cs               Sistema de diseño (Estilo, MenuModerno, tabCtrl)
    │   ├── ruta.cs                 Ruta de imagen por defecto
    │   └── GrantAccess.sql         Script de permisos SQL
    │
    └── s/                          Guiones de presentación del proyecto (texto)
```

---

## 4. Arquitectura

### 4.1 Visión general

PS07C3 es una aplicación **monolítica de dos niveles (cliente pesado + base de datos)**. El cliente WinForms se conecta directamente a SQL Server. No existe un servidor de aplicaciones ni una API intermedia.

Internamente el código sigue una **arquitectura en capas lógicas** dentro de un único ensamblado (`PS07C3.exe`):

```mermaid
flowchart TB
    subgraph P["Capa de Presentación (Formulario/)"]
        L[frmLogin]
        M[frmMenu]
        C[frmCategorias]
        PR[frmProductos]
        V[frmVEN* lookups]
    end

    subgraph CT["Capa de Control (Controller/, Data/)"]
        LC[LoginController]
        CC[CategoriasController]
        AC[ArticuloController]
    end

    subgraph DA["Capa de Acceso a Datos"]
        AR[ArticuloRepository<br/>Clases/Articulo.cs]
        BU[Buscar / Busco<br/>helpers estáticos]
    end

    subgraph X["Transversal (Clases/)"]
        CN[(cnn<br/>conexión + sesión)]
        ES[Estilo / MenuModerno<br/>sistema de diseño]
        TX[Txt, ConvertImage]
    end

    DB[(SQL Server<br/>DBPOSS)]

    L --> LC
    M -->|SQL directo| DB
    C --> CC
    C --> BU
    PR <-->|IArticuloView| AC
    AC --> AR
    V -->|SQL directo| DB
    LC --> DB
    CC --> DB
    AR --> DB
    BU --> DB

    P -.-> ES
    P -.-> TX
    CT -.-> CN
    DA -.-> CN
```

### 4.2 Patrones de diseño identificados

| Patrón | Dónde | Descripción |
|---|---|---|
| **MVP — Vista pasiva** | `frmProductos` + `ArticuloController` + `IArticuloView` | El formulario implementa la interfaz `IArticuloView`; el controlador (presenter) recibe la vista por constructor, consulta el repositorio y le "empuja" los datos (`MostrarArticulos`, `MostrarExistencias`, `LimpiarDetalles`…). Es el módulo **mejor desacoplado** del proyecto. |
| **Repository** | `ArticuloRepository` (`Clases/Articulo.cs`) | Encapsula el SQL de productos, existencias y ofertas, y devuelve objetos de dominio (`Articulo`, `SucursalStock`, `Oferta`). |
| **Controller como servicio / DAO** | `CategoriasController`, `LoginController` | A pesar del nombre "Controller", funcionan como **objetos de acceso a datos**: reciben/retornan modelos y ejecutan SQL. |
| **Unit of Work (transacción)** | `CategoriasController.GuardarCategoriaCompleta` | Cabecera + borrado de detalle + reinserción de detalle dentro de una sola `SqlTransaction` con `Commit`/`Rollback`. |
| **Borrado lógico (soft delete)** | Categorías (`Activo = 0`), Productos (`ESTATUS = 0`) | Los registros no se eliminan físicamente; se desactivan. |
| **Estado global de sesión** | `cnn` (campos `static`) | Usuario, sucursal y datos de la compañía disponibles para cualquier formulario tras el login. |
| **Lookup dialog** | `frmVENSUPLIDOR`, `frmVENSUCURSAL`, `frmVENCATEGORIAS`… | Ventana modal de búsqueda que devuelve la selección mediante campos públicos `EData`, `var1`, `var2`. |
| **Table-driven authorization** | `frmMenu.AplicarPermiso` | Habilita/deshabilita opciones del `MenuStrip` según la tabla `UsuarioPermisos`, emparejando por `ToolStripMenuItem.Name`. |
| **Secuencias de numeración** | `Buscar/Busco.BuscaUltimoNumero` + tabla `SECUENCIAS` | Contador por tipo de documento (`4` = artículos, `20` = categorías). |

### 4.3 Seguridad de acceso a datos

- **Todas** las consultas usan **parámetros** (`@A1`, `@ID`, …) — no hay concatenación de entrada del usuario en SQL, por lo que el proyecto está protegido contra **inyección SQL**.
- Las conexiones se abren por operación y se liberan con `using` (patrón *connection-per-operation*, aprovechando el pool de ADO.NET).
- Autenticación con SQL Server mediante **seguridad integrada de Windows** (sin credenciales en el código).

---

## 5. Flujo de la aplicación

### 5.1 Ciclo de vida de la sesión

```mermaid
sequenceDiagram
    actor U as Usuario
    participant L as frmLogin
    participant LC as LoginController
    participant S as cnn (sesión)
    participant M as frmMenu
    participant DB as SQL Server

    U->>L: Escribe usuario (Enter / Tab)
    L->>LC: GetUser(usuario)   [evento Leave]
    LC->>DB: SELECT CLAVE, SUCURSAL, NOMBRE FROM USUARIO WHERE ACTIVO=1 AND USERS=@u
    DB-->>LC: fila / vacío
    LC-->>L: LoginModel | null
    L->>LC: BuscarInfoCia()
    LC->>DB: SELECT ... FROM INFOCIA WHERE IDINFOCIA=1
    L->>S: guarda usuario, nombre, sucursal, RNC, compañía…

    U->>L: Escribe contraseña + Enter
    L->>L: compara clave
    alt clave correcta
        L->>L: Hide()
        L->>M: ShowDialog()
        M->>DB: SELECT OpcionMenu, Habilitado FROM UsuarioPermisos WHERE USERS=@u
        M->>M: AplicarPermiso() recursivo sobre el MenuStrip
        U->>M: Usa los módulos…
        U->>M: Esc / "Cerrar sesión"
        M-->>L: Close()
        L->>L: limpia contraseña, Show()
    else clave incorrecta
        L-->>U: "Usuario o contraseña incorrectos"
    end
```

### 5.2 Mapa de navegación

```mermaid
flowchart LR
    Login[frmLogin] -->|credenciales válidas| Menu[frmMenu]

    Menu -->|Inventario › Categorías| Cat[frmCategorias]
    Menu -->|Inventario › Consulta Inventario| Prod[frmProductos]
    Menu -->|Punto de venta › Apertura de Caja| CM[frmCajasMvto 🚧]
    Menu -->|Punto de venta › Caja| Caj[frmCajas 🚧]
    Menu -->|Configuración › Cerrar sesión| Login

    Prod -->|botón Suplidor| VSup[frmVENSUPLIDOR]
```

🚧 = formulario vacío (sólo `InitializeComponent`). Las opciones restantes del menú (Usuario, Información de la compañía, Tipo Documento, Sucursales, Cierre de Caja, Reporte de Venta, Movimientos, Alimentos y Bebidas, Consulta por Sucursal) **aún no tienen implementación**.

---

## 6. Módulos funcionales

### 6.1 Autenticación — `frmLogin`

| Aspecto | Detalle |
|---|---|
| Archivos | `Formulario/frmLogin.cs`, `Data/LoginController.cs`, `Modelo/LoginModel.cs` |
| Tablas | `USUARIO`, `INFOCIA` |

**Lógica:**
1. Al salir del campo usuario (`Leave`) se llama a `getUser()`, que **reinicia** el estado (`ExisteData = false`, clave vacía) y consulta el usuario **activo**.
2. Si existe, se cargan en `cnn` los datos de sesión y la información de la compañía (RNC, nombre, dirección, teléfono, correo, cliente contado).
3. `btnEnter` valida campos vacíos, vuelve a consultar si es necesario y compara la contraseña.
4. Si es correcta, oculta el login y abre `frmMenu` en modo modal; al cerrar el menú se limpia la contraseña y el login vuelve a mostrarse (**cerrar sesión**).

**Teclado:** `Enter` en usuario → pasa a contraseña · `Enter` en contraseña → Entrar · `Esc` → salir de la aplicación.

**UI:** ventana sin borde con fondo degradado, tarjeta central redondeada con sombra, campos con *placeholder* y estado de foco, botón "Mostrar/Ocultar" contraseña y reloj en vivo.

### 6.2 Menú principal y autorización — `frmMenu`

| Aspecto | Detalle |
|---|---|
| Archivos | `Formulario/frmMenu.cs` |
| Tablas | `UsuarioPermisos (USERS, OpcionMenu, Habilitado)` |

**Lógica de permisos (`AplicarPermiso` → `AplicaPermisoMenuItem`):**

```
para cada opción del menú (recursivo en submenús):
    buscar fila en UsuarioPermisos donde OpcionMenu = opcion.Name
    si existe → opcion.Enabled = Habilitado
    si NO existe → se deja como está (habilitada)
```

> **Importante:** los permisos se asocian por el **nombre interno** del control (p. ej. `categoriasToolStripMenuItem`). **Renombrar un `ToolStripMenuItem` rompe su permiso.**
>
> **Política por defecto: permitir.** Una opción sin fila en `UsuarioPermisos` queda habilitada.

**UI:** barra de menú oscura (`Estilo.MenuModerno`), encabezado con nombre de la compañía + sucursal, fecha/hora en vivo, tarjeta de bienvenida centrada y barra de estado con usuario y sucursal.

### 6.3 Categorías y subcategorías — `frmCategorias`

| Aspecto | Detalle |
|---|---|
| Archivos | `Formulario/frmCategorias.cs`, `Controller/CategoriasController.cs`, `Modelo/CategoriaModel.cs`, `Clases/Buscar.cs` |
| Tablas | `Categorias`, `Categorias_Sub`, `SECUENCIAS (ID = 20)` |
| Patrón | Formulario **maestro-detalle** (cabecera + `DataGridView` de subcategorías) |

**Lógica:**
1. **Al cargar**, propone el siguiente código con `Buscar.BuscaUltimoNumero("20")` (`CONTADOR + 1`).
2. **Al salir del código** se busca la categoría activa; si existe se carga la cabecera y sus subcategorías (`ExisteData = true` → modo edición).
3. **Detalle:** se capturan código y nombre de la subcategoría; `btnInserta` valida que no se repita en la grilla. Doble clic en una fila → editar (la saca de la grilla y la pone en los campos).
4. **Guardar** (`GuardarCategoriaCompleta`) — **transaccional**:
   ```
   BEGIN TRAN
     INSERT o UPDATE Categorias           (según ExisteData)
     DELETE Categorias_Sub WHERE IDCATEGORIA = @id
     INSERT Categorias_Sub  (por cada fila de la grilla)
   COMMIT  /  ROLLBACK ante cualquier error
   ```
   Estrategia **"borrar y reinsertar"** del detalle: simple y consistente para catálogos pequeños.
5. **Borrar** → borrado lógico (`Activo = 0`) previa confirmación.

### 6.4 Productos — `frmProductos` (MVP)

| Aspecto | Detalle |
|---|---|
| Archivos | `Formulario/frmProductos.cs`, `Controller/ArticuloController.cs`, `Modelo/IArticulos.cs`, `Clases/Articulo.cs` |
| Tablas | `PRODUCTOS`, `Categorias`, `PROVEEDORES`, `StockSucursal`, `SUCURSALES`, `ARTICULOS_OFERTAS`, `SECUENCIAS (ID = 4)` |

```mermaid
classDiagram
    class IArticuloView {
        <<interface>>
        +MostrarArticulos(List~Articulo~)
        +MostrarExistencias(List~SucursalStock~)
        +MostrarOfertas(List~Oferta~)
        +MostrarUnArticulo(Articulo)
        +LimpiarDetalles()
        +LimpiarFormulario()
    }
    class frmProductos
    class ArticuloController {
        -IArticuloView _view
        -ArticuloRepository _repositorio
        +EjecutarBusqueda(texto)
        +CargarDetallesArticulo(id)
        +BuscarUnArticulo(id) bool
    }
    class ArticuloRepository {
        +BuscarTodos(texto)
        +ObtenerUnArticulo(id)
        +ObtenerExistencias(id)
        +ObtenerOfertas(id)
    }
    IArticuloView <|.. frmProductos
    frmProductos --> ArticuloController : delega eventos
    ArticuloController --> IArticuloView : actualiza
    ArticuloController --> ArticuloRepository
```

**Lógica:**
- **Búsqueda** por nombre (`LIKE '%texto%'`) → grilla de artículos; se cargan automáticamente existencias y ofertas del **primer** resultado. Doble clic en otro artículo → recarga sus detalles y su código de barras.
- **Ficha:** al salir del código se carga el artículo completo (precios A–E, impuesto, código de barras, foto, reorden, suplidor).
- **Código de barras Code128** generado con iTextSharp y dibujado en un `Bitmap` con el texto debajo.
- **Captura numérica:** `Txt.SoloNumerosConDecimal` + `Txt.FormatearDecimal` (formato `N2`) en los precios.
- **Suplidor:** abre `frmVENSUPLIDOR` y recibe la selección.
- **Estado actual:** sólo **consulta**. El alta, la edición y el borrado de artículos existían en `frmArticulos.cs`, que **no forma parte de la compilación**.

### 6.5 Ventanas de búsqueda — `frmVEN*`

| Formulario | Tabla consultada | Alcanzable hoy |
|---|---|---|
| `frmVENSUPLIDOR` | `PROVEEDORES` | ✅ desde `frmProductos` |
| `frmVENSUCURSAL` | `SUCURSALES` | ❌ sólo desde `frmArticulos` (excluido) |
| `frmVENCATEGORIAS` | `CATEGORIAS` | ❌ |
| `frmVENSUBCATEGORIAS` | `CATEGORIAS_SUB` | ❌ |
| `frmVENSUBCATESP` | `CATEGORIAS_SUB_ESPECIFICA` | ❌ |

Contrato común: el formulario que llama hace `ShowDialog()` y luego lee `EData` (¿se seleccionó algo?), `var1` (código) y `var2` (descripción).

### 6.6 Utilidades transversales

| Clase | Responsabilidad |
|---|---|
| `cnn` | Cadena de conexión y **estado de sesión** (`miUsuario`, `miNombre`, `miSucursal`, `miRnc`, `miRNCnombre`, `miDireccion`, `miTelefono`, `miCorreo`, `miCteContado`, `miCaja`). |
| `Txt` | `Avanza` (Enter → siguiente control si no está vacío), `SoloNumerosConDecimal`, `FormatearDecimal`. |
| `Buscar` / `Busco` | Consultas puntuales: siguiente número de secuencia, nombre de suplidor/categoría/subcategoría/sucursal, actualización de contador. |
| `ConvertImage` | Conversión `byte[]` ⇄ `Image` para la foto del producto (columna `FOTO`). |
| `Estilo` | Sistema de diseño (ver sección 8). |

---

## 7. Modelo de datos

> Inferido a partir de las consultas SQL del código (no hay scripts DDL en el repositorio).

```mermaid
erDiagram
    USUARIO ||--o{ USUARIOPERMISOS : "tiene"
    USUARIO }o--|| SUCURSALES : "pertenece a"
    CATEGORIAS ||--o{ CATEGORIAS_SUB : "agrupa"
    CATEGORIAS ||--o{ PRODUCTOS : "clasifica"
    PROVEEDORES ||--o{ PRODUCTOS : "suministra"
    PRODUCTOS ||--o{ STOCKSUCURSAL : "existencia"
    SUCURSALES ||--o{ STOCKSUCURSAL : "almacena"
    PRODUCTOS ||--o{ ARTICULOS_OFERTAS : "tiene"
```

| Tabla | Columnas usadas por la aplicación | Notas |
|---|---|---|
| `USUARIO` | `USERS`, `CLAVE`, `NOMBRE`, `SUCURSAL`, `ACTIVO` | Clave en texto plano |
| `UsuarioPermisos` | `USERS`, `OpcionMenu`, `Habilitado` | `OpcionMenu` = `Name` del `ToolStripMenuItem` |
| `INFOCIA` | `IDINFOCIA`, `RNC`, `CIANOMBRE`, `DIRECCION`, `CORREO`, `TELEFONO`, `CLIENTECONTADO` | Se usa la fila `IDINFOCIA = 1` |
| `Categorias` | `CategoriaID`, `CategoriaNombre`, `Descripcion`, `Activo` | Borrado lógico |
| `Categorias_Sub` | `IDCATEGORIA`, `SUBCATEGORIA`, `NOMBRE`, `ESTATUS` | Detalle de categorías |
| `CATEGORIAS_SUB_ESPECIFICA` | `CategoriaId`, … | Sólo la usa `frmVENSUBCATESP` |
| `PRODUCTOS` | `IDPRODUCTO`, `PRODUCTONOMBRE`, `COSTO`, `PRECIOA`…`PRECIOE`, `IMPUESTO`, `STOCK`, `BARCODE`, `FOTO`, `REORDEN`, `SUPLIDORID`, `CategoriaID`, `ESTATUS`, `PrecioPorUnidad` | 5 niveles de precio · borrado lógico |
| `PROVEEDORES` | `IDPROVEEDOR`, `NOMBREEMPRESA` | |
| `SUCURSALES` | `IDSUCURSAL`, `NOMBREDESUCURSAL` | |
| `StockSucursal` | `IDPRODUCTO`/`PRODUCTOID`, `IDALMACEN`/`SUCURSALID`, `CANTIDAD` | ⚠️ El código usa **dos juegos de nombres** de columnas distintos |
| `ARTICULOS_OFERTAS` | `IDPRODUCTO`, `OfertaCantPorCompra`, `CantidadOfertada`, `FechaDesde`, `FechaFin`, `PrecioOferta`, `Descuento` | |
| `SECUENCIAS` | `ID`, `CONTADOR` | `4` = artículos · `20` = categorías |

---

## 8. Sistema de diseño (UI)

Centralizado en `Clases/Diseno.cs` para que todos los formularios compartan la misma apariencia.

### Paleta principal

| Rol | Color | RGB |
|---|---|---|
| Primario (acciones, foco) | Azul | `37, 99, 235` |
| Secundario (degradado) | Violeta | `124, 58, 237` |
| Barra de menú / pie | Slate 800 | `30, 41, 59` |
| Fondo de contenido | Slate 100 | `241, 245, 249` |
| Texto principal | Slate 900 | `15, 23, 42` |
| Texto secundario | Slate 500 | `100, 116, 139` |

### Componentes reutilizables

| API | Qué hace |
|---|---|
| `Estilo.Botons.EstiloBoton(btn, color, texto, negrita)` | Botón plano redondeado con estados hover/foco |
| `Estilo.MenuModerno.Aplicar(menuStrip)` | Menú oscuro con submenús blancos y resaltado azul |
| `Estilo.Redondear(control, radio)` | Recorta un control con esquinas redondeadas |
| `Estilo.DibujarSombra(g, rect, radio)` | Sombra difusa tipo `box-shadow` |
| `Estilo.RutaRedondeada(rect, radio)` | `GraphicsPath` redondeado para dibujo personalizado |
| `Estilo.AplicarEstiloGrid(dgv)` | Estilo uniforme de `DataGridView` |
| `Estilo.AgregarSombra(parent, control)` | Sombra simple desplazada |
| `tabCtrl.EstiloTabControl.Aplicar(tab)` | Pestañas redondeadas con hover y línea activa |
| `Estilo.Colors.*` | Colores semánticos para guardar, limpiar, borrar, salir, editar y buscar |

---

## 9. Evaluación arquitectónica

### 9.1 Calificación general

| Dimensión | Nota | Comentario |
|---|:---:|---|
| Organización del código | 🟡 | Hay carpetas por capa, pero algunas clases no están en la carpeta de su rol (un "Controller" en `Data/`, un repositorio en `Clases/` y otro en `Modelo/`). |
| Separación de responsabilidades | 🟡 | `frmProductos` (MVP) es un buen ejemplo; `frmMenu` y los `frmVEN*` ejecutan SQL directamente desde la vista. |
| Seguridad | 🔴 | Contraseñas en texto plano; política de permisos "permitir por defecto". |
| Integridad de datos | 🟢 | SQL parametrizado, transacción en categorías, borrado lógico. |
| Configurabilidad | 🔴 | Cadena de conexión y rutas fijas en el código, con nombres de máquina y usuario. |
| Mantenibilidad | 🟡 | Hay código duplicado (`Buscar`/`Busco`, dos repositorios de artículos), código muerto y manejadores vacíos. |
| Experiencia de usuario | 🟢 | Navegación completa por teclado y sistema de diseño unificado. |
| Pruebas | 🔴 | No hay proyecto de pruebas. |

### 9.2 Fortalezas

1. **SQL 100 % parametrizado**: no hay riesgo de inyección SQL.
2. **Uso correcto de `using`** para conexiones, comandos y lectores.
3. **Transacción explícita** en la operación maestro-detalle de categorías.
4. **MVP con interfaz** en productos: la lógica de `ArticuloController` puede probarse con una vista simulada.
5. **Borrado lógico**: se conserva el historial.
6. **Permisos por opción de menú** guardados en la base de datos: se cambian sin recompilar.
7. **Flujo de captura optimizado para teclado** (Enter avanza, F4 abre búsquedas, Esc cierra), adecuado para un punto de venta.
8. **Sistema de diseño centralizado** en `Diseno.cs`.

### 9.3 Errores funcionales detectados

| # | Severidad | Ubicación | Problema | Efecto |
|---|:---:|---|---|---|
| B1 | 🔴 Alta | `frmCategorias.btnGuardar_Click` | Al crear una categoría **no se incrementa** `SECUENCIAS (ID=20)` | La siguiente categoría propone el **mismo código** y la inserción falla (o se repite el código si no hay llave primaria) |
| B2 | 🟠 Media | `StockSucursal` en `Articulo.cs` vs `ArticuloModel.cs` | Se usan columnas `IDPRODUCTO/IDALMACEN` en un lugar y `PRODUCTOID/SUCURSALID` en otro | Uno de los dos juegos de consultas fallará contra la base de datos real |
| B3 | 🟠 Media | `frmCategorias.Designer.cs` | `btnCategoria.Click → btnArticulo_Click` y `btnSubCategoria.Click → btnSucursal_Click` (ambos vacíos) | F4 y los botones de búsqueda no hacen nada; `btnSubCategoria_Click` existe pero no está conectado |
| B4 | 🟡 Baja | `frmProductos.txtArticulo_KeyDown` | Ejecuta `btnArticulo.PerformClick()` con **cualquier** tecla | No tiene efecto hoy (el botón no tiene manejador), pero lo más probable es que la intención fuera reaccionar sólo a F4 |
| B5 | 🟡 Baja | `frmVENSUPLIDOR` | `btnLimpiar` y `btnSalir` vacíos | Los botones no responden |
| B6 | 🟡 Baja | `frmMenu` | `pOSSToolStripMenuItem_Click` no tiene opción de menú asociada | `frmPOS` es inalcanzable |

### 9.4 Deuda técnica y riesgos

| # | Riesgo | Detalle | Recomendación |
|---|---|---|---|
| R1 | 🔴 **Contraseñas en texto plano** | `USUARIO.CLAVE` se compara directamente | Guardar un **hash con sal** (PBKDF2 con `Rfc2898DeriveBytes`, ya disponible en .NET 4.7.2) |
| R2 | 🔴 **Configuración fija en el código** | `cnn.db` (máquina `DESKTOP-4C7J89I`), `cnn.rutaImagen`, `ruta.ImagenPorDefinicion` (usuario `Usuario`, distinto de `Administrador`) | Mover a `App.config` → `<connectionStrings>` / `<appSettings>` y leer con `ConfigurationManager` |
| R3 | 🟠 **Estado global mutable** | `cnn` expone campos `public static` modificables desde cualquier lugar | Encapsular en una clase `Sesion` con propiedades de sólo lectura y un método `Iniciar(...)` |
| R4 | 🟠 **Duplicación** | `Buscar` ≈ `Busco`; `ArticuloRepository` (`Clases/`) ≈ `ArticuloRepositorio` (`Modelo/`, sin uso); `Articulo` ≈ `ArticuloModel` | Unificar en un solo repositorio por entidad |
| R5 | 🟠 **Código muerto** | `frmArticulos.cs` (1 348 líneas, fuera del `.csproj`), `PS07C3/frmCategorias.Designer.cs` (copia en la raíz), `PS07C3/frmVENSUPLIDOR.resx` (copia en la raíz), carpetas vacías `Reporte/` y `Ventana/` | Decidir: integrar la parte CRUD de `frmArticulos` en `frmProductos` o eliminarlo |
| R6 | 🟠 **SQL en la vista** | `frmMenu.ObtenerPermisos` y los `frmVEN*` | Mover a repositorios (`PermisoRepository`, `ProveedorRepository`, …) |
| R7 | 🟡 **Nombres** | Los "Controller" son en realidad DAO; hay mezcla de español e inglés (`GetUser`, `BuscarInfoCia`) y de mayúsculas/minúsculas (`cnn`, `ruta`) | Adoptar la convención de la sección 11 |
| R8 | 🟡 **Tipos numéricos** | Los montos usan `double` | Usar `decimal` para dinero (evita errores de redondeo) |
| R9 | 🟡 **Permisos "permitir por defecto"** | Una opción sin fila en `UsuarioPermisos` queda habilitada | Cambiar a "denegar por defecto" para las opciones sensibles |
| R10 | 🟡 **Inconsistencias del script SQL** | `GrantAccess.sql` usa la base `PS07C3` y la app usa `DBPOSS` | Alinear el nombre y versionar también el DDL de las tablas |
| R11 | 🟡 **Sin pruebas** | — | Crear `PS07C3.Tests` (MSTest/xUnit) empezando por `ArticuloController` con una `IArticuloView` simulada |

---

## 10. Hoja de ruta recomendada

### Fase 1 — Estabilizar (corto plazo)
- [ ] Corregir **B1** (incrementar la secuencia de categorías dentro de la misma transacción).
- [ ] Confirmar el esquema real de `StockSucursal` y unificar las consultas (**B2**).
- [ ] Conectar `btnSubCategoria_Click` y la búsqueda de categoría en `frmCategorias` (**B3**).
- [ ] Mover la cadena de conexión y las rutas a `App.config` (**R2**).
- [ ] Alinear `GrantAccess.sql` con `DBPOSS` y añadir al repositorio un script `schema.sql` con el DDL.

### Fase 2 — Ordenar la arquitectura (mediano plazo)
- [ ] Unificar `Buscar`/`Busco` y los dos repositorios de artículos (**R4**).
- [ ] Integrar el CRUD de artículos en `frmProductos` (siguiendo el patrón MVP ya existente) y eliminar `frmArticulos.cs` (**R5**).
- [ ] Crear repositorios para permisos, proveedores, sucursales y categorías; sacar el SQL de las vistas (**R6**).
- [ ] Reemplazar `cnn` por una clase `Sesion` (**R3**).
- [ ] Reorganizar las carpetas así:
  ```
  Presentacion/   (Formularios + Vistas IxxxView)
  Controladores/  (Presenters)
  Datos/          (Repositorios + ConexionFactory)
  Modelos/        (Entidades)
  Comun/          (Estilo, Txt, Sesion, ConvertImage)
  ```

### Fase 3 — Seguridad y calidad
- [ ] Contraseñas con hash y sal (**R1**) y una pantalla de mantenimiento de usuarios.
- [ ] Permisos "denegar por defecto" (**R9**).
- [ ] Usar `decimal` para montos (**R8**).
- [ ] Proyecto de pruebas unitarias (**R11**).

### Fase 4 — Funcionalidad pendiente
- [ ] Punto de venta (`frmPOS`): facturación, aplicación de ofertas y descuento de stock por sucursal.
- [ ] Apertura y cierre de caja (`frmCajasMvto`, `frmCajas`).
- [ ] Reportes de ventas (la dependencia iTextSharp ya permite exportar a PDF).
- [ ] Mantenimientos: Usuarios, Información de la compañía, Tipos de documento, Sucursales.

---

## 11. Convenciones para contribuir

| Elemento | Convención | Ejemplo |
|---|---|---|
| Formularios | `frm` + PascalCase | `frmCategorias` |
| Ventanas de búsqueda | `frmVEN` + ENTIDAD | `frmVENSUPLIDOR` |
| Controles | prefijo húngaro corto | `txtNombre`, `btnGuardar`, `lblTitulo`, `dgv`, `pnlCard` |
| Clases y métodos | PascalCase, en español | `CategoriasController.GuardarCategoriaCompleta` |
| Campos privados | `_camelCase` | `_controller`, `_repositorio` |
| SQL | Siempre con parámetros `@Nombre`; nunca concatenar entrada del usuario | `WHERE USERS = @USUARIO` |
| Conexiones | Una por operación, siempre dentro de `using` | — |
| Estilo visual | Usar `Estilo.*` de `Diseno.cs`; no definir colores sueltos en los formularios | `Estilo.Botons.EstiloBoton(...)` |
| Permisos | **No renombrar** `ToolStripMenuItem` existentes; las opciones nuevas se registran en `UsuarioPermisos` con su `Name` | — |
| Commits | Mensaje en imperativo que describa el cambio | `Agrega CRUD de artículos a frmProductos` |

**Al modificar el proyecto, actualice este README:**
- ¿Nuevo formulario o módulo? → secciones 3, 5.2 y 6.
- ¿Nueva tabla o columna? → sección 7.
- ¿Se corrigió un error o riesgo? → márquelo en las secciones 9.3/9.4 y 10.
- Registre siempre el cambio en la sección 12.

---

## 12. Bitácora de cambios

| Fecha | Cambio |
|---|---|
| 2026-09-13 | Creación del proyecto y estructura inicial. |
| 2026-09-21 → 2026-09-23 | Fecha y hora en el login; corrección de errores. |
| — | `frmProductos`, `ArticuloController`, `IArticuloView` (MVP de productos). |
| — | Ventana de búsqueda de suplidores (`frmVENSUPLIDOR`); corrección de `ConvertImagen`. |
| 2026-11-09 | **Rediseño visual de `frmLogin`** con estilo web: ventana sin borde, degradado, tarjeta con sombra, *placeholders*, mostrar/ocultar contraseña y reloj en vivo. Se conectaron los eventos que faltaban (Load, Enter, Esc). Corregido: al cambiar de usuario se seguía validando contra la clave del usuario anterior. |
| 2026-11-09 | **Rediseño de `frmMenu`**: menú oscuro (`Estilo.MenuModerno`), encabezado, tarjeta de bienvenida y barra de estado. Conectados el reloj, Esc, "Cerrar sesión", "Caja" y "Apertura de Caja". El login se oculta durante la sesión y la contraseña se limpia al volver. |
| 2026-11-09 | Nuevos helpers compartidos en `Diseno.cs`: `RutaRedondeada`, `Redondear`, `DibujarSombra`, `MenuModerno`. |
| 2026-11-09 | Creación de este documento de arquitectura. |
