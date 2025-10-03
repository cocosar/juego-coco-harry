# p(doom) - Plataformas 2D Distópico

![Unity Version](https://img.shields.io/badge/Unity-2021.3%2B-blue)
![License](https://img.shields.io/badge/License-MIT-green)

## 🚀 ¿Cómo Empezar?

**¿Clonaste este proyecto desde Git?** → Lee **[GIT_SETUP.md](GIT_SETUP.md)** (5 minutos para ponerlo a funcionar)

**¿Quieres crear el proyecto desde cero?** → Lee **[SETUP_UNITY.md](SETUP_UNITY.md)** o **[QUICKSTART.md](QUICKSTART.md)**

---
coco es un fenomeno

## 📖 Descripción

**p(doom)** es un juego de plataformas 2D con estilo apocalíptico donde las redes sociales se han convertido en los enemigos de la humanidad. Enfréntate a un futuro distópico donde la validación digital, el odio en línea y los algoritmos opresivos han tomado forma física para amenazar la realidad misma.

## 🎮 Concepto del Juego

En un futuro donde las redes sociales han consumido la humanidad, tú eres el último ser consciente capaz de "desconectar" a las entidades digitales que han esclavizado a la sociedad. Armado con tu habilidad de desconexión, debes enfrentarte a:

- **Likers** - Manifestaciones de la validación tóxica que patrullan incansablemente
- **Trolls** - Entidades de odio que lanzan proyectiles de negatividad
- **The Algorithm** - El jefe final, una inteligencia artificial que controla el flujo de información

## 🕹️ Controles

### Movimiento
- **A/D** o **Flechas Izq/Der** - Mover
- **Espacio** - Saltar (presiona dos veces para doble salto)
- **Shift Izquierdo** - Dash (con cooldown)

### Combate
- **Click Izquierdo** - Disparar proyectil de desconexión

### Sistema
- **ESC** - Pausar/Reanudar juego

## ✨ Características

### Mecánicas del Jugador
- ✅ Movimiento fluido con aceleración
- ✅ Doble salto para navegación vertical
- ✅ Dash con invulnerabilidad temporal
- ✅ Sistema de disparo direccional
- ✅ 3 corazones de vida con invulnerabilidad al recibir daño

### Enemigos
- ✅ **Liker**: Patrulla horizontal con detección de bordes
- ✅ **Troll**: Dispara proyectiles cuando el jugador está en rango
- ✅ **Algorithm Boss**: Múltiples fases con patrones de ataque complejos

### Sistemas del Juego
- ✅ Sistema de puntuación
- ✅ Checkpoints para respawn
- ✅ Coleccionables "Orbes de Realidad"
- ✅ UI completa (Menú, HUD, Pausa, Game Over, Victoria)
- ✅ Sistema de audio (música y efectos de sonido)
- ✅ Cámara con seguimiento suave

## 🚀 Configuración del Proyecto en Unity

### Requisitos
- Unity 2021.3 o superior
- TextMeshPro (se importa automáticamente)

### Pasos de Configuración

#### 1. Configuración de Capas (Layers)
Ve a `Edit > Project Settings > Tags and Layers` y añade:
- Layer 6: `Player`
- Layer 7: `Enemy`
- Layer 8: `Ground`
- Layer 9: `Projectile`

#### 2. Configuración de Tags
Asegúrate de tener estos tags:
- `Player`
- `Enemy`
- `Ground`
- `Wall`
- `PlayerProjectile`

#### 3. Configuración de Physics 2D
Ve a `Edit > Project Settings > Physics 2D` y configura la matriz de colisiones:
- Player NO colisiona con PlayerProjectile
- Enemy NO colisiona con Enemy
- Enemy NO colisiona con PlayerProjectile (se maneja por trigger)

#### 4. Configuración del Input Manager
Ve a `Edit > Project Settings > Input` y verifica que existan:
- `Horizontal` (A/D, Left/Right)
- `Jump` (Space)
- `Fire1` (Left Mouse Button)

## 🎨 Estructura del Proyecto

```
Assets/
├── Scripts/
│   ├── Player/
│   │   ├── PlayerController.cs      # Movimiento y mecánicas del jugador
│   │   ├── PlayerCombat.cs          # Sistema de combate
│   │   └── PlayerHealth.cs          # Sistema de vida y daño
│   ├── Enemies/
│   │   ├── Enemy.cs                 # Clase base de enemigos
│   │   ├── LikerEnemy.cs           # Enemigo patrulla
│   │   ├── TrollEnemy.cs           # Enemigo disparador
│   │   └── AlgorithmBoss.cs        # Jefe final
│   ├── Core/
│   │   ├── Projectile.cs           # Sistema de proyectiles
│   │   ├── Checkpoint.cs           # Sistema de checkpoints
│   │   ├── Collectible.cs          # Coleccionables
│   │   ├── CameraFollow.cs         # Cámara que sigue al jugador
│   │   └── PlatformEffector.cs     # Plataformas de un sentido
│   ├── Managers/
│   │   ├── GameManager.cs          # Gestión del estado del juego
│   │   ├── UIManager.cs            # Gestión de UI
│   │   └── AudioManager.cs         # Gestión de audio
│   └── UI/
│       ├── MainMenu.cs             # Menú principal
│       └── PauseMenu.cs            # Menú de pausa
├── Sprites/
│   ├── Player/                     # Sprites del jugador (32x32)
│   ├── Enemies/                    # Sprites de enemigos
│   ├── Environment/                # Tiles y decoración (16x16)
│   └── UI/                         # Elementos de interfaz
├── Scenes/
│   ├── MainMenu.unity              # Escena del menú principal
│   └── TestLevel.unity             # Nivel de prueba
├── Prefabs/                        # Prefabs de jugador, enemigos, etc.
└── Audio/                          # Música y efectos de sonido
```

## 🎯 Guía de Implementación en Unity

### Paso 1: Crear las Escenas

#### MainMenu Scene
1. Crear nueva escena: `MainMenu`
2. Agregar un Canvas con UI Scale Mode: `Scale With Screen Size`
3. Añadir:
   - TextMeshPro para el título "p(doom)"
   - Botón "Jugar" → Asignar `MainMenu.PlayGame()`
   - Botón "Salir" → Asignar `MainMenu.QuitGame()`
4. Agregar GameObject vacío "AudioManager" con script `AudioManager`
5. Agregar GameObject vacío "GameManager" con script `GameManager`

#### TestLevel Scene
1. Crear nueva escena: `TestLevel`
2. Configurar cámara Main Camera con:
   - Background color: Negro o gris oscuro
   - Size: 5 (para vista 2D)
   - Añadir script `CameraFollow`

### Paso 2: Crear el Jugador

1. Crear GameObject 2D → Sprite → Square, nombrar "Player"
2. Configurar:
   - Tag: `Player`
   - Layer: `Player`
   - Add Component: `Rigidbody2D`
     - Gravity Scale: 3
     - Constraints: Freeze Rotation Z
   - Add Component: `BoxCollider2D`
   - Add Component: `PlayerController`
   - Add Component: `PlayerCombat`
   - Add Component: `PlayerHealth`
3. Crear hijo "GroundCheck":
   - Position: (0, -0.6, 0)
   - Asignar a GroundCheck en PlayerController
4. Crear hijo "FirePoint":
   - Position: (0.5, 0, 0)
   - Asignar a FirePoint en PlayerCombat
5. Guardar como Prefab en `Assets/Prefabs/Player.prefab`

### Paso 3: Crear Proyectil del Jugador

1. Crear GameObject 2D → Sprite → Circle, nombrar "PlayerProjectile"
2. Configurar:
   - Tag: `PlayerProjectile`
   - Layer: `Projectile`
   - Scale: (0.3, 0.3, 1)
   - Color: Cyan o azul
   - Add Component: `Rigidbody2D`
     - Gravity Scale: 0
     - Constraints: Freeze Rotation Z
   - Add Component: `CircleCollider2D`
     - Is Trigger: ✓
   - Add Component: `Projectile`
3. Guardar como Prefab
4. Asignar prefab al PlayerCombat del jugador

### Paso 4: Crear Enemigo Liker

1. Crear GameObject 2D → Sprite → Square, nombrar "LikerEnemy"
2. Configurar:
   - Tag: `Enemy`
   - Layer: `Enemy`
   - Color: Rosa/Rojo
   - Scale: (0.8, 0.8, 1)
   - Add Component: `Rigidbody2D`
     - Gravity Scale: 3
     - Constraints: Freeze Rotation Z
   - Add Component: `BoxCollider2D`
   - Add Component: `LikerEnemy`
     - Move Speed: 2
     - Patrol Distance: 5
3. Crear hijo "EdgeCheck":
   - Position: (0.5, -0.5, 0)
   - Asignar a EdgeCheck en LikerEnemy
4. Guardar como Prefab

### Paso 5: Crear Enemigo Troll

1. Crear GameObject 2D → Sprite → Square, nombrar "TrollEnemy"
2. Configurar:
   - Tag: `Enemy`
   - Layer: `Enemy`
   - Color: Morado oscuro
   - Scale: (1, 1, 1)
   - Add Component: `Rigidbody2D`
     - Gravity Scale: 3
     - Constraints: Freeze Rotation Z
   - Add Component: `BoxCollider2D`
   - Add Component: `TrollEnemy`
     - Detection Range: 10
     - Fire Rate: 2
3. Crear proyectil enemigo (similar a PlayerProjectile):
   - Color: Rojo
   - Tag: `EnemyProjectile`
   - Layer: `Projectile`
4. Crear hijo "FirePoint" y asignar
5. Asignar proyectil enemigo al TrollEnemy
6. Guardar como Prefab

### Paso 6: Crear Boss Algorithm

1. Crear GameObject 2D → Sprite → Square, nombrar "AlgorithmBoss"
2. Configurar:
   - Tag: `Enemy`
   - Layer: `Enemy`
   - Color: Verde Matrix
   - Scale: (2, 2, 1)
   - Add Component: `Rigidbody2D`
     - Gravity Scale: 0 (flota)
     - Constraints: Freeze Rotation Z
   - Add Component: `BoxCollider2D`
   - Add Component: `AlgorithmBoss`
3. Crear múltiples hijos "FirePoint" (4 puntos cardinales)
4. Asignar array de FirePoints al boss
5. Guardar como Prefab

### Paso 7: Crear Checkpoint

1. Crear GameObject 2D → Sprite → Square, nombrar "Checkpoint"
2. Configurar:
   - Tag: `Checkpoint`
   - Color: Gris (inactive)
   - Scale: (0.5, 1.5, 1)
   - Add Component: `BoxCollider2D`
     - Is Trigger: ✓
   - Add Component: `Checkpoint`
3. Guardar como Prefab

### Paso 8: Crear Coleccionable

1. Crear GameObject 2D → Sprite → Circle, nombrar "Collectible"
2. Configurar:
   - Tag: `Collectible`
   - Color: Dorado/Amarillo
   - Scale: (0.4, 0.4, 1)
   - Add Component: `CircleCollider2D`
     - Is Trigger: ✓
   - Add Component: `Collectible`
3. Guardar como Prefab

### Paso 9: Crear Plataformas

1. Crear GameObject 2D → Sprite → Square, nombrar "Platform"
2. Configurar:
   - Tag: `Ground`
   - Layer: `Ground`
   - Color: Gris oscuro
   - Scale según necesidad (ej: 10, 1, 1)
   - Add Component: `BoxCollider2D`
3. Para plataformas de un sentido:
   - Add Component: `PlatformEffector2D`
   - En BoxCollider2D: marcar "Used By Effector"
4. Guardar como Prefab

### Paso 10: Configurar UI del Nivel

1. Crear Canvas en TestLevel
2. Agregar GameObject vacío "UIManager" con script `UIManager`
3. Crear HUD:
   - Panel "HUD" (top-left)
   - TextMeshPro "ScoreText"
   - Images para corazones (x3)
   - Image "DashCooldownFill" con tipo "Filled"
4. Crear Panel "PausePanel" (inicialmente desactivado):
   - TextMeshPro "PAUSED"
   - Botón "Resume" → `UIManager.OnResumeButton()`
   - Botón "Restart" → `UIManager.OnRestartButton()`
   - Botón "Main Menu" → `UIManager.OnMainMenuButton()`
5. Crear Panel "GameOverPanel" (inicialmente desactivado):
   - TextMeshPro "GAME OVER"
   - TextMeshPro "ScoreText"
   - Botones Restart y Main Menu
6. Crear Panel "VictoryPanel" (inicialmente desactivado):
   - TextMeshPro "VICTORY!"
   - TextMeshPro para Score, Time, Collectibles
   - Botones Restart y Main Menu
7. Asignar todas las referencias en UIManager

### Paso 11: Diseñar el Nivel de Prueba

Crear 5 zonas en TestLevel:

**Zona 1: Tutorial (X: 0-20)**
- Plataformas simples
- 2-3 plataformas para aprender el salto
- 1 coleccionable

**Zona 2: Enemigos Básicos (X: 20-40)**
- 2 Liker enemies
- Plataformas en diferentes alturas
- Checkpoint

**Zona 3: Coleccionables (X: 40-60)**
- Plataformas desafiantes
- 5-6 coleccionables
- 1 Troll enemy en posición elevada

**Zona 4: Combate Mixto (X: 60-80)**
- Combinación de Likers y Trolls
- Plataformas móviles (opcional)
- Checkpoint

**Zona 5: Arena del Boss (X: 80-100)**
- Plataforma grande central
- Plataformas periféricas para esquivar
- Algorithm Boss en el centro
- Checkpoint antes de entrar

### Paso 12: Configurar Build Settings

1. Ve a `File > Build Settings`
2. Añade escenas en orden:
   - MainMenu (índice 0)
   - TestLevel (índice 1)
3. Configura Platform: PC, Mac & Linux Standalone
4. Target Platform: Windows

## 🎨 Guía de Sprites Placeholder

### Player Sprite (32x32)
```
- Base: Cuadrado blanco/gris claro
- Detalles: 2 puntos para ojos, línea para boca
- Animaciones: Solo cambiar posición, no necesitas frames adicionales inicialmente
```

### Enemy Sprites
- **Liker**: Corazón rojo con ojos (24x24)
- **Troll**: Cuadrado morado con expresión enojada (32x32)
- **Algorithm**: Grid/matriz verde, aspecto de código (64x64)

### Environment
- **Platform Tile**: Cuadrado gris con borde (16x16)
- **Background**: Degradado oscuro (azul oscuro a negro)

### UI
- **Heart**: Sprite de corazón 16x16, rojo

## 🔊 Audio Placeholder

Puedes usar sonidos simples o descargar de sitios gratuitos como:
- [Freesound.org](https://freesound.org/)
- [OpenGameArt.org](https://opengameart.org/)

Sonidos necesarios:
- Jump, Dash, Shoot
- PlayerDamage, PlayerDeath
- EnemyDeath, EnemyShoot, BossDeath
- Collect, Checkpoint
- MenuMusic, LevelMusic

## 🐛 Troubleshooting

### El jugador no salta
- Verifica que GroundCheck esté asignado
- Revisa que el Layer "Ground" esté configurado
- Asegúrate que las plataformas tengan Layer "Ground"

### Los enemigos no disparan
- Verifica que el prefab de proyectil esté asignado
- Comprueba que FirePoint esté asignado
- Revisa que el jugador tenga Tag "Player"

### La UI no se actualiza
- Asegúrate que UIManager esté en la escena
- Verifica que todas las referencias estén asignadas
- Comprueba que los eventos estén suscritos

### El audio no suena
- Verifica que AudioManager esté presente
- Comprueba que los AudioClips estén asignados
- Revisa que los nombres coincidan en el código

## 📝 Próximos Pasos

Para expandir el juego:
1. Añadir más niveles con diferentes redes sociales
2. Implementar sistema de power-ups
3. Agregar más tipos de enemigos
4. Crear animaciones de sprites reales
5. Añadir partículas y efectos visuales
6. Implementar sistema de guardado
7. Agregar más patrones de ataque al boss
8. Crear tutorial interactivo

## 📄 Licencia

Este proyecto es de código abierto bajo la licencia MIT.

## 👤 Autor

Proyecto creado como demostración de game design y desarrollo en Unity.

---

**¡Buena suerte desconectando el futuro distópico!** 🎮
