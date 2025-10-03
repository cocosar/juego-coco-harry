# Guía Rápida de Setup en Unity

Esta guía te ayudará a configurar el proyecto p(doom) en Unity paso a paso.

## 📋 Checklist Pre-configuración

- [ ] Unity 2021.3 o superior instalado
- [ ] Proyecto Unity 2D creado
- [ ] Todos los scripts copiados a las carpetas correctas

## ⚙️ Configuración Inicial

### 1. Tags y Layers (5 minutos)

#### Tags
`Edit > Project Settings > Tags and Layers > Tags`

Añadir los siguientes tags:
```
- Player
- Enemy
- Ground
- Wall
- PlayerProjectile
- EnemyProjectile
- Checkpoint
- Collectible
```

#### Layers
`Edit > Project Settings > Tags and Layers > Layers`

Configurar layers:
```
Layer 6: Player
Layer 7: Enemy
Layer 8: Ground
Layer 9: Projectile
```

### 2. Physics 2D Configuration (3 minutos)

`Edit > Project Settings > Physics 2D`

**Layer Collision Matrix:**
- ✅ Player colisiona con: Ground, Enemy
- ❌ Player NO colisiona con: PlayerProjectile, Player
- ✅ Enemy colisiona con: Ground, Player
- ❌ Enemy NO colisiona con: Enemy, EnemyProjectile
- ✅ Projectile colisiona con: Ground
- ❌ Projectile NO colisiona con: Projectile

### 3. Input Configuration (Ya configurado por defecto)

`Edit > Project Settings > Input Manager`

Verificar que existan:
- Horizontal (A/D, Left/Right Arrow)
- Vertical (W/S, Up/Down Arrow)
- Jump (Space)
- Fire1 (Left Mouse Button)

## 🎮 Crear Prefabs

### Prefab: Player (10 minutos)

1. Crear GameObject: `GameObject > 2D Object > Sprite > Square`
2. Renombrar a "Player"
3. Configurar:
   ```
   Tag: Player
   Layer: Player
   Transform: Position (0, 1, 0), Scale (1, 1, 1)
   Sprite Color: Blanco o Cyan claro
   ```

4. Añadir componentes:
   ```
   - Rigidbody2D
     * Gravity Scale: 3
     * Collision Detection: Continuous
     * Constraints: Freeze Rotation Z
   
   - BoxCollider2D
     * Size: (0.9, 0.9) para evitar trabarse en paredes
   
   - PlayerController (script)
   - PlayerCombat (script)
   - PlayerHealth (script)
   ```

5. Crear hijos del Player:
   
   **GroundCheck:**
   ```
   - Empty GameObject
   - Position: (0, -0.5, 0)
   - Asignar en PlayerController > Ground Check
   - Ground Check Radius: 0.2
   - Ground Layer: Ground
   ```

   **FirePoint:**
   ```
   - Empty GameObject
   - Position: (0.6, 0, 0)
   - Asignar en PlayerCombat > Fire Point
   ```

6. Guardar: `Assets/Prefabs/Player.prefab`

### Prefab: PlayerProjectile (5 minutos)

1. Crear: `GameObject > 2D Object > Sprite > Circle`
2. Renombrar a "PlayerProjectile"
3. Configurar:
   ```
   Tag: PlayerProjectile
   Layer: Projectile
   Scale: (0.3, 0.3, 1)
   Color: Cyan brillante
   ```

4. Componentes:
   ```
   - Rigidbody2D
     * Gravity Scale: 0
     * Constraints: Freeze Rotation Z
   
   - CircleCollider2D
     * Is Trigger: ✓
   
   - Projectile (script)
   ```

5. Guardar: `Assets/Prefabs/PlayerProjectile.prefab`
6. Asignar a PlayerCombat del Player en "Projectile Prefab"

### Prefab: EnemyProjectile (3 minutos)

1. Duplicar PlayerProjectile
2. Renombrar a "EnemyProjectile"
3. Configurar:
   ```
   Tag: EnemyProjectile
   Color: Rojo
   ```

4. Guardar: `Assets/Prefabs/EnemyProjectile.prefab`

### Prefab: LikerEnemy (8 minutos)

1. Crear: `GameObject > 2D Object > Sprite > Square`
2. Renombrar a "LikerEnemy"
3. Configurar:
   ```
   Tag: Enemy
   Layer: Enemy
   Scale: (0.8, 0.8, 1)
   Color: Rosa/Rojo (#FF1744)
   ```

