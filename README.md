# ContosoDashboard

La aplicación ContosoDashboard está destinada SOLO A FINES DE FORMACIÓN.

El repositorio ContosoDashboard contiene el proyecto base de entrenamiento para enseñar Spec-Driven Development (SDD) con GitHub Spec Kit. ContosoDashboard es una aplicación ficticia creada exclusivamente con fines educativos.

- El código del proyecto NO está destinado a ser usado en entornos de producción.
- La arquitectura del proyecto NO está pensada como modelo directo para aplicaciones productivas.
- El proyecto NO se mantiene activamente y puede contener errores o vulnerabilidades de seguridad.
- El proyecto se proporciona "tal cual", sin garantías ni soporte de ningún tipo.
- El proyecto implementa autenticación y autorización simuladas solo para entrenamiento.
- El proyecto NO implementa integración con la nube ni dependencias de servicios externos (solo local y offline para maximizar la disponibilidad de formación).
- El proyecto demuestra buenas prácticas de desarrollo, simplificadas para un contexto de entrenamiento, con limitaciones conocidas y documentadas.

## 🔒 Características de seguridad (Implementación de formación)

Esta aplicación incluye un **sistema de autenticación simulada** diseñado para entrenamiento sin dependencias externas:

- ✅ Autenticación basada en cookies (expiración deslizante de 8 horas)
- ✅ Identidad basada en claims con roles de usuario
- ✅ Razor Pages para login/logout (manejo correcto de solicitudes HTTP)
- ✅ Authentication state provider personalizado para integración con Blazor Server
- ✅ Aplicación de autorización en todas las páginas protegidas (atributo `[Authorize]`)
- ✅ Control de acceso basado en roles (RBAC) con permisos jerárquicos
- ✅ Seguridad a nivel de servicios para evitar acceso no autorizado a datos
- ✅ Protección contra IDOR (Insecure Direct Object Reference)
- ✅ Defensa en profundidad (middleware, atributos de página y verificaciones en servicios)
- ✅ Cabeceras de seguridad (CSP, X-Frame-Options, X-XSS-Protection, etc.)
- ✅ Seguridad de cookies con expiración deslizante
- ✅ Aislamiento de usuarios: cada usuario ve solo sus datos autorizados
- ✅ No requiere servicios externos (apto para entrenamiento offline)

**Nota**: La autenticación simulada es adecuada solo para formación. Los despliegues en producción requieren proveedores de identidad reales con hash de contraseñas, MFA, OAuth 2.0/OpenID Connect y cumplimiento de estándares de seguridad (WCAG 2.1, cifrado TLS, auditoría).

### Sistema de inicio de sesión simulado

**Usuarios disponibles** (no se requiere contraseña, seleccionar desde el desplegable):

| Nombre visible | Correo | Rol | Departamento |
|-------------|-------|------|------------|
| System Administrator | `admin@contoso.com` | Administrator | IT |
| Camille Nicole | `camille.nicole@contoso.com` | Project Manager | Engineering |
| Floris Kregel | `floris.kregel@contoso.com` | Team Lead | Engineering |
| Ni Kang | `ni.kang@contoso.com` | Employee | Engineering |

**Proceso de inicio de sesión:**

1. Navega a `/login` (redirige automáticamente si no estás autenticado)
2. Selecciona un usuario del desplegable
3. Haz clic en "Login" y serás redirigido al dashboard con ese usuario

⚠️ **Importante:** Este sistema de autenticación simulada es solo para **formación**. Las aplicaciones de producción deben usar Azure AD, Identity Server, Auth0 u otros proveedores de identidad similares con hash de contraseñas, MFA y OAuth 2.0/OpenID Connect.

## Descripción general

ContosoDashboard está construido con ASP.NET Core 8.0 y Blazor Server, y ofrece una plataforma centralizada para:

- Gestión y seguimiento de tareas
- Supervisión y colaboración en proyectos
- Coordinación de equipos
- Notificaciones y anuncios
- Gestión del perfil de usuario

## Funcionalidades

### ✅ Funcionalidades implementadas

- **Sistema de autenticación simulada**: login por selección de usuario, autenticación con cookies e identidad basada en claims
- **Aplicación de autorización**: atributos `[Authorize]` en todas las páginas protegidas y políticas basadas en roles
- **Página principal del dashboard**: tablero personalizado con tarjetas resumen de tareas activas, fechas límite, proyectos y notificaciones
- **Gestión de tareas**: ver, filtrar, ordenar y actualizar tareas con prioridades y seguimiento de estado
- **Gestión de proyectos**: explorar proyectos con porcentajes de avance, miembros del equipo e indicadores de estado
- **Detalle de proyectos**: vista completa del proyecto con lista de tareas, miembros del equipo y estadísticas
- **Directorio del equipo**: consultar miembros por departamento con estado, roles e información de contacto
- **Centro de notificaciones**: ver y gestionar notificaciones con estado leído/no leído y prioridades
- **Perfil de usuario**: actualizar información personal, disponibilidad y preferencias de notificación
- **Seguridad a nivel de servicios**: verificaciones de autorización para prevenir vulnerabilidades IDOR
- **Modelos de datos**: modelos completos de Entity Framework para usuarios, tareas, proyectos, notificaciones y anuncios
- **Servicios de negocio**: capa de servicios para la funcionalidad principal (Tasks, Projects, Users, Notifications, Dashboard)
- **Contexto de base de datos**: DbContext de EF Core con relaciones, índices y datos semilla

