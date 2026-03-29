# StepStore - Plataforma E-Commerce de Calzado
## ASP.NET MVC 5 · .NET Framework 4.8.1 · Entity Framework 6

**Proyecto Académico - Tecnológica del Oriente**
Ing. Carlos Carrascal Avendaño

---

## ✅ REQUISITOS PREVIOS

- Visual Studio 2022 (Community, Professional o Enterprise)
- .NET Framework 4.8.1 (incluido en VS2022)
- SQL Server Express LocalDB (incluido en VS2022)
- NuGet Package Manager (incluido en VS2022)

---

## 🚀 PASOS PARA EJECUTAR EL PROYECTO

### 1. Abrir la solución
```
Doble clic en: StepStore.sln
```

### 2. Restaurar paquetes NuGet
```
Clic derecho en la solución → "Restore NuGet Packages"
```
Esto instalará automáticamente:
- Microsoft.AspNet.Mvc 5.2.9
- EntityFramework 6.4.4
- Bootstrap 5.2.3
- jQuery 3.6.4
- Newtonsoft.Json 13.0.3

### 3. Compilar el proyecto
```
Ctrl+Shift+B  o  Menú Build → Build Solution
```

### 4. Ejecutar
```
F5  o  Ctrl+F5
```

Al iniciar por primera vez, Entity Framework creará automáticamente la base de datos
`StepStore.mdf` en la carpeta `App_Data` con todos los datos de prueba.

---

## 👥 CUENTAS DE PRUEBA

| Rol | Email | Contraseña |
|-----|-------|-----------|
| **Administrador** | admin@stepstore.com | admin123 |
| **Cliente** | carlos@demo.com | demo123 |

---

## 📁 ESTRUCTURA DEL PROYECTO

```
StepStore/
├── App_Start/
│   ├── BundleConfig.cs       # Agrupación de archivos estáticos
│   ├── FilterConfig.cs       # Filtros globales MVC
│   └── RouteConfig.cs        # Configuración de rutas
│
├── Controllers/              # PATRÓN MVC - Controladores
│   ├── AccountController.cs  # Módulo Autenticación
│   ├── AdminController.cs    # Módulo Administrativo
│   ├── CartController.cs     # Módulo Carrito
│   ├── CatalogController.cs  # Módulo Catálogo
│   ├── CheckoutController.cs # Módulo Pagos/Checkout
│   └── HomeController.cs     # Página principal
│
├── Models/                   # PATRÓN MVC - Modelos (Entity Framework)
│   ├── ApplicationDbContext.cs  # DbContext + Seed Data
│   ├── Usuario.cs
│   ├── Producto.cs
│   └── Pedido.cs             # Pedido + ItemPedido + ItemCarrito + Inventario
│
├── Repositories/             # PATRÓN REPOSITORY
│   ├── IProductoRepository.cs
│   ├── ProductoRepository.cs
│   ├── IPedidoRepository.cs
│   ├── PedidoRepository.cs
│   ├── IUsuarioRepository.cs
│   └── UsuarioRepository.cs
│
├── Services/                 # SERVICIOS + PATRÓN STRATEGY
│   ├── CarritoService.cs     # Gestión carrito en sesión
│   ├── PagoService.cs        # Contexto Strategy de pago
│   └── IStrategy/
│       ├── IPagoStrategy.cs           # Interfaz Strategy
│       └── ContraEntregaStrategy.cs   # Implementación concreta
│
├── ViewModels/               # ViewModels (desacoplamiento Vista-Modelo)
│   └── LoginViewModel.cs     # Todos los ViewModels en un solo archivo
│
├── Views/                    # PATRÓN MVC - Vistas Razor
│   ├── Shared/
│   │   ├── _Layout.cshtml    # Layout principal
│   │   └── Error.cshtml
│   ├── Account/              # Login, Register
│   ├── Catalog/              # Index (catálogo), Details (producto)
│   ├── Cart/                 # Index (carrito)
│   ├── Checkout/             # Index, Confirmacion, Historial
│   └── Admin/                # Dashboard, Productos, Pedidos, CRUD
│
├── Content/css/
│   └── site.css              # Estilos personalizados (tema oscuro)
│
├── Scripts/
│   └── site.js               # JavaScript personalizado
│
├── App_Data/
│   └── StepStore.mdf         # BD SQL Server LocalDB (auto-generada)
│
├── Global.asax.cs            # Inicialización de la app
├── Web.config                # Configuración + cadena de conexión
└── packages.config           # Dependencias NuGet
```

