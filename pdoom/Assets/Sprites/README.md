# Sprites para p(doom)

## 📁 Estructura de Carpetas

Esta carpeta contiene todos los sprites del juego organizados por categoría.

```
Sprites/
├── Player/          # Sprites del jugador (32x32)
├── Enemies/         # Sprites de enemigos
├── Environment/     # Tiles y decoración (16x16)
└── UI/              # Elementos de interfaz
```

## 🎨 Guía de Sprites

### Player/ (32x32 pixels)

**Sprites Necesarios:**
- `player_idle.png` - Estado idle
- `player_run_1.png` - Frame 1 de correr
- `player_run_2.png` - Frame 2 de correr
- `player_jump.png` - Estado saltando
- `player_dash.png` - Estado de dash

**Paleta de Colores:**
- Primario: Cyan (#00E5FF)
- Secundario: Blanco (#FFFFFF)
- Outline: Negro o azul muy oscuro

**Estilo:**
- Pixel art limpio
- Outline marcado de 1 pixel
- Forma humanóide simple
- 2 píxeles para los ojos

### Enemies/

#### Liker (24x24 pixels)

**Archivo:** `liker_enemy.png`

**Diseño:**
- Forma de corazón o ícono de like
- Color rosa/rojo brillante (#FF1744)
- 2 ojos simples (2x2 pixels cada uno)
- Expresión neutral u obsesiva
- Outline negro de 1 pixel

#### Troll (32x32 pixels)

**Archivo:** `troll_enemy.png`

**Diseño:**
- Burbuja de diálogo o cuadrado
- Color morado oscuro (#6A1B9A)
- Expresión enojada/hostil
- Símbolos de insulto opcionales (@#!%)
- Outline negro de 1 pixel

#### Algorithm Boss (64x64 pixels)

**Archivo:** `algorithm_boss.png`

**Diseño:**
- Matriz de código o cuadrícula
- Color verde Matrix (#00FF41)
- Aspecto de múltiples capas
- Efecto de "glitch" opcional
- Más complejo que enemigos normales

### Environment/

#### Platform Tile (16x16 pixels)

**Archivo:** `platform_tile.png`

**Diseño:**
- Patrón tileable (se repite sin costuras)
- Color gris tech (#424242)
- Detalles de circuitos o tech opcional
- Borde superior más claro para contraste
- Debe verse bien cuando se escala

#### Background Elements (Varios tamaños)

**Archivos opcionales:**
- `bg_gradient.png` - Degradado de fondo
- `bg_tech_detail_1.png` - Detalles decorativos
- `bg_tech_detail_2.png` - Más decoración

### UI/

#### Heart (16x16 pixels)

**Archivo:** `ui_heart.png`

**Diseño:**
- Corazón pixel art clásico
- Color rojo (#F44336)
- Versión llena para vida activa
- (Opcional) Versión vacía/gris para vida perdida

#### Dash Indicator (32x32 pixels)

**Archivo:** `ui_dash_icon.png`

**Diseño:**
- Flecha o símbolo de velocidad
- Color cyan (#00E5FF)
- Contorno claro
- Visible cuando se escala a 50x50 en UI

#### Collectible Icon (16x16 pixels)

**Archivo:** `collectible_orb.png`

**Diseño:**
- Esfera u orbe
- Color dorado/amarillo (#FFD700)
- Brillo/highlight en un lado
- Puede tener animación de rotación

## 🖼️ Especificaciones Técnicas

### Configuración de Import en Unity

Para cada sprite, configura en Unity:

1. **Texture Type:** Sprite (2D and UI)
2. **Pixels Per Unit:** 16 (para 16x16 tiles) o 32 (para sprites de personajes)
3. **Filter Mode:** Point (no filter) - ¡Importante para pixel art!
4. **Compression:** None
5. **Max Size:** 1024 o 2048

### Formato de Archivo

- **Formato recomendado:** PNG con transparencia
- **Fondo:** Transparente (no blanco)
- **Compresión:** Sin compresión o lossless

### Paleta de Colores del Juego

```
Jugador:
- Cyan: #00E5FF
- Blanco: #FFFFFF

Enemigos:
- Liker: #FF1744 (Rosa/Rojo)
- Troll: #6A1B9A (Morado)
- Algorithm: #00FF41 (Verde Matrix)

Entorno:
- Fondo oscuro: #1A1A2E
- Negro: #000000
- Plataforma: #424242 (Gris)

UI:
- Vida: #F44336 (Rojo)
- Dorado: #FFD700 (Coleccionables)
```

## 🎨 Herramientas Recomendadas

### Software para Pixel Art

**Gratuito:**
- [Piskel](https://www.piskelapp.com/) - Web-based, muy intuitivo
- [GIMP](https://www.gimp.org/) - Poderoso editor de imágenes
- [Aseprite](https://www.aseprite.org/) - Excelente, de pago pero vale la pena

**Online:**
- [Pixilart](https://www.pixilart.com/)
- [Lospec Pixel Editor](https://lospec.com/pixel-editor/)

### Recursos Gratuitos

Si no quieres crear sprites desde cero:

- [OpenGameArt.org](https://opengameart.org/)
- [Itch.io Game Assets](https://itch.io/game-assets/free)
- [Kenney.nl](https://kenney.nl/assets) - Assets gratuitos de alta calidad

## 📝 Placeholders

Para desarrollo inicial, puedes usar:

### Player
```
- Cuadrado cyan (32x32)
- 2 puntos negros para ojos
- Línea para boca
```

### Enemies
```
- Liker: Cuadrado rosa (24x24)
- Troll: Cuadrado morado (32x32)
- Boss: Cuadrado verde (64x64)
Todos con caras simples (ojos + boca)
```

### Environment
```
- Platform: Rectángulo gris (16x16)
- Background: Color sólido oscuro
```

### UI
```
- Heart: Cuadrado rojo (16x16)
- Icons: Formas geométricas simples
```

## 🔄 Animaciones

### Player Animations

Si usas Animator:

**Idle:**
- 2 frames alternando
- Duración: 0.5s por frame

**Run:**
- 2-4 frames
- Duración: 0.1s por frame

**Jump:**
- 1 frame estático

**Dash:**
- 1 frame con efecto de motion blur (opcional)

### Enemy Animations

**Liker:**
- 2 frames de walk
- 0.2s por frame

**Troll:**
- Idle con 2 frames
- 0.5s por frame

**Boss:**
- Idle con efecto de glitch (2-3 frames)
- 0.3s por frame

## ✅ Checklist de Sprites

### Mínimo Viable

- [ ] Player sprite (puede ser placeholder)
- [ ] Liker enemy sprite
- [ ] Troll enemy sprite
- [ ] Boss sprite
- [ ] Platform tile
- [ ] Projectile sprites (círculos de colores)
- [ ] Heart UI icon
- [ ] Collectible orb

### Ideal

- [ ] Player con animaciones (idle, run, jump, dash)
- [ ] Enemy con animaciones
- [ ] Background layers
- [ ] Efectos de partículas
- [ ] UI completa con estilo consistente

---

**Nota:** Durante el prototipo, está perfectamente bien usar sprites placeholder simples (cuadrados y círculos de colores). Lo importante es que el gameplay funcione. Los sprites pueden mejorarse después.
