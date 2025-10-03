# 🚀 Cómo Clonar y Levantar el Proyecto p(doom) desde Git

Esta guía está diseñada para que cualquier persona pueda clonar este proyecto de Unity desde Git y ponerlo a funcionar en **5-10 minutos**.

## 📋 Requisitos Previos

Antes de empezar, asegúrate de tener instalado:

1. ✅ **Unity 2021.3 o superior** (con Unity Hub)
2. ✅ **Git** instalado en tu sistema
3. ✅ Espacio en disco: ~500MB para el proyecto

## 🔽 Paso 1: Clonar el Repositorio

Abre una terminal/PowerShell y ejecuta:

```bash
# Clonar el repositorio
git clone <URL-DEL-REPOSITORIO>

# Entrar al directorio
cd proyecto-juegounity
```

**📂 Estructura que verás después de clonar:**
```
proyecto-juegounity/
├── .gitignore
├── README.md
├── GAME_DESIGN.md
├── CONTROLS.md
├── GIT_SETUP.md (este archivo)
└── pdoom/
    ├── Assets/         ← Scripts, Prefabs, Escenas
    ├── Packages/       ← Dependencias de Unity
    └── ProjectSettings/ ← Configuración del proyecto
```

**⚠️ Carpetas que NO verás (porque están en `.gitignore`):**
- `pdoom/Library/` - Unity la regenerará automáticamente
- `pdoom/Logs/` - Se crea al abrir el proyecto
- `pdoom/UserSettings/` - Configuración personal
- `pdoom/Temp/` - Archivos temporales
- `pdoom/Obj/` - Archivos de compilación

**¡Esto es normal y esperado!** Unity regenerará todas estas carpetas automáticamente.

## 🎮 Paso 2: Abrir el Proyecto en Unity

### Opción A: Usando Unity Hub (Recomendado)

1. **Abre Unity Hub**

2. **Click en "Open" o "Add"**
   - Unity Hub 3.x: Click en "Open" (botón arriba a la derecha)
   - Unity Hub 2.x: Click en "Add" (botón arriba a la derecha)

3. **Navega a la carpeta `pdoom/`**
   ```
   Selecciona: proyecto-juegounity/pdoom/
   ```
   
   ⚠️ **IMPORTANTE:** Debes seleccionar la carpeta `pdoom/` (donde está la carpeta Assets), NO la carpeta raíz `proyecto-juegounity/`

4. **Click en "Select Folder" o "Abrir"**

5. **Espera la importación inicial**
   
   La primera vez que Unity abre el proyecto:
   - ⏳ Puede tardar **2-5 minutos** (dependiendo de tu PC)
   - 🔄 Unity regenerará la carpeta `Library/` automáticamente
   - 📦 Importará todos los assets (scripts, prefabs, escenas)
   - ⚙️ Compilará los scripts C#
   
   Verás una barra de progreso que dice:
   ```
   "Importing assets..." 
   "Compiling scripts..."
   ```

6. **¡Listo!** El proyecto se abrirá en el Unity Editor

### Opción B: Desde la Terminal/CMD (Alternativo)

```bash
# Abrir directamente con Unity (si tienes la ruta configurada)
unity -projectPath "D:\ProyectosPersonales\proyecto-juegounity\pdoom"
```

## ✅ Paso 3: Verificar que Todo Funciona

Una vez que Unity termine de cargar:

### 1. Verifica la Estructura del Proyecto

En el **Project Panel** (abajo), deberías ver:

```
Assets/
├── Audio/
├── Prefabs/
├── Scenes/
├── Scripts/
├── Sprites/
└── TextMesh Pro/
```

### 2. Abre la Escena de Prueba

1. En el **Project Panel**, navega a: `Assets > Scenes`
2. Doble-click en `TestLevel.unity`

### 3. Prueba el Juego

1. Click en el botón **Play** ▶️ (arriba en el centro)
2. Prueba los controles:
   - **A/D**: Mover
   - **Espacio**: Saltar (doble saltar)
   - **Shift**: Dash
   - **Click Izquierdo**: Disparar
   - **ESC**: Pausar

Si todo funciona, ¡felicidades! 🎉

## 🐛 Problemas Comunes y Soluciones

### ❌ "The folder you selected is not a valid Unity project"

**Problema:** Estás seleccionando la carpeta incorrecta.

