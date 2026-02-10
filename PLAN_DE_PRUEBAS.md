# Plan de Pruebas - AcademiEnroll Portfolio

## Fecha: 2026-02-09

## Credenciales de Acceso para Portafolio

### Administrador
- **Correo:** admin@portfolio.com
- **Contraseña:** Admin2026!

---

## Lista de Verificación de Pruebas

### 1. Prueba de Login ✓
- [ ] Verificar que la página de login muestra el mensaje con las credenciales
- [ ] Probar login con las credenciales de administrador
- [ ] Verificar redirección al dashboard de administrador
- [ ] Verificar que se muestran las estadísticas correctamente

### 2. Funcionalidades del Administrador
- [ ] **Gestión de Usuarios**
  - [ ] Crear nuevo estudiante
  - [ ] Crear nuevo docente
  - [ ] Editar usuarios existentes
  - [ ] Ver directorio de usuarios
  
- [ ] **Gestión de Carreras**
  - [ ] Ver listado de carreras
  - [ ] Crear nueva carrera
  - [ ] Editar carrera existente
  - [ ] Eliminar carrera (con validación)

- [ ] **Gestión de Materias**
  - [ ] Ver listado de materias
  - [ ] Crear nueva materia
  - [ ] Asignar docente a materia
  - [ ] Editar materia existente
  - [ ] Configurar cupo máximo

- [ ] **Gestión de Facultades**
  - [ ] Ver listado de facultades
  - [ ] Crear nueva facultad
  - [ ] Editar facultad
  - [ ] Eliminar facultad

- [ ] **Periodo Global**
  - [ ] Ver periodo actual
  - [ ] Editar periodo
  - [ ] Activar/Desactivar inscripciones

### 3. Pruebas de Navegación
- [ ] Verificar que todos los menús funcionan correctamente
- [ ] Verificar que los enlaces de navegación son correctos
- [ ] Verificar que el logout funciona correctamente

### 4. Pruebas de Interfaz
- [ ] Verificar que el diseño es responsive
- [ ] Verificar que los modales se abren y cierran correctamente
- [ ] Verificar que las alertas de SweetAlert funcionan
- [ ] Verificar que los formularios tienen validación

### 5. Pruebas de Base de Datos
- [ ] Verificar que las operaciones CRUD funcionan
- [ ] Verificar que las relaciones entre tablas son correctas
- [ ] Verificar que los procedimientos almacenados funcionan

---

## URL de Acceso Local
**http://localhost:5239**

---

## Notas para Publicación

### Preparación para Producción
1. **Configuración de Base de Datos**
   - Actualizar connection string en appsettings.json para producción
   - Ejecutar script de creación de usuario administrador en servidor de producción

2. **Configuración de Seguridad**
   - Cambiar contraseñas por defecto en producción
   - Configurar HTTPS
   - Revisar políticas de autenticación

3. **Optimizaciones**
   - Habilitar compresión de respuestas
   - Configurar cache para archivos estáticos
   - Revisar logs de errores

4. **Opciones de Publicación**
   - **Azure App Service** (Recomendado para .NET)
   - **IIS** (Windows Server)
   - **Docker Container**
   - **AWS Elastic Beanstalk**

---

## Comandos Útiles

### Compilar para Producción
```bash
dotnet publish -c Release -o ./publish
```

### Ejecutar en Modo Desarrollo
```bash
dotnet run
```

### Ejecutar en Modo Producción
```bash
dotnet run --environment Production
```

---

## Checklist Final antes de Publicar
- [ ] Todas las pruebas pasaron exitosamente
- [ ] Las credenciales de demostración están visibles en el login
- [ ] La base de datos tiene datos de ejemplo
- [ ] Los logs de errores están configurados
- [ ] Las variables de entorno están configuradas
- [ ] El sitio es accesible desde diferentes navegadores
- [ ] El sitio es responsive en diferentes dispositivos
