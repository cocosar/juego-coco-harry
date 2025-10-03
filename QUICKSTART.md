# p(doom) - Inicio Rápido ⚡

Esta es una guía ultra-condensada para poner el juego en marcha en **30-60 minutos**.

## 🎯 Prerrequisitos (5 min)

1. ✅ Unity 2021.3+ instalado
2. ✅ Este proyecto descargado/clonado
3. ✅ Conocimientos básicos de Unity

## 🚀 Pasos Rápidos

### 1. Crear Proyecto Unity (2 min)

```
1. Abrir Unity Hub
2. New Project → 2D (Core/URP)
3. Nombre: p(doom)
4. Crear
```

### 2. Copiar Scripts (1 min)

```
Copiar la carpeta Assets/ de este proyecto
a la carpeta Assets/ de tu proyecto Unity
```

### 3. Configurar Unity (5 min)

**Tags:** `Edit > Project Settings > Tags and Layers`
```
Añadir: Player, Enemy, Ground, PlayerProjectile
```

**Layers:**
```
Layer 6: Player
Layer 7: Enemy
Layer 8: Ground
Layer 9: Projectile
```

**Physics 2D:** `Edit > Project Settings > Physics 2D`
```
Player NO colisiona con PlayerProjectile
Enemy NO colisiona con Enemy
```

### 4. Crear Prefab del Jugador (5 min)

```
1. GameObject > 2D Object > Sprite > Square → "Player"
2. Tag: Player, Layer: Player
3. Color: Cyan (#00E5FF)
4. Añadir componentes:
   - Rigidbody2D (Gravity: 3, Freeze Rotation Z)
   - BoxCollider2D (Size: 0.9, 0.9)
   - PlayerController
   - PlayerCombat
   - PlayerHealth

5. Crear hijo "GroundCheck" en Position (0, -0.5, 0)
6. Crear hijo "FirePoint" en Position (0.6, 0, 0)
7. Asignar referencias en Inspector
8. Guardar como Prefab
```

### 5. Crear Proyectil (3 min)

```
1. GameObject > 2D Object > Sprite > Circle → "PlayerProjectile"
2. Tag: PlayerProjectile, Layer: Projectile
3. Scale: (0.3, 0.3, 1), Color: Cyan
4. Añadir:
   - Rigidbody2D (Gravity: 0)
   - CircleCollider2D (Is Trigger: ✓)
   - Projectile
5. Guardar como Prefab
6. Asignar en PlayerCombat del Player
```

### 6. Crear Enemigo Liker (4 min)

```
1. GameObject > 2D Object > Sprite > Square → "LikerEnemy"
2. Tag: Enemy, Layer: Enemy
3. Scale: (0.8, 0.8, 1), Color: Rosa (#FF1744)
4. Añadir:
   - Rigidbody2D (Gravity: 3, Freeze Rotation Z)
   - BoxCollider2D
   - LikerEnemy (Speed: 2, Distance: 5)
5. Crear hijo "EdgeCheck" en Position (0.5, -0.5, 0)
6. Asignar EdgeCheck, Ground Layer
7. Guardar como Prefab
```

### 7. Crear Plataformas (2 min)

```
1. GameObject > 2D Object > Sprite > Square → "Platform"
2. Tag: Ground, Layer: Ground
3. Scale: (10, 1, 1), Color: Gris (#424242)
4. BoxCollider2D
5. Guardar como Prefab
```

### 8. Crear Escena de Juego (10 min)

```
1. Nueva escena: TestLevel
2. Añadir Cámara Main Camera:
   - Background: Negro
   - Size: 5
   - CameraFollow (asignar Player después)

3. Añadir Player en (0, 2, 0)

4. Añadir Plataformas:
   - Suelo: (0, 0, 0), Scale: (20, 1, 1)
   - Plataforma 1: (10, 3, 0), Scale: (5, 1, 1)
   - Plataforma 2: (20, 5, 0), Scale: (5, 1, 1)

5. Añadir 2 Likers en plataformas

6. Asignar Player a CameraFollow

7. Guardar escena en Assets/Scenes/TestLevel.unity
```

### 9. Crear Managers (5 min)

```
1. GameObject vacío → "GameManager"
   - Añadir componente: GameManager

2. GameObject vacío → "AudioManager"
   - Añadir componente: AudioManager

3. GameObject vacío → "UIManager"
   - Añadir componente: UIManager
   (UI completa es opcional para test inicial)
```

### 10. Probar el Juego (2 min)

```
1. Press Play
2. Controles:
   - A/D: Mover
   - Espacio: Saltar (doble saltar)
   - Shift: Dash
   - Click: Disparar

¿Funciona? ¡Éxito! 🎉
```

## 🎨 UI Básica (Opcional, +15 min)

Si quieres UI rápida:

```
1. Canvas (Screen Space - Overlay)
2. TextMeshPro "ScoreText" → Top-left
3. 3 Images para corazones → Top-left
4. Asignar en UIManager
```

## 📝 Siguiente Nivel

Una vez funcione lo básico:

1. ✅ Lee SETUP_UNITY.md para setup completo
2. ✅ Añade más enemigos (Troll, Boss)
3. ✅ Añade Checkpoints y Coleccionables
4. ✅ Crea UI completa (Menú, Pausa, Game Over)
5. ✅ Diseña el nivel completo según GAME_DESIGN.md
6. ✅ Importa sprites y audio

## ⚠️ Problemas Comunes

**No salta:**
- ¿GroundCheck asignado?
- ¿Plataformas tienen Layer "Ground"?

**No dispara:**
- ¿Proyectil Prefab asignado en PlayerCombat?
- ¿FirePoint asignado?

**Cae a través de plataformas:**
- ¿Plataformas tienen BoxCollider2D?
- ¿Layer "Ground" configurado?

Ver **TROUBLESHOOTING.md** para más ayuda.

## 📚 Documentación Completa

- **README.md** - Visión general y documentación completa
- **SETUP_UNITY.md** - Guía detallada paso a paso
- **GAME_DESIGN.md** - Documento de diseño del juego
- **CONTROLS.md** - Controles y tips de juego
- **TROUBLESHOOTING.md** - Solución de problemas
- **PROJECT_SUMMARY.md** - Resumen ejecutivo del proyecto

## ✨ Resultado Final

Después de estos pasos tendrás:
- ✅ Jugador con movimiento completo
- ✅ Salto y doble salto
- ✅ Dash funcional
- ✅ Sistema de disparo
- ✅ Enemigos patrullando
- ✅ Plataformas básicas
- ✅ Managers del juego

**Tiempo total:** 30-45 minutos para versión básica jugable

---

**¡A jugar y crear!** 🚀

Para el juego completo con todos los sistemas, UI, boss, etc., sigue **SETUP_UNITY.md** (~2-3 horas).
