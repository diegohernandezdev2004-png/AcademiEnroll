# Guía de Despliegue - AcademiEnroll

## 📋 Información del Proyecto

**Nombre:** AcademiEnroll - Sistema de Gestión Académica  
**Tecnología:** ASP.NET Core MVC (.NET 8.0)  
**Base de Datos:** SQL Server  
**Propósito:** Proyecto de portafolio profesional

---

## 🔑 Credenciales de Demostración

### Administrador
- **Correo:** admin@portfolio.com
- **Contraseña:** Admin2026!

> ⚠️ **Nota:** Estas credenciales se muestran automáticamente en la página de login para facilitar el acceso a los reclutadores y visitantes del portafolio.

---

## 🚀 Opciones de Despliegue

### Opción 1: Azure App Service (Recomendado)

#### Requisitos Previos
- Cuenta de Azure
- Azure SQL Database o SQL Server en Azure VM

#### Pasos de Despliegue

1. **Crear Azure SQL Database**
   ```bash
   # Desde Azure Portal o Azure CLI
   az sql server create --name academi-enroll-server --resource-group myResourceGroup --location eastus --admin-user sqladmin --admin-password YourPassword123!
   
   az sql db create --resource-group myResourceGroup --server academi-enroll-server --name AcademiEnroll --service-objective S0
   ```

2. **Obtener Connection String**
   ```
   Server=tcp:academi-enroll-server.database.windows.net,1433;Initial Catalog=AcademiEnroll;Persist Security Info=False;User ID=sqladmin;Password=YourPassword123!;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
   ```

3. **Ejecutar Scripts de Base de Datos**
   - Ejecutar el script de creación de base de datos desde `BD y documentacion/`
   - Ejecutar `CrearAdminPortfolio.sql` para crear las credenciales de demostración

4. **Publicar desde Visual Studio**
   - Click derecho en el proyecto → Publish
   - Seleccionar Azure → Azure App Service
   - Crear nuevo App Service o seleccionar existente
   - Configurar Connection String en Application Settings

5. **Publicar desde CLI**
   ```bash
   # Compilar para producción
   dotnet publish -c Release -o ./publish
   
   # Desplegar a Azure
   az webapp deployment source config-zip --resource-group myResourceGroup --name academi-enroll-app --src publish.zip
   ```

---

### Opción 2: IIS (Windows Server)

#### Requisitos Previos
- Windows Server con IIS instalado
- .NET 8.0 Runtime instalado
- SQL Server instalado y configurado

#### Pasos de Despliegue

1. **Compilar la Aplicación**
   ```powershell
   cd AcademiEnroll
   .\publicar.ps1
   ```

2. **Configurar IIS**
   - Abrir IIS Manager
   - Crear nuevo sitio web
   - Apuntar al directorio `publish`
   - Configurar Application Pool (.NET CLR Version: No Managed Code)

3. **Configurar Connection String**
   - Editar `appsettings.json` en el directorio publish
   - Actualizar la cadena de conexión a SQL Server

4. **Configurar Permisos**
   - Dar permisos de lectura/escritura al Application Pool Identity
   - Configurar permisos en SQL Server

---

### Opción 3: Docker Container

#### Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AcademiEnroll/AcademiEnroll.csproj", "AcademiEnroll/"]
RUN dotnet restore "AcademiEnroll/AcademiEnroll.csproj"
COPY . .
WORKDIR "/src/AcademiEnroll"
RUN dotnet build "AcademiEnroll.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AcademiEnroll.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AcademiEnroll.dll"]
```

#### Comandos Docker
```bash
# Construir imagen
docker build -t academi-enroll:latest .

# Ejecutar contenedor
docker run -d -p 8080:80 --name academi-enroll-app academi-enroll:latest

# Con Docker Compose (incluir SQL Server)
docker-compose up -d
```

---

### Opción 4: Hosting Gratuito (Para Portafolio)

#### Render.com (Recomendado para portafolio gratuito)

1. **Crear cuenta en Render.com**

2. **Conectar repositorio de GitHub**
   - Subir el proyecto a GitHub
   - Conectar Render con GitHub

3. **Configurar Web Service**
   - Build Command: `dotnet publish -c Release -o ./publish`
   - Start Command: `cd publish && dotnet AcademiEnroll.dll`
   - Environment: .NET

4. **Configurar Base de Datos**
   - Usar PostgreSQL gratuito de Render
   - O usar SQL Server en Azure (free tier)

---

## ⚙️ Configuración de Producción

### appsettings.Production.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "AcademiEnrollConnection": "TU_CONNECTION_STRING_DE_PRODUCCION"
  }
}
```

### Variables de Entorno Recomendadas
```
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:80
ConnectionStrings__AcademiEnrollConnection=TU_CONNECTION_STRING
```

---

## 🔒 Seguridad en Producción

### Checklist de Seguridad
- [ ] Cambiar contraseñas por defecto (o mantener las de demo si es solo portafolio)
- [ ] Habilitar HTTPS
- [ ] Configurar CORS apropiadamente
- [ ] Habilitar rate limiting
- [ ] Configurar logs de seguridad
- [ ] Revisar políticas de autenticación
- [ ] Configurar backup de base de datos

---

## 📊 Monitoreo y Logs

### Application Insights (Azure)
```csharp
// En Program.cs
builder.Services.AddApplicationInsightsTelemetry();
```

### Logs en Producción
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    },
    "Console": {
      "IncludeScopes": true
    }
  }
}
```

---

## 🧪 Verificación Post-Despliegue

### Checklist
1. [ ] La aplicación carga correctamente
2. [ ] El login muestra las credenciales de demostración
3. [ ] Se puede iniciar sesión con admin@portfolio.com
4. [ ] El dashboard muestra datos correctamente
5. [ ] Todas las funcionalidades CRUD funcionan
6. [ ] Los modales se abren correctamente
7. [ ] Las alertas de SweetAlert funcionan
8. [ ] El sitio es responsive
9. [ ] No hay errores en la consola del navegador
10. [ ] Los logs no muestran errores críticos

---

## 📞 Soporte

Para más información sobre el proyecto, consultar:
- README.md en la raíz del proyecto
- PLAN_DE_PRUEBAS.md para lista completa de pruebas
- Documentación en `BD y documentacion/`

---

## 🎯 URLs Útiles

### Desarrollo Local
- **Aplicación:** http://localhost:5239
- **Login:** http://localhost:5239/Cuenta/Login

### Producción (Actualizar después del despliegue)
- **Aplicación:** [TU_URL_DE_PRODUCCION]
- **Login:** [TU_URL_DE_PRODUCCION]/Cuenta/Login

---

**Última actualización:** 2026-02-09  
**Versión:** 1.0