4. Componentes:
   ```
   - Rigidbody2D
     * Gravity Scale: 3
     * Constraints: Freeze Rotation Z
   
   - BoxCollider2D
   
   - LikerEnemy (script)
     * Move Speed: 2
     * Patrol Distance: 5
     * Ground Layer: Ground
   ```

5. Crear hijo "EdgeCheck":
   ```
   - Empty GameObject
   - Position: (0.5, -0.5, 0)
   - Asignar en LikerEnemy > Edge Check
   - Edge Check Distance: 0.5
   ```

6. Guardar: `Assets/Prefabs/LikerEnemy.prefab`

### Prefab: TrollEnemy (8 minutos)

1. Crear: `GameObject > 2D Object > Sprite > Square`
2. Renombrar a "TrollEnemy"
3. Configurar:
   ```
   Tag: Enemy
   Layer: Enemy
   Scale: (1, 1, 1)
   Color: Morado oscuro (#6A1B9A)
   ```

4. Componentes:
   ```
   - Rigidbody2D
     * Gravity Scale: 3
     * Constraints: Freeze Rotation Z
   
   - BoxCollider2D
   
   - TrollEnemy (script)
     * Detection Range: 10
     * Fire Rate: 2
     * Projectile Speed: 8
   ```

5. Crear hijo "FirePoint":
   ```
   - Position: (0.6, 0, 0)
   - Asignar en TrollEnemy > Fire Point
   ```

6. Asignar EnemyProjectile prefab al TrollEnemy
7. Guardar: `Assets/Prefabs/TrollEnemy.prefab`

### Prefab: AlgorithmBoss (10 minutos)

1. Crear: `GameObject > 2D Object > Sprite > Square`
2. Renombrar a "AlgorithmBoss"
3. Configurar:
   ```
   Tag: Enemy
   Layer: Enemy
   Scale: (2, 2, 1)
   Color: Verde Matrix (#00FF41)
   ```

4. Componentes:
   ```
   - Rigidbody2D
     * Gravity Scale: 0 (flota en el aire)
     * Constraints: Freeze Rotation Z
   
   - BoxCollider2D
   
   - AlgorithmBoss (script)
     * Projectile Speed: 10
     * Fire Rate: 1.5
     * Move Speed: 3
     * Pattern Radius: 5
   ```

5. Crear 4 hijos "FirePoint" (Norte, Sur, Este, Oeste):
   ```
   FirePoint_N: Position (0, 1.2, 0)
   FirePoint_S: Position (0, -1.2, 0)
   FirePoint_E: Position (1.2, 0, 0)
   FirePoint_W: Position (-1.2, 0, 0)
   ```
   

6. Asignar array de FirePoints (Size: 4) en AlgorithmBoss
7. Asignar EnemyProjectile prefab
8. Guardar: `Assets/Prefabs/AlgorithmBoss.prefab`

### Prefab: Checkpoint (5 minutos)

1. Crear: `GameObject > 2D Object > Sprite > Square`
2. Renombrar a "Checkpoint"
3. Configurar:
   ```
   Tag: Checkpoint
   Scale: (0.5, 1.5, 1)
   Color: Gris (#757575)
   ```

4. Componentes:
   ```
   - BoxCollider2D
     * Is Trigger: ✓
   
   - Checkpoint (script)
     * Inactive Color: Gris (#757575)
     * Active Color: Verde (#4CAF50)
   ```

5. Guardar: `Assets/Prefabs/Checkpoint.prefab`

### Prefab: Collectible (5 minutos)

1. Crear: `GameObject > 2D Object > Sprite > Circle`
2. Renombrar a "Collectible"
3. Configurar:
   ```
   Tag: Collectible
   Scale: (0.4, 0.4, 1)
   Color: Dorado (#FFD700)
   ```

4. Componentes:
   ```
   - CircleCollider2D
     * Is Trigger: ✓
   
   - Collectible (script)
     * Score Value: 5
     * Rotation Speed: 100
     * Bob Speed: 2
     * Bob Height: 0.3
   ```

5. Guardar: `Assets/Prefabs/Collectible.prefab`

### Prefab: Platform (5 minutos)

1. Crear: `GameObject > 2D Object > Sprite > Square`
2. Renombrar a "Platform"
3. Configurar:
   ```
   Tag: Ground
   Layer: Ground
   Scale: (5, 0.5, 1) [ajustar según necesidad]
   Color: Gris oscuro (#424242)
   ```

4. Componentes:
   ```
   - BoxCollider2D
   ```

5. Guardar: `Assets/Prefabs/Platform.prefab`

### Prefab: OneWayPlatform (5 minutos)

