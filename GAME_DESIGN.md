# p(doom) - Documento de Diseño de Juego

## 📋 Información General

**Título:** p(doom)  
**Género:** Plataformas 2D, Acción  
**Plataforma:** PC (Windows)  
**Motor:** Unity 2D  
**Estilo Visual:** Pixel Art  
**Público Objetivo:** 13+ años  
**Duración:** 15-20 minutos (nivel de prueba)

## 🎯 Concepto Principal

p(doom) es un juego de plataformas 2D con temática distópica donde las redes sociales se han convertido en entidades físicas que amenazan la realidad. El jugador debe enfrentarse a manifestaciones de la validación tóxica, el odio en línea y los algoritmos opresivos.

## 🌍 Narrativa y Ambientación

### Premisa

En un futuro no muy lejano, las redes sociales han evolucionado más allá de simples plataformas digitales. A través de tecnología de realidad aumentada y neural, estas plataformas han ganado influencia directa sobre la realidad física. Los "Likes" se han convertido en una moneda más valiosa que el dinero. Los "Trolls" son entidades de odio puro. Los "Algoritmos" controlan el flujo de información y experiencias.

La humanidad está atrapada en un ciclo de validación digital, incapaz de experimentar la realidad sin filtros. Tú eres uno de los últimos "Desconectados" - personas capaces de percibir y afectar estas entidades digitales. Tu misión: liberar la realidad del control digital.

### Tono

- **Cyberpunk distópico** con elementos de crítica social
- **Satírico** pero con momentos serios
- **Colorido oscuro** - paleta vibrante pero amenazante
- **Tecnológico pero degradado** - belleza digital corrupta

## 🎮 Mecánicas de Juego

### Mecánicas del Jugador

#### Movimiento
- **Caminar/Correr:** Movimiento horizontal básico
- **Salto:** Mecánica principal de navegación vertical
- **Doble Salto:** Permite alcanzar plataformas más altas
- **Dash:** Esquiva rápida con invulnerabilidad temporal
  - Cooldown de 1 segundo
  - Útil para evadir proyectiles y atravesar enemigos

#### Combate
- **Disparo de Desconexión:** Proyectil que elimina entidades digitales
  - Fire Rate: ~3 disparos por segundo
  - Dirección: Según orientación del jugador
  - Daño: 1 hit a enemigos básicos

#### Sistema de Vida
- **3 Corazones** de vida total
- Invulnerabilidad temporal (1.5s) al recibir daño
- Efecto visual de parpadeo durante invulnerabilidad
- Respawn en último checkpoint activo

### Enemigos

#### Liker - "La Validación Tóxica"
**Concepto:** Representa la búsqueda obsesiva de validación en redes sociales.

**Comportamiento:**
- Patrulla horizontalmente entre dos puntos
- Velocidad: Lenta-Media (2 unidades/segundo)
- Rango de patrulla: 5 unidades
- Detección de bordes para evitar caídas
- Daño por contacto: 1 corazón

**Vida:** 1 HP  
**Score:** 10 puntos

**Diseño Visual:**
- Corazón/icono de Like color rosa brillante
- Ojos simples que transmiten obsesión
- Animación: Balanceo sutil mientras patrulla

#### Troll - "El Odio en Línea"
**Concepto:** Representa los comentarios tóxicos y el cyberbullying.

**Comportamiento:**
- Estático o patrulla lenta
- Detecta al jugador en rango de 10 unidades
- Dispara proyectiles de "odio" hacia el jugador
- Fire Rate: 1 disparo cada 2 segundos
- Daño proyectil: 1 corazón

**Vida:** 2 HP  
**Score:** 15 puntos