### 🔧 Stack técnico

- **Framework**: ASP.NET Core 8.0
- **UI**: Blazor Server
- **Base de datos**: SQL Server LocalDB con Entity Framework Core
- **Autenticación**: autenticación simulada con cookies para entrenamiento (preparado para Azure AD/Microsoft Entra ID)
- **Autorización**: identidad basada en claims con control de acceso por roles
- **Estilos**: Bootstrap 5.3 con Bootstrap Icons
- **Arquitectura**: separación limpia de responsabilidades entre Models, Services, Data y Pages
- **Seguridad**: protección IDOR, autorización a nivel de servicios y atributos `[Authorize]`

## Principios de arquitectura

### Offline-first con ruta de migración a la nube

Esta aplicación de formación sigue una arquitectura **offline-first** con capas de abstracción que permiten una migración fluida a servicios de Azure:

**Implementación actual (Formación/Offline):**
- **Base de datos**: SQL Server LocalDB (base de datos de desarrollo offline)
- **Almacenamiento de archivos**: sistema de archivos local para funcionalidades basadas en archivos
- **Autenticación**: autenticación simulada basada en cookies

**Ruta de migración a producción:**
- **Base de datos**: Azure SQL Database (cambio de connection string sin tocar lógica de negocio)
- **Almacenamiento de archivos**: Azure Blob Storage (sustituyendo la implementación de `IFileStorageService`)
- **Autenticación**: Microsoft Entra ID (reemplazando middleware de autenticación)

**Patrón clave de diseño: Abstracción de infraestructura**

Todas las dependencias de infraestructura usan **abstracciones mediante interfaces** para permitir cambiar entre implementaciones locales y cloud:

```csharp
// Ejemplo: abstracción de almacenamiento de archivos
public interface IFileStorageService
{
    Task<string> UploadAsync(Stream fileStream, string fileName, string contentType);
    Task DeleteAsync(string filePath);
    Task<Stream> DownloadAsync(string filePath);
}

// Formación: LocalFileStorageService (usa System.IO)
// Producción: AzureBlobStorageService (usa Azure SDK)
// Intercambio vía inyección de dependencias, sin cambios en la lógica de negocio
```

**Beneficios de este enfoque:**
- Los estudiantes aprenden patrones correctos de abstracción e inyección de dependencias
- La formación funciona offline, sin suscripciones de Azure ni costes cloud
- La migración a producción requiere solo cambios de configuración e implementación
- La lógica de negocio permanece intacta durante la migración a la nube
- Demuestra una separación de responsabilidades alineada con prácticas estándar de la industria

**Buena práctica para carga de archivos:** al implementar uploads, genera rutas únicas de archivo (por ejemplo con GUID) antes de insertar en base de datos para evitar claves duplicadas y registros huérfanos.

## Puesta en marcha

### Prerrequisitos

- .NET 8.0 SDK o superior
- SQL Server LocalDB
- Visual Studio 2022 o Visual Studio Code

### Inicio rápido

1. **Navega al directorio del proyecto**:

   ```powershell
   cd ContosoDashboard
   ```

2. **Ejecuta la aplicación** (la base de datos se creará automáticamente):

   ```powershell
   dotnet run
   ```

3. **Abre el navegador** en `http://localhost:5000`

4. **Inicia sesión** seleccionando cualquier usuario del desplegable (no se requiere contraseña)

La aplicación crea y carga datos semilla automáticamente en el primer arranque, incluyendo usuarios, proyectos, tareas y anuncios de ejemplo.

### Pruebas de características de seguridad

#### Prueba 1: Autenticación requerida

- Abre el navegador en modo incógnito
- Intenta navegar a `https://localhost:xxxx/tasks`
- Resultado esperado: redirección a `/login`

#### Prueba 2: Aislamiento de usuario

- Inicia sesión como "Ni Kang"
- Observa las tareas y proyectos visibles
- Cierra sesión e inicia como "Floris Kregel"
- Resultado esperado: se muestran tareas y proyectos distintos

#### Prueba 3: Protección IDOR