1. Duplicar Platform
2. Renombrar a "OneWayPlatform"
3. Añadir componentes:
   ```
   - PlatformEffector2D
     * Use One Way: ✓
     * Surface Arc: 180
   
   - En BoxCollider2D:
     * Used By Effector: ✓
   ```

4. Guardar: `Assets/Prefabs/OneWayPlatform.prefab`

## 🎬 Crear Escenas

### Scene: MainMenu (15 minutos)

1. Crear nueva escena: `File > New Scene > 2D`
2. Guardar como: `Assets/Scenes/MainMenu.unity`

**Configurar Cámara:**
```
- Background: Negro (#000000)
- Size: 5
```

**Crear Canvas:**
```
GameObject > UI > Canvas
- Render Mode: Screen Space - Overlay
- Canvas Scaler:
  * UI Scale Mode: Scale With Screen Size
  * Reference Resolution: 1920 x 1080
```

**Añadir elementos UI:**

1. **Título del juego:**
   ```
   GameObject > UI > Text - TextMeshPro (aceptar importar TMP)
   - Nombre: "TitleText"
   - Text: "p(doom)"
   - Font Size: 120
   - Alignment: Center, Middle
   - Color: Rojo/Cyan degradado
   - Anchor Preset: Top-Center
   - Position: (0, -200, 0)
   ```


2. **Panel de botones:**
   ```
   GameObject > UI > Panel
   - Nombre: "ButtonPanel"
   - Color: Transparente (Alpha: 0)
   - Anchor: Center
   - Añadir: Vertical Layout Group
     * Spacing: 20
     * Child Alignment: Middle Center
   ```

3. **Botón Jugar:**
   ```
   GameObject > UI > Button - TextMeshPro
   - Padre: ButtonPanel
   - Nombre: "PlayButton"
   - Text: "JUGAR"
   - Width: 300, Height: 80
   - OnClick(): MainMenu.PlayGame()
   ```

4. **Botón Salir:**
   ```
   GameObject > UI > Button - TextMeshPro
   - Padre: ButtonPanel
   - Nombre: "QuitButton"
   - Text: "SALIR"
   - Width: 300, Height: 80
   - OnClick(): MainMenu.QuitGame()
   ```

**Crear Managers:**

1. **GameManager:**
   ```
   GameObject > Create Empty
   - Nombre: "GameManager"
   - Add Component: GameManager (script)
   ```

2. **AudioManager:**
   ```
   GameObject > Create Empty
   - Nombre: "AudioManager"
   - Add Component: AudioManager (script)
   ```

3. **MainMenuController:**
   ```
   GameObject > Create Empty
   - Nombre: "MainMenuController"
   - Add Component: MainMenu (script)
   - Asignar botones a OnClick events
   ```

### Scene: TestLevel (30-45 minutos)

1. Crear nueva escena: `File > New Scene > 2D`
2. Guardar como: `Assets/Scenes/TestLevel.unity`

**Configurar Cámara:**
```
- Background: Azul oscuro (#1A1A2E)
- Size: 5
- Add Component: CameraFollow
  * Smooth Speed: 0.125
  * Offset: (0, 2, -10)
  * Use Bounds: ✓
  * Min Bounds: (-5, 0)
  * Max Bounds: (100, 20)
```

**Añadir Player:**
```
- Arrastrar prefab Player a la escena
- Position: (0, 2, 0)
- Asignar al CameraFollow como Target
```

**Crear Plataformas (Zona 1: Tutorial):**
```
Plataforma 1 (Suelo inicial):
- Position: (5, 0, 0), Scale: (15, 1, 1)

Plataforma 2 (Primer salto):
- Position: (15, 2, 0), Scale: (5, 1, 1)

Plataforma 3 (Doble salto):
- Position: (22, 4, 0), Scale: (5, 1, 1)
```

**Añadir Coleccionables (Zona 1):**
```
- Position: (12, 1, 0)
- Position: (18, 3.5, 0)
```

**Zona 2: Enemigos (X: 20-40):**
```
Plataforma Base:
- Position: (30, 0, 0), Scale: (20, 1, 1)

Liker Enemy 1:
- Position: (25, 1, 0)

Liker Enemy 2:
- Position: (35, 1, 0)

Checkpoint:
- Position: (40, 2, 0)
```

**Zona 3: Coleccionables (X: 40-60):**
```
Múltiples plataformas en diferentes alturas
5-6 Collectibles
1 Troll Enemy en posición elevada: (55, 6, 0)
```

**Zona 4: Combate Mixto (X: 60-80):**
```
2 Likers + 1 Troll
Plataformas desafiantes
Checkpoint en (80, 2, 0)
```