**Diseño Visual:**
- Burbuja de diálogo morada oscura
- Expresión hostil/enojada
- Proyectiles: Símbolos de insultos (#@!%)

#### Algorithm - "El Jefe Final"
**Concepto:** El algoritmo que controla el flujo de información y manipula la realidad.

**Comportamiento:**
- **Fase 1 (20-11 HP):** Patrón de movimiento en 8, disparo único hacia el jugador
- **Fase 2 (10-6 HP):** Aumenta velocidad, disparo múltiple (spread)
- **Fase 3 (5-1 HP):** Máxima velocidad, disparo circular (8 direcciones)

**Vida:** 20 HP  
**Score:** 100 puntos  
**Victoria:** Derrotarlo completa el nivel

**Diseño Visual:**
- Matriz de código verde (estilo Matrix)
- Forma cuadrada grande (64x64)
- Efecto de glitch visual
- Múltiples puntos de disparo

### Elementos Interactivos

#### Checkpoints
- **Función:** Punto de respawn al morir
- **Activación:** Automática al pasar cerca
- **Visual:** Cambia de gris inactivo a verde activo
- **Sonido:** Confirmación al activar

#### Coleccionables - "Orbes de Realidad"
- **Función:** Aumentan puntuación
- **Valor:** 5 puntos cada uno
- **Visual:** Esfera dorada/amarilla que rota
- **Animación:** Bob vertical suave
- **Sonido:** Tintineo al recolectar

#### Plataformas
- **Normales:** Sólidas, el jugador no puede pasar a través
- **Un Sentido:** Se puede saltar desde abajo, pasar desde arriba
- **Diseño:** Estilo tech distópico, bordes definidos

## 🗺️ Diseño de Nivel

### TestLevel - Estructura

El nivel de prueba es un diseño horizontal lineal que funciona como "vertical slice" completo del juego.

#### Zona 1: Tutorial Implícito (X: 0-20)
**Objetivo:** Enseñar mecánicas básicas sin texto.

- Plataformas simples que requieren saltos básicos
- Introducción gradual de altura
- Primer coleccionable en posición obvia
- Sin enemigos, enfoque en movimiento

**Duración:** 30-60 segundos

#### Zona 2: Primer Contacto (X: 20-40)
**Objetivo:** Introducir enemigos y combate.

- 2-3 enemigos Liker
- Plataformas en diferentes alturas
- Primer checkpoint
- Enseña timing de salto sobre enemigos
- Primer uso obligatorio del disparo

**Duración:** 60-90 segundos

#### Zona 3: Recolección (X: 40-60)
**Objetivo:** Desafío de plataformas con recompensa.

- Plataformas más desafiantes
- 5-6 coleccionables en posiciones arriesgadas
- 1 enemigo Troll en posición elevada
- Enseña uso del dash para esquivar

**Duración:** 45-60 segundos

#### Zona 4: Combate Mixto (X: 60-80)
**Objetivo:** Combinar todas las mecánicas.

- Mezcla de enemigos Liker y Troll
- Plataformas que requieren precisión
- Combate mientras se navega
- Checkpoint antes de zona final
- Introduce presión de múltiples amenazas

**Duración:** 90-120 segundos

#### Zona 5: Arena del Boss (X: 80-100)
**Objetivo:** Clímax del nivel, prueba de todas las habilidades.

**Layout:**
- Plataforma central grande (arena principal)
- 3-4 plataformas periféricas elevadas (refugio)
- Espacio abierto para movimiento
- Boss en el centro superior

**Mecánica del Encuentro:**
- Fase 1: Aprender patrones básicos
- Fase 2: Incremento de dificultad
- Fase 3: Máximo desafío
- Uso obligatorio de todas las mecánicas del jugador

**Duración:** 3-5 minutos

### Curva de Dificultad

```
Dificultad
   ^
10 |                              ╱─────╮ Boss Fase 3
   |                         ╱────╯      │
 8 |                    ╱────╯           │
   |                ╱───╯                │
 6 |           ╱────╯                    │
   |      ╱────╯                         │
 4 |  ╱───╯                              │
   | ╱                                   ╰─ Victoria
 2 |╯
   |─────────────────────────────────────────>
    Z1   Z2    Z3    Z4       Z5         Tiempo
```

## 🎨 Dirección de Arte

### Paleta de Colores

**Jugador:**
- Primario: Cyan claro (#00E5FF)
- Secundario: Blanco
- Representa: Claridad, verdad, desconexión

**Enemigos:**
- Liker: Rosa/Rojo vibrante (#FF1744)
- Troll: Morado oscuro (#6A1B9A)
- Algorithm: Verde Matrix (#00FF41)

**Entorno:**
- Fondo: Azul oscuro a negro (#1A1A2E → #000000)
- Plataformas: Gris tech (#424242)
- Elementos tech: Cyan, magenta, amarillo

**UI:**
- Fondo: Negro semi-transparente
- Texto: Blanco
- Acentos: Cyan
- Peligro/Vida: Rojo

### Estilo Visual

**Pixel Art:**
- Resolución base: 16x16 tiles
- Player: 32x32 pixels
- Enemigos: 24x24 (Liker), 32x32 (Troll), 64x64 (Boss)
- Animaciones: 2-4 frames
- Outlines: Marcados para contraste

**Efectos:**
- Glitch ocasional en enemigos digitales
- Partículas pixeladas al destruir enemigos
- Trail suave en el dash
- Resplandor en coleccionables

## 🔊 Diseño de Audio

### Música

**Menú Principal:**
- Estilo: Ambient electrónico oscuro
- Tempo: 80-100 BPM
- Instrumentación: Sintetizadores, pads atmosféricos
- Mood: Misterioso, amenazante pero tranquilo

**Nivel:**
- Estilo: Chiptune/8-bit con influencias cyberpunk
- Tempo: 140-160 BPM
- Instrumentación: Synths de onda cuadrada, arpegios rápidos
- Mood: Tensión, acción, urgencia

**Boss Fight:**
- Intensificación de la música del nivel
- Adición de capas de percusión
- Incremento de tempo percibido

### Efectos de Sonido

**Player:**
- Jump: "Bloop" electrónico ascendente
- Dash: "Whoosh" con reverb
- Shoot: "Zap" láser corto
- Damage: "Glitch" doloroso
- Death: "Power down" descendente

**Enemigos:**
- Hit: "Crack" digital
- Death: "Disolución" electrónica
- Enemy Shoot: "Pulse" grave

**Ambiente:**
- Collect: "Ding" cristalino
- Checkpoint: "Chime" confirmatorio
- Boss Death: "Explosión" digital épica

## 🎯 Objetivos de Diseño

### Core Pillars

1. **Movimiento Satisfactorio**
   - El jugador debe sentir control total
   - Respuesta inmediata a inputs
   - Físicas consistentes y predecibles

2. **Desafío Justo**
   - Todas las muertes deben sentirse como error del jugador
   - Patrones de enemigos consistentes y aprendibles
   - Checkpoints bien posicionados

3. **Progresión Visible**
   - Score como métrica de habilidad
   - Coleccionables opcionales para exploración
   - Mejora a través de práctica, no stats

### Experiencia Deseada

**Minuto 1-2:** Curiosidad, exploración  
**Minuto 3-5:** Comprensión de mecánicas  
**Minuto 6-10:** Dominio gradual, flujo  
**Minuto 11-15:** Desafío combinado  
**Minuto 15-20:** Clímax épico contra el boss

### Rejugabilidad

- Speedrun: Tiempo como factor
- Perfección: Recolectar todos los items
- Desafío: Completar sin morir
- Score Attack: Máxima puntuación

## 📊 Balanceo

### Valores de Referencia

**Player:**
- Velocidad: 8 unidades/segundo
- Salto: 15 unidades fuerza
- Dash: 20 unidades/segundo durante 0.2s
- Vida: 3 HP

**Enemigos:**
- Liker: 1 HP, Daño 1, Velocidad 2
- Troll: 2 HP, Daño 1, Velocidad 1
- Boss: 20 HP, Daño 1, Velocidad 3

**Timing:**
- Player Fire Rate: 0.3s (3.33 disparos/segundo)
- Dash Cooldown: 1s
- Invulnerabilidad: 1.5s
- Enemy Respawn: No hay (muertos permanecen)

## 🔮 Expansión Futura

### Ideas para Niveles Adicionales

1. **Instagrammia** - Nivel enfocado en estética falsa
2. **Twitterverse** - Nivel de comunicación rápida y caótica
3. **FaceSpace** - Nivel de conexiones y relaciones tóxicas
4. **TikTokia** - Nivel de atención fragmentada

### Mecánicas Potenciales

- Power-ups temporales
- Habilidades desbloqueables
- Enemigos adicionales
- Boss rush mode
- Modo endless

### Narrativa Expandida

- Cinemáticas entre niveles
- Lore coleccionable
- Múltiples finales basados en coleccionables
- NPCs desconectados que dan contexto

---

**Versión del documento:** 1.0  
**Fecha:** Septiembre 2025  
**Estado:** Prototipo en desarrollo