- Inicia sesión como "Ni Kang" y abre un proyecto (anota el ID en la URL)
- Cierra sesión e inicia como "System Administrator"
- Intenta acceder al mismo proyecto por URL
- Resultado esperado: acceso solo si eres miembro del proyecto

#### Prueba 4: Funcionalidades por rol

- Inicia sesión con distintos usuarios para ver niveles de acceso diferentes
- Employee: ver tareas asignadas y actualizar estado
- Project Manager: gestionar proyectos y asignar tareas
- Administrator: acceso completo al sistema

## Estructura del proyecto

```plaintext
ContosoDashboard/
├── Data/
│   └── ApplicationDbContext.cs      # Contexto de base de datos EF Core
├── Models/
│   ├── User.cs                      # Entidad de usuario con roles
│   ├── TaskItem.cs                  # Entidad de tarea
│   ├── Project.cs                   # Entidad de proyecto
│   ├── TaskComment.cs               # Comentarios de tarea
│   ├── Notification.cs              # Notificaciones de usuario
│   ├── ProjectMember.cs             # Miembros del equipo del proyecto
│   └── Announcement.cs              # Anuncios del sistema
├── Services/
│   ├── IUserService.cs / UserService.cs
│   ├── ITaskService.cs / TaskService.cs
│   ├── IProjectService.cs / ProjectService.cs
│   ├── INotificationService.cs / NotificationService.cs
│   ├── IDashboardService.cs / DashboardService.cs
│   └── CustomAuthenticationStateProvider.cs  # Integración de auth con Blazor Server
├── Pages/
│   ├── Index.razor                  # Página principal del dashboard
│   ├── Login.cshtml / Login.cshtml.cs  # Login simulado (Razor Page)
│   ├── Logout.cshtml / Logout.cshtml.cs  # Cierre de sesión (Razor Page)
│   ├── Tasks.razor                  # Lista y gestión de tareas
│   ├── Projects.razor               # Vista de proyectos
│   ├── ProjectDetails.razor         # Detalle individual de proyecto
│   ├── Team.razor                   # Directorio de miembros del equipo
│   ├── Notifications.razor          # Centro de notificaciones
│   ├── Profile.razor                # Perfil de usuario
│   └── _Host.cshtml                 # Host page de Blazor Server
├── Shared/
│   ├── MainLayout.razor             # Plantilla de layout principal
│   └── NavMenu.razor                # Menú lateral de navegación
├── wwwroot/
│   └── css/site.css                 # Estilos personalizados
├── Program.cs                       # Punto de entrada de la aplicación
├── appsettings.json                 # Configuración
└── ContosoDashboard.csproj          # Archivo del proyecto
```

## Configuración

### Conexión a base de datos

La cadena de conexión por defecto en `appsettings.json` usa SQL Server LocalDB:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ContosoDashboard;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

Actualiza esta configuración si usas otra instancia de SQL Server.

### Guía de autenticación para producción

Esta aplicación de formación usa autenticación simulada. Para un entorno productivo, sería necesario:

- Implementar proveedores de identidad adecuados (Azure AD, Identity Server, Auth0)
- Añadir hash y salting de contraseñas (por ejemplo bcrypt o PBKDF2)
- Habilitar autenticación multifactor (MFA)
- Implementar OAuth 2.0/OpenID Connect
- Añadir rate limiting y políticas de bloqueo de cuenta
- Implementar auditoría completa
- Usar gestión de sesión segura con expiración por inactividad
- Implementar políticas de complejidad y rotación de contraseñas