**Solución:** Asegúrate de seleccionar la carpeta `pdoom/` que contiene:
- `Assets/`
- `ProjectSettings/`
- `Packages/`

### ❌ Unity tarda mucho en abrir (>10 minutos)

**Problema:** Primera importación en equipo lento.

**Solución:** 
- Es normal, ten paciencia
- Asegúrate de tener antivirus desactivado temporalmente
- Cierra otros programas pesados

### ❌ Errores de compilación al abrir

**Problema:** Algún script tiene errores.

**Solución:**
1. Ve a la **Console** (ventana abajo)
2. Revisa los errores
3. Si dice "Missing MonoBehaviour", asigna los scripts a los GameObjects
4. Consulta `TROUBLESHOOTING.md` para más detalles

### ❌ Prefabs aparecen en rosa/magenta

**Problema:** Falta el material o shader.

**Solución:**
- Esto es normal para sprites placeholder
- Los objetos funcionarán igual
- Los sprites reales se añadirán después

### ❌ No aparece la escena, todo está vacío

**Problema:** No has abierto ninguna escena.

**Solución:**
1. Ve a `Assets > Scenes`
2. Doble-click en `TestLevel.unity`

## 📚 ¿Y Ahora Qué?

Una vez que el proyecto esté funcionando:

1. **Lee la documentación:**
   - `README.md` - Descripción completa del proyecto
   - `GAME_DESIGN.md` - Diseño del juego
   - `CONTROLS.md` - Controles detallados
   - `TROUBLESHOOTING.md` - Solución de problemas

2. **Explora el código:**
   - Scripts en `Assets/Scripts/`
   - Prefabs en `Assets/Prefabs/`

3. **Juega con las mecánicas:**
   - Modifica valores en el Inspector
   - Experimenta con los prefabs
   - Crea tu propio nivel

4. **Empieza a desarrollar:**
   - Lee `SETUP_UNITY.md` para entender la configuración
   - Sigue `QUICKSTART.md` si quieres crear contenido nuevo

## 🔄 Actualizar el Proyecto (Pull)

Si tu amigo hace cambios y los sube al repositorio:

```bash
# Dentro de la carpeta del proyecto
cd proyecto-juegounity

# Obtener los últimos cambios
git pull origin main

# Unity detectará los cambios y reimportará automáticamente
```

⚠️ **IMPORTANTE:** Cierra Unity antes de hacer `git pull` para evitar conflictos.

## 💾 Guardar tus Cambios (Commit & Push)

Si quieres guardar tus cambios en el repositorio:

```bash
# Ver qué archivos cambiaron
git status

# Añadir cambios (el .gitignore protege lo que no debe subirse)
git add .

# Hacer commit
git commit -m "Descripción de los cambios"

# Subir cambios
git push origin main
```

Unity genera automáticamente archivos que **NO debes subir** (ya están en `.gitignore`):
- ✅ Library/, Temp/, Logs/, UserSettings/ → **NO se suben (ignorados)**
- ✅ Assets/, Scripts/, Scenes/ → **SÍ se suben**

## 🤝 Trabajo en Equipo

Si van a trabajar en equipo:

1. **Comunicación:**
   - Avisen antes de modificar escenas o prefabs importantes
   - Usen branches para features grandes

2. **Resolución de conflictos:**
   - Si hay conflictos en `.unity` o `.prefab`, Unity puede tener problemas
   - Mejor trabajar en escenas/prefabs diferentes

3. **Buenas prácticas:**
   ```bash
   # Antes de empezar a trabajar
   git pull origin main
   
   # Después de trabajar
   git add .
   git commit -m "Descripción clara"
   git push origin main
   ```

## 🎯 Resumen Rápido

```bash
# 1. Clonar
git clone <URL-DEL-REPOSITORIO>
cd proyecto-juegounity

# 2. Abrir Unity Hub → Open → Seleccionar carpeta "pdoom/"

# 3. Esperar importación (2-5 min)

# 4. Play ▶️ y a jugar!
```

---

## 🆘 Necesitas Ayuda?

Si tienes problemas:

1. Revisa `TROUBLESHOOTING.md`
2. Verifica que tengas Unity 2021.3+
3. Asegúrate de haber clonado el repositorio completo
4. Revisa la **Console** en Unity para errores específicos

---

**¡Que disfrutes el desarrollo!** 🎮🚀

**Tiempo estimado total:** 5-10 minutos (incluyendo importación de Unity)

