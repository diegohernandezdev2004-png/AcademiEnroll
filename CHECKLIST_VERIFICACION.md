# ✅ Checklist Final - Verificación Manual

## 🎯 Instrucciones para Verificación

La aplicación está corriendo en **http://localhost:5239**. Por favor, verifica los siguientes puntos:

---

## 1. 🔐 Verificación de Login

### Paso 1: Abrir la página de login
- [ ] Abre http://localhost:5239 en tu navegador
- [ ] La página debe redirigir automáticamente a `/Cuenta/Login`

### Paso 2: Verificar mensaje de credenciales
- [ ] ¿Se muestra el panel azul con "Credenciales de Demostración"?
- [ ] ¿El panel muestra el correo: admin@portfolio.com?
- [ ] ¿El panel muestra la contraseña: Admin2026!?
- [ ] ¿El icono de información se ve correctamente?
- [ ] ¿El botón de cerrar (X) funciona?

### Paso 3: Probar login
- [ ] Ingresa el correo: admin@portfolio.com
- [ ] Ingresa la contraseña: Admin2026!
- [ ] Click en "Iniciar sesión"
- [ ] ¿Redirige al dashboard de administrador?

---

## 2. 📊 Verificación del Dashboard

### Dashboard de Administrador
- [ ] ¿Se muestran las tarjetas con estadísticas?
- [ ] ¿Los números son correctos (Total Docentes, Estudiantes, etc.)?
- [ ] ¿El menú de navegación funciona?
- [ ] ¿Puedes acceder a todas las secciones?

---

## 3. 🔧 Verificación de Funcionalidades CRUD

### Gestión de Usuarios
- [ ] Ir a "Directorio de Usuarios"
- [ ] ¿Se muestra la lista de usuarios?
- [ ] ¿Los botones de editar/eliminar funcionan?
- [ ] ¿Puedes crear un nuevo usuario de prueba?

### Gestión de Carreras
- [ ] Ir a "Carreras"
- [ ] ¿Se muestra la lista de carreras?
- [ ] ¿Los modales de editar/eliminar funcionan?
- [ ] ¿Las alertas de SweetAlert se muestran correctamente?

### Gestión de Materias
- [ ] Ir a "Materias"
- [ ] ¿Se muestra la lista de materias?
- [ ] ¿Puedes ver los detalles de una materia?
- [ ] ¿La asignación de docentes funciona?

---

## 4. 🎨 Verificación de Interfaz

### Diseño General
- [ ] ¿El diseño se ve profesional y moderno?
- [ ] ¿Los colores son consistentes?
- [ ] ¿Los botones tienen hover effects?
- [ ] ¿Las tablas son legibles?

### Responsive Design
- [ ] Reduce el tamaño de la ventana del navegador
- [ ] ¿El diseño se adapta correctamente?
- [ ] ¿El menú se convierte en hamburger menu en móvil?

### Modales
- [ ] Abre un modal de edición
- [ ] ¿Se abre correctamente?
- [ ] ¿Se cierra al hacer click fuera o en la X?
- [ ] ¿Los formularios dentro funcionan?

---

## 5. 🚪 Verificación de Logout

- [ ] Click en el botón de cerrar sesión
- [ ] ¿Redirige al login?
- [ ] ¿No puedes acceder al dashboard sin login?

---

## 6. 📱 Verificación en Diferentes Navegadores

### Chrome
- [ ] Login funciona
- [ ] Dashboard se ve correctamente
- [ ] No hay errores en la consola (F12)

### Edge
- [ ] Login funciona
- [ ] Dashboard se ve correctamente
- [ ] No hay errores en la consola (F12)

### Firefox (opcional)
- [ ] Login funciona
- [ ] Dashboard se ve correctamente

---

## 7. 🐛 Verificación de Errores

### Consola del Navegador (F12)
- [ ] Abre las herramientas de desarrollador (F12)
- [ ] Ve a la pestaña "Console"
- [ ] ¿Hay errores en rojo? (Anótalos si los hay)
- [ ] ¿Los recursos se cargan correctamente?

### Network Tab
- [ ] Ve a la pestaña "Network"
- [ ] Recarga la página
- [ ] ¿Todos los recursos tienen status 200 o 304?
- [ ] ¿Hay recursos que fallen (404, 500)?

---

## 8. 📸 Capturas de Pantalla Recomendadas para Portafolio

Toma capturas de pantalla de:
- [ ] Página de login con credenciales visibles
- [ ] Dashboard de administrador
- [ ] Vista de gestión de usuarios
- [ ] Vista de gestión de materias
- [ ] Un modal de edición abierto
- [ ] Vista responsive en móvil

---

## 9. ✅ Checklist de Documentación

- [x] README.md actualizado con credenciales
- [x] GUIA_DESPLIEGUE.md creada
- [x] PLAN_DE_PRUEBAS.md creado
- [x] Script de publicación (publicar.ps1) creado
- [x] Script SQL de credenciales creado
- [x] RESUMEN_CAMBIOS.md creado

---

## 10. 🚀 Próximos Pasos para Publicación

Una vez verificado todo:

1. [ ] Revisar la [Guía de Despliegue](GUIA_DESPLIEGUE.md)
2. [ ] Elegir plataforma de hosting
3. [ ] Configurar base de datos en producción
4. [ ] Ejecutar `.\publicar.ps1` para compilar
5. [ ] Desplegar según la plataforma elegida
6. [ ] Probar en producción
7. [ ] Agregar URL de producción al README

---

## 📝 Notas de Verificación

Usa este espacio para anotar cualquier problema encontrado:

```
Problema 1:
Descripción:
Solución:

Problema 2:
Descripción:
Solución:
```

---

## ✨ Estado Final

- [ ] Todas las verificaciones pasaron
- [ ] No hay errores críticos
- [ ] El sitio está listo para portafolio
- [ ] La documentación está completa

---

**Fecha de verificación:** _________________  
**Verificado por:** _________________  
**Estado:** ⬜ PENDIENTE | ⬜ EN PROGRESO | ⬜ COMPLETADO