Consulta la [documentación de seguridad de ASP.NET Core de Microsoft](https://docs.microsoft.com/aspnet/core/security/) para orientación de producción.

### Roles de usuario

La aplicación soporta cuatro niveles de rol con permisos jerárquicos:

- **Employee**: ver y actualizar tareas asignadas, ver proyectos donde sea miembro y gestionar su propio perfil
- **TeamLead**: todos los permisos de Employee más visibilidad de actividad del equipo
- **ProjectManager**: todos los permisos de TeamLead más crear y gestionar proyectos, y asignar tareas
- **Administrator**: acceso completo al sistema, incluidas funciones administrativas

## Datos de ejemplo

La aplicación incluye datos precargados para pruebas:

**Usuarios** (todos disponibles para login simulado):

- `admin@contoso.com` - System Administrator (rol Administrator)
- `camille.nicole@contoso.com` - Camille Nicole (rol Project Manager)
- `floris.kregel@contoso.com` - Floris Kregel (rol Team Lead)
- `ni.kang@contoso.com` - Ni Kang (rol Employee)

**Proyecto**:

- "ContosoDashboard Development" con 3 tareas de ejemplo en distintos estados

## Páginas de la aplicación

| Página | Ruta | Descripción | Requiere autenticación |
|------|-------|-------------|---------------|
| Login | `/login` | Selección de usuario para autenticación simulada | No |
| Dashboard | `/` | Resumen, anuncios y acciones rápidas | Sí |
| Tasks | `/tasks` | Ver y gestionar tus tareas | Sí |
| Projects | `/projects` | Ver tus proyectos | Sí |
| Project Details | `/projects/{id}` | Vista detallada del proyecto | Sí (solo miembros) |
| Team | `/team` | Ver miembros del equipo | Sí |
| Notifications | `/notifications` | Gestionar notificaciones | Sí |
| Profile | `/profile` | Editar tu perfil | Sí |
| Logout | `/logout` | Cerrar sesión y limpiar cookies | Sí |

## Funcionalidades clave

### Dashboard (Página principal)

- Tarjetas resumen con métricas en tiempo real
- Visualización de anuncios activos
- Enlaces de acción rápida
- Flujo de notificaciones recientes

### Gestión de tareas

- Filtrar por estado, prioridad y proyecto
- Actualización rápida del estado desde desplegable
- Codificación visual por prioridad
- Resaltado de tareas vencidas

### Gestión de proyectos

- Tarjetas de proyecto con barras de progreso
- Cálculo del porcentaje de finalización
- Visibilidad de miembros del equipo
- Insignias de estado

### Perfil de usuario

- Edición de información del perfil
- Gestión del estado de disponibilidad
- Preferencias de notificación
- Visualización de iniciales cuando no hay foto

## Solución de problemas

### No puedo iniciar sesión

- Asegúrate de que la base de datos exista (ejecuta `dotnet run` para crearla automáticamente)
- Comprueba que los usuarios semilla existan en la base de datos
- Borra las cookies del navegador e inténtalo de nuevo

### Me redirige al login después de iniciar sesión

- Verifica que las cookies del navegador estén habilitadas
- Borra caché y cookies del navegador
- Prueba en modo incógnito o privado

### No puedo acceder a una página

- Verifica que hayas iniciado sesión (el nombre de usuario aparece en la parte superior)
- Comprueba si tu rol tiene permiso para ese recurso
- Verifica que seas miembro del proyecto o tarea que intentas abrir

### Problemas con la base de datos

**Opción 1: recrear vía LocalDB**

```powershell
sqllocaldb stop mssqllocaldb
sqllocaldb delete mssqllocaldb
# Después ejecuta la aplicación: la base de datos se recreará automáticamente
```

**Opción 2: usar EF Tools**

- Eliminar base de datos: `dotnet ef database drop --force`
- Recrear: ejecutar la aplicación (se crea automáticamente con datos semilla)

**Nota**: La aplicación usa `EnsureCreated()` en desarrollo, por lo que ejecutar `dotnet run` crea y siembra la base de datos automáticamente si no existe.

## Conceptos y patrones de seguridad

Esta aplicación de formación demuestra los siguientes conceptos y patrones de seguridad:

1. **Patrones de autenticación**: cómo implementar y configurar autenticación
2. **Aplicación de autorización**: uso de atributos y políticas
3. **Identidad basada en claims**: trabajo con claims de usuario
4. **Prevención de IDOR**: verificaciones de autorización a nivel de servicio
5. **Buenas prácticas de seguridad**: defensa en profundidad y mínimo privilegio
6. **Seguridad en ASP.NET Core**: patrones y middleware estándar de la industria

## Limitaciones conocidas (Contexto de formación)

Esta es una **aplicación de entrenamiento**, no código de producción. Entre sus limitaciones conocidas están:

- **Autenticación simulada**: no hay contraseñas reales; cualquier persona puede seleccionar cualquier cuenta
- **Sin rate limiting**: vulnerable a ataques de fuerza bruta y denegación de servicio
- **Sin auditoría**: los eventos de seguridad (login, fallos de autenticación, cambios de datos) no se registran
- **Validación simplificada de entrada**: producción requiere validaciones más completas
- **Sin avisos de expiración de sesión**: el usuario no recibe aviso antes de que expire la sesión
- **CSP con directivas inseguras**: `'unsafe-inline'` y `'unsafe-eval'` son necesarias para Blazor Server, pero no son ideales desde el punto de vista de seguridad
- **Sin verificación de correo**: los correos de usuario no se validan
- **Sin bloqueo de cuenta**: los intentos fallidos no generan bloqueo de cuentas

Estas limitaciones son **intencionales** para mantener la aplicación simple y autocontenida en un contexto de entrenamiento. Las aplicaciones productivas deben resolverlas todas.

## Características de calidad de código

La aplicación demuestra buenas prácticas de desarrollo:

- Índices de base de datos en campos consultados con frecuencia para rendimiento
- Patrón async/await en toda la solución para operaciones no bloqueantes
- Entity Framework Core con eager loading (`.Include()`) para evitar problemas N+1
- Separación clara de responsabilidades (Models, Services, Data, Pages)
- Inyección de dependencias para bajo acoplamiento y mayor testabilidad