---

## 🏗 PATRONES DE DISEÑO IMPLEMENTADOS

| Patrón | Clase/Archivo | Descripción |
|--------|--------------|-------------|
| **MVC** | Controllers/ + Models/ + Views/ | Separación en 3 capas |
| **Repository** | Repositories/*.cs | Abstracción de acceso a datos |
| **Singleton** | ApplicationDbContext.Create() | Una instancia por request |
| **Factory** | UserFactory en ApplicationDbContext.cs | Creación estandarizada de objetos |
| **Strategy** | Services/IStrategy/ | Métodos de pago intercambiables |
| **Arquitectura en Capas** | Toda la solución | Presentación → Negocio → Datos |

---

## 📐 MÓDULOS DEL SISTEMA

| Módulo | Controlador | Funcionalidades |
|--------|-------------|----------------|
| **Autenticación** | AccountController | Registro, Login, Logout, FormsAuth |
| **Catálogo** | CatalogController | Listado, Filtros, Detalle de producto |
| **Carrito** | CartController | Agregar, Editar, Eliminar, Vaciar |
| **Pagos** | CheckoutController | Checkout 2 pasos, Contra entrega |
| **Historial** | CheckoutController | Historial de pedidos del usuario |
| **Admin** | AdminController | Dashboard, CRUD Productos, Pedidos |
| **Inventario** | ProductoRepository | Control de stock, alertas bajo stock |

---

## ☁ DESPLIEGUE EN LA NUBE

### Opción 1: Azure App Service (Recomendado)
1. Publicar con Visual Studio → Publish → Azure App Service
2. Crear Azure SQL Database y actualizar cadena de conexión en Web.config

### Opción 2: Somee.com (Gratuito, fácil)
1. Registrarse en somee.com
2. Subir proyecto compilado (bin/ + Views/ + Content/ + Scripts/)
3. Crear base de datos MSSQL en somee y actualizar Web.config

### Opción 3: Railway.app
1. Conectar repositorio GitHub
2. Configurar variables de entorno con la cadena de conexión

### Cadena de conexión para producción (Web.config):
```xml
<add name="StepStoreContext"
     connectionString="Server=TU_SERVIDOR;Database=StepStore;
     User Id=TU_USUARIO;Password=TU_PASSWORD;
     MultipleActiveResultSets=True"
     providerName="System.Data.SqlClient" />
```

---

## 🔒 SEGURIDAD

- **Autenticación**: ASP.NET Forms Authentication con tickets encriptados
- **Contraseñas**: Hash SHA-256 con salt personalizado
- **CSRF**: AntiForgeryToken en todos los formularios POST
- **Autorización**: Atributo `[Authorize]` en rutas protegidas
- **Roles**: Verificación de rol "admin" en AdminController
- **XSS**: Razor escapa automáticamente el HTML
- **SQL Injection**: Entity Framework usa parámetros seguros

---

## 📊 ESCENARIO DE CRECIMIENTO (6 meses)

| Desafío | Solución Arquitectónica |
|---------|------------------------|
| 3x Usuarios | Escalar instancias en Azure + Load Balancer |
| Pagos reales | Agregar PseStrategy, NequiStrategy (Patrón Strategy) |
| App Móvil | Exponer API REST desde los mismos controladores |
| Internacional | i18n + estrategias de pago por región |

---

## 🎓 INFORMACIÓN ACADÉMICA

- **Institución**: Tecnológica del Oriente - IES
- **Docente**: Ing. Carlos Carrascal Avendaño
- **Curso**: Arquitectura de Software / Ingeniería de Software
- **Framework**: ASP.NET MVC 5 con .NET Framework 4.8.1
- **BD**: SQL Server LocalDB (desarrollo) / SQL Server (producción)
