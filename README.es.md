# 📚 Sistema de Gestión de Biblioteca Digital

Aplicación web full-stack para la gestión de materiales de biblioteca, construida con ASP.NET Core. Soporta catalogación, autenticación de usuarios, préstamos, reservas, carga de imágenes y reseñas de materiales.

---

## 🗂️ Tabla de Contenidos

- [Descripción General](#descripción-general)
- [Stack Tecnológico](#stack-tecnológico)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Funcionalidades](#funcionalidades)
- [Requisitos Previos](#requisitos-previos)
- [Configuración de la Base de Datos](#configuración-de-la-base-de-datos)
- [Configuración](#configuración)
- [Ejecutar la Aplicación](#ejecutar-la-aplicación)
- [Puertos por Defecto](#puertos-por-defecto)
- [Arquitectura](#arquitectura)

---

## Descripción General

Este sistema permite al personal de la biblioteca (administradores) y a los usuarios registrados gestionar el ciclo de vida completo de los materiales bibliotecarios — desde la catalogación y gestión de imágenes hasta préstamos, reservas y reseñas. Está compuesto por dos proyectos independientes que se comunican mediante una API REST.

---

## Stack Tecnológico

| Capa          | Tecnología                                         |
|---------------|----------------------------------------------------|
| API Backend   | ASP.NET Core 10.0, Dapper, SQL Server (LocalDB)    |
| Frontend      | ASP.NET Core MVC, Razor Views, Bootstrap 5         |
| Autenticación | Autenticación por sesión, BCrypt.Net-Next           |
| Correo        | MailKit (SMTP de Gmail)                            |
| Docs API      | Swagger / OpenAPI (Swashbuckle)                    |
| Base de Datos | SQL Server LocalDB, Procedimientos Almacenados     |

---

## Estructura del Proyecto

```
Proyecto_PrograAvanzadaWeb/
├── API_Proyecto_PrograAvanzadaWeb/
│   └── API_Proyecto_PrograAvanzadaWeb/
│       ├── Controllers/          # 7 controladores API
│       ├── Repositories/         # 10 repositorios de acceso a datos
│       ├── Services/             # AuthService, EmailService
│       ├── Models/               # Modelos de dominio
│       ├── DTOs/                 # 11 Objetos de Transferencia de Datos
│       ├── Helpers/              # PasswordHelper
│       └── Program.cs
├── Proyecto_PrograAvanzadaWeb/
│   ├── Controllers/              # 7 controladores MVC
│   ├── Services/                 # Servicios HTTP cliente (consumen la API)
│   ├── Models/                   # 20 ViewModels
│   ├── Views/                    # Plantillas Razor por funcionalidad
│   │   ├── Catalogo/
│   │   ├── Prestamos/
│   │   ├── Reserva/
│   │   ├── Resena/
│   │   ├── Usuario/
│   │   └── Shared/
│   ├── Filters/                  # SessionAuthorizeAttribute
│   └── wwwroot/                  # Archivos estáticos
├── DB.sql
├── Tablas_inserts_SPs_catálogo.sql
├── Prestamos Inserts y Procedimientos.sql
├── Reserva.sql
├── Imagen.sql
├── Resena.sql
├── Procedimientos Devolcion Prestamos.sql
└── Manejo Errores.sql
```

---

## Funcionalidades

### 👤 Gestión de Usuarios
- Registro e inicio de sesión con autenticación basada en sesión
- Recuperación de contraseña mediante token enviado por correo (SMTP Gmail)
- Cambio de contraseña
- Control de acceso por roles: **Administrador** y **Usuario**

### 📖 Catálogo de Materiales
- Explorar materiales con filtros por estado y categoría
- Ver detalles del material (título, autor, descripción, disponibilidad)
- Admin: registrar nuevos materiales con código, título y cantidad
- Admin: editar la información de los materiales
- Estados del material: Disponible, En Uso, Dañado, Perdido, Prestado

### 📦 Préstamos
- Los usuarios solicitan préstamos de materiales disponibles
- El administrador aprueba y gestiona las solicitudes de préstamo
- Seguimiento de fechas de préstamo y devolución
- Gestión de devoluciones con transiciones de estado
- Bloqueo de nuevos préstamos si el usuario tiene ítems vencidos

### 🔖 Reservas
- Los usuarios pueden reservar materiales que estén actualmente prestados
- Gestión de estados: Reservado, Cumplido, Cancelado
- Notificaciones por correo ante cambios en el estado de la reserva

### 🖼️ Gestión de Imágenes
- Cargar y administrar imágenes de portada de los materiales
- Almacenamiento local de archivos (ruta configurable)
- Límite de tamaño de archivo: 50 MB

### ⭐ Reseñas y Calificaciones
- Los usuarios pueden dejar reseñas sobre los materiales
- Moderación de reseñas por parte del administrador

---

## Requisitos Previos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download)
- [SQL Server / LocalDB](https://learn.microsoft.com/es-es/sql/database-engine/configure-windows/sql-server-express-localdb)
- Una cuenta de Gmail con una [Contraseña de Aplicación](https://support.google.com/accounts/answer/185833) habilitada

---

## Configuración de la Base de Datos

Ejecuta los scripts SQL en el siguiente orden sobre tu instancia de SQL Server LocalDB:

1. `DB.sql` — Esquema base (estados, roles, usuarios, recuperación de contraseña)
2. `Tablas_inserts_SPs_catálogo.sql` — Catálogo, categorías, autores y procedimientos almacenados
3. `Prestamos Inserts y Procedimientos.sql` — Tablas y procedimientos para gestión de préstamos
4. `Reserva.sql` — Tablas de reservas
5. `Imagen.sql` — Tablas de gestión de imágenes
6. `Resena.sql` — Tablas de reseñas y calificaciones
7. `Procedimientos Devolcion Prestamos.sql` — Procedimientos de devolución
8. `Manejo Errores.sql` — Configuración del manejo de errores

---

## Configuración

Edita `API_Proyecto_PrograAvanzadaWeb/appsettings.json` con tus propios valores:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=Proyecto_PrograAvanzadaWeb;Trusted_Connection=True;"
  },
  "EmailSettings": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "SenderEmail": "tu-correo@gmail.com",
    "AppPassword": "tu-contraseña-de-aplicación"
  },
  "ImageStorage": {
    "Path": "C:\\BibliotecaImagenes\\Materiales"
  }
}
```

> ⚠️ **Nunca subas credenciales reales al repositorio.** Usa variables de entorno o un gestor de secretos para producción.

---

## Ejecutar la Aplicación

Ambos proyectos deben ejecutarse simultáneamente en terminales separadas.

**1. Iniciar el API backend (puerto 7115):**
```bash
cd API_Proyecto_PrograAvanzadaWeb/API_Proyecto_PrograAvanzadaWeb
dotnet run
```

**2. Iniciar el frontend MVC (puerto 7050):**
```bash
cd Proyecto_PrograAvanzadaWeb/Proyecto_PrograAvanzadaWeb
dotnet run
```

Luego abre tu navegador en: [https://localhost:7050](https://localhost:7050)

---

## Puertos por Defecto

| Proyecto        | URL                      |
|-----------------|--------------------------|
| Frontend MVC    | https://localhost:7050   |
| API REST        | https://localhost:7115   |

---

## Arquitectura

La aplicación sigue una **arquitectura en capas con dos proyectos separados**:

```
Navegador
  └── Frontend MVC (Razor + Bootstrap)
        └── Servicios HTTP Cliente
              └── API REST (ASP.NET Core)
                    └── Capa de Repositorios (Dapper)
                          └── SQL Server (Procedimientos Almacenados)
```

- **Patrón Repositorio** — todo el acceso a la base de datos está aislado en clases repositorio que usan Dapper.
- **Capa de Servicios** — el proyecto MVC consume la API mediante clientes HTTP tipados, manteniendo la lógica de negocio fuera de los controladores.
- **Autenticación por Sesión** — el estado de autenticación del usuario se almacena en el servidor mediante el middleware de sesión de ASP.NET Core, aplicado por `SessionAuthorizeAttribute`.
- **Procedimientos Almacenados** — las operaciones de negocio complejas (préstamos, devoluciones, reservas) se gestionan a nivel de base de datos para garantizar consistencia y rendimiento.