**Zona 5: Arena del Boss (X: 80-100):**
```
Plataforma grande central:
- Position: (90, 0, 0), Scale: (25, 1, 1)

Plataformas periféricas:
- Position: (85, 3, 0), Scale: (3, 1, 1)
- Position: (95, 3, 0), Scale: (3, 1, 1)
- Position: (90, 6, 0), Scale: (3, 1, 1)

Algorithm Boss:
- Position: (90, 8, 0)
```

**Crear UI del Nivel:**

1. **Canvas:**
   ```
   GameObject > UI > Canvas
   
   Configuración del Canvas:
   - Render Mode: Screen Space - Overlay
   - Canvas Scaler:
     * UI Scale Mode: Scale With Screen Size
     * Reference Resolution: 1920 x 1080
     * Match: 0.5 (balance entre width y height)
   ```

2. **HUD Panel:**
   ```
   GameObject > UI > Panel
   - Nombre: "HUD"
   - Anchor: Top-Left
   - Width: 300, Height: 150
   - Color: Semi-transparente (#000000, Alpha: 0.5)
   ```

3. **Score Text:**
   ```
   Hijo de HUD
   - TextMeshPro
   - Text: "Score: 0"
   - Position: Top of panel
   ```

4. **Health Hearts:**
   ```
   3 UI Images en HUD
   - Sprite: Cuadrado rojo (placeholder para corazón)
   - Size: 32x32
   - Horizontal Layout Group
   ```

5. **Dash Cooldown:**
   ```
   UI Image
   - Image Type: Filled
   - Fill Method: Radial 360
   - Size: 50x50
   - Position: Bottom-right de HUD
   ```
TODO:
6. **Pause Panel:** (Desactivado inicialmente)
   ```
   GameObject > UI > Panel
   - Nombre: "PausePanel"
   - Full Screen
   - Color: Semi-transparente oscuro
   - Hijos:
     * TextMeshPro "PAUSED"
     * Button "Resume" → UIManager.OnResumeButton()
     * Button "Restart" → UIManager.OnRestartButton()
     * Button "Main Menu" → UIManager.OnMainMenuButton()
   - Active: ✗
   ```
TODO:
7. **Game Over Panel:** (Desactivado inicialmente)
   ```
   Similar a Pause Panel
   - Texto: "GAME OVER"
   - TextMeshPro para mostrar score
   - Botones: Restart, Main Menu
   - Active: ✗
   ```
TODO:
8. **Victory Panel:** (Desactivado inicialmente)
   ```
   Similar estructura
   - Texto: "VICTORY!"
   - TextMeshPro: Score, Time, Collectibles
   - Botones: Restart, Main Menu
   - Active: ✗
   ```

9. **UIManager GameObject:**
   ```
   GameObject > Create Empty
   - Nombre: "UIManager"
   - Add Component: UIManager (script)
   - Asignar TODAS las referencias:
     * Health Hearts (array de 3)
     * Score Text
     * Dash Cooldown Fill
     * Pause Panel
     * Game Over Panel
     * Victory Panel
     * Game Over Score Text
     * Victory Score/Time/Collectibles Texts
   ```

## 🔧 Build Settings

1. `File > Build Settings`
2. Añadir escenas:
   ```
   - MainMenu (índice 0)
   - TestLevel (índice 1)
   ```
3. Platform: PC, Mac & Linux Standalone
4. Target Platform: Windows
5. Architecture: x86_64

## ✅ Verificación Final

### Checklist de Testing:

- [ ] Player se mueve con A/D
- [ ] Player salta con Space
- [ ] Doble salto funciona
- [ ] Dash funciona con Shift (cooldown visible en UI)
- [ ] Disparar funciona con Click Izquierdo
- [ ] Proyectiles destruyen enemigos
- [ ] Enemigos Liker patrullan
- [ ] Enemigos Troll disparan cuando el player está cerca
- [ ] Boss se mueve en patrón y dispara
- [ ] Checkpoints se activan (cambian de color)
- [ ] Coleccionables suman puntos y desaparecen
- [ ] HUD muestra vida correctamente
- [ ] Tomar daño reduce corazones
- [ ] Morir respawnea en checkpoint
- [ ] Derrotar al boss muestra pantalla de victoria
- [ ] ESC pausa el juego
- [ ] Todos los botones funcionan
- [ ] Se puede volver al menú principal

## 🎨 Próximos Pasos (Opcional)

1. Importar sprites de pixel art reales
2. Añadir música y sonidos de assets gratuitos
3. Crear más niveles
4. Añadir partículas y efectos visuales
5. Implementar animaciones con Animator

---

**¡Configuración completa! Ahora puedes jugar p(doom)** 🎮
