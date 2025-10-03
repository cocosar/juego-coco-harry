# p(doom) - Controles del Juego

## 🎮 Controles Básicos

### Movimiento
| Acción | Tecla(s) |
|--------|----------|
| Mover Izquierda | `A` o `←` (Flecha Izquierda) |
| Mover Derecha | `D` o `→` (Flecha Derecha) |
| Saltar | `Espacio` |
| Doble Salto | `Espacio` (presionar dos veces) |
| Dash | `Shift Izquierdo` |

### Combate
| Acción | Tecla(s) |
|--------|----------|
| Disparar | `Click Izquierdo` del Mouse |

### Sistema
| Acción | Tecla(s) |
|--------|----------|
| Pausar / Reanudar | `ESC` |

## 💡 Consejos de Jugabilidad

### Movimiento Avanzado

**Doble Salto:**
- Presiona `Espacio` una segunda vez mientras estás en el aire
- No es necesario estar en el punto más alto del salto
- Úsalo para ajustar tu trayectoria en el aire

**Dash:**
- Presiona `Shift Izquierdo` para hacer un dash rápido
- Durante el dash eres **invulnerable** a todo daño
- Tiene un **cooldown de 1 segundo** (visible en el HUD)
- Si no te mueves horizontalmente, el dash va en la dirección que miras
- Perfecto para esquivar proyectiles enemigos

### Combate

**Disparo:**
- Los proyectiles van en la dirección que mira tu personaje
- Puedes cambiar de dirección instantáneamente
- No hay límite de munición, dispara libremente
- Cooldown mínimo entre disparos (3 disparos por segundo aprox.)

**Estrategias:**
- **Contra Likers:** Salta sobre ellos o dispara desde distancia
- **Contra Trolls:** Usa el dash para esquivar sus proyectiles
- **Contra el Boss:** Combina saltos, dash y disparos constantes

### Sistema de Vida

- Tienes **3 corazones** de vida
- Al recibir daño, tienes **1.5 segundos de invulnerabilidad**
- Tu personaje parpadeará durante la invulnerabilidad
- Al morir, respawneas en el último **checkpoint activado**

### Checkpoints

- Se activan **automáticamente** al pasar cerca
- Cambian de color **gris → verde** al activarse
- Solo puede haber **un checkpoint activo** a la vez
- Activa todos los checkpoints que encuentres para respawns más cercanos

### Coleccionables

- Los **Orbes de Realidad** (esferas doradas) dan **5 puntos** cada uno
- Son completamente **opcionales**
- Algunos están en lugares peligrosos: decide si vale la pena el riesgo
- Se cuentan para el puntaje final de victoria

## 🎯 Objetivos

### Objetivo Principal
Derrota al **Algorithm Boss** al final del nivel

### Objetivos Secundarios
- ⭐ Recolecta todos los Orbes de Realidad
- ⭐ Completa el nivel sin morir
- ⭐ Logra el mejor tiempo posible
- ⭐ Obtén la mayor puntuación

## 📊 Sistema de Puntuación

| Acción | Puntos |
|--------|--------|
| Derrotar Liker | 10 puntos |
| Derrotar Troll | 15 puntos |
| Derrotar Algorithm Boss | 100 puntos |
| Recolectar Orbe de Realidad | 5 puntos |

## 🎲 Tips y Trucos

1. **Practica el timing del doble salto** - Es crucial para secciones difíciles

2. **Usa el dash defensivamente** - La invulnerabilidad es más valiosa que la velocidad

3. **No te apresures** - Observa los patrones de los enemigos antes de atacar

4. **Activa todos los checkpoints** - Nunca sabes cuándo los necesitarás

5. **El boss tiene patrones predecibles** - Aprende sus fases para derrotarlo fácilmente

6. **Dispara mientras saltas** - Puedes atacar y moverte simultáneamente

7. **Las plataformas elevadas son refugios seguros** - Úsalas para recuperarte y planear

8. **El dash puede atravesar enemigos** - Útil cuando estás rodeado

## ⌨️ Configuración de Controles (Para Desarrolladores)

Si deseas cambiar los controles, edita:
`Edit > Project Settings > Input Manager` en Unity

Los controles actuales están mapeados a:
- **Horizontal:** Axis con A/D y Flechas
- **Jump:** Botón "Jump" (Space)
- **Fire1:** Mouse Button 0 (Click Izquierdo)
- **Dash:** Key Code - Left Shift (hardcodeado en PlayerController)
- **Pause:** Key Code - Escape (hardcodeado en GameManager)

---

**¿Listo para desconectar el futuro distópico?** 🎮
