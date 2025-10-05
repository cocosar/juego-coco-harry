# p(doom) - Guía de Solución de Problemas

Esta guía te ayudará a resolver problemas comunes al configurar y jugar p(doom).

## 🚨 Problemas Comunes

### 1. El Jugador No Se Mueve

**Síntoma:** El jugador no responde a las teclas A/D o flechas.

**Soluciones:**
- ✅ Verifica que el script `PlayerController` esté adjunto al GameObject Player
- ✅ Asegúrate que el `Rigidbody2D` esté presente en el Player
- ✅ Verifica que `Body Type` del Rigidbody2D sea "Dynamic" (no Kinematic)
- ✅ Revisa `Edit > Project Settings > Input Manager` que "Horizontal" esté configurado
- ✅ En el Inspector, verifica que `Move Speed` no sea 0

### 2. El Jugador No Salta

**Síntoma:** Presionar Espacio no hace nada.

**Soluciones:**
- ✅ Verifica que `GroundCheck` esté asignado en PlayerController
- ✅ Comprueba que GroundCheck es un GameObject hijo del Player en la posición correcta
- ✅ Asegúrate que `Ground Layer` esté seleccionado en PlayerController
- ✅ Verifica que las plataformas tengan Layer "Ground"
- ✅ Revisa que `Jump Force` no sea 0 (valor recomendado: 15)
- ✅ En Rigidbody2D, verifica que `Gravity Scale` sea mayor a 0 (recomendado: 3)

**Debugging:**
```csharp
// Añade esto temporalmente en PlayerController.Update():
Debug.Log("Is Grounded: " + isGrounded);
```

### 3. El Jugador Cae a Través de las Plataformas

**Síntoma:** El jugador no colisiona con las plataformas.

**Soluciones:**
- ✅ Verifica que las plataformas tengan `BoxCollider2D`
- ✅ Asegúrate que las plataformas tengan Layer "Ground"
- ✅ Revisa `Edit > Project Settings > Physics 2D` que Player y Ground pueden colisionar
- ✅ En el BoxCollider2D de las plataformas, verifica que "Is Trigger" esté DESMARCADO
- ✅ Comprueba que el Player también tenga un Collider

### 4. El Dash No Funciona

**Síntoma:** Presionar Shift no hace dash.

**Soluciones:**
- ✅ Verifica que el cooldown haya pasado (mira el indicador en UI)
- ✅ Revisa que `Dash Speed` no sea 0 (valor recomendado: 20)
- ✅ Comprueba que `Dash Duration` sea mayor a 0 (recomendado: 0.2)
- ✅ Asegúrate que el script PlayerController esté activo

### 5. Los Proyectiles No Aparecen

**Síntoma:** Click izquierdo no dispara proyectiles.

**Soluciones:**
- ✅ Verifica que `Projectile Prefab` esté asignado en PlayerCombat
- ✅ Asegúrate que `Fire Point` esté asignado en PlayerCombat
- ✅ Comprueba que el prefab de proyectil tenga el script `Projectile`
- ✅ Verifica que el Fire Point sea un GameObject hijo del Player

**Debugging:**
```csharp
// Añade en PlayerCombat.Shoot():
Debug.Log("Shooting projectile!");
```

### 6. Los Proyectiles No Dañan Enemigos

**Síntoma:** Los proyectiles pasan a través de los enemigos.

**Soluciones:**
- ✅ Verifica que el proyectil tenga Tag "PlayerProjectile"
- ✅ Asegúrate que los enemigos tengan Tag "Enemy"
- ✅ Comprueba que el Collider del proyectil tenga "Is Trigger" MARCADO
- ✅ Verifica que los enemigos tengan un Collider
- ✅ Revisa en Physics 2D que las capas puedan colisionar

### 7. Los Enemigos No Se Mueven

**Síntoma:** Los enemigos están estáticos.

**Soluciones:**

**Para Liker:**
- ✅ Verifica que `Move Speed` no sea 0 (recomendado: 2)
- ✅ Asegúrate que tenga `Rigidbody2D` con Gravity Scale > 0
- ✅ Comprueba que `Patrol Distance` sea mayor a 0 (recomendado: 5)
- ✅ Verifica que `Edge Check` esté asignado

**Para Troll:**
- ✅ Si `Should Patrol` está marcado, aplica las mismas soluciones que Liker
- ✅ Si no patrulla, es normal que esté estático

### 8. El Troll No Dispara

**Síntoma:** El enemigo Troll no ataca al jugador.

**Soluciones:**
- ✅ Verifica que el prefab de proyectil esté asignado
- ✅ Asegúrate que `Fire Point` esté asignado
- ✅ Comprueba que el jugador tenga Tag "Player"
- ✅ Verifica que `Detection Range` sea suficiente (recomendado: 10)
- ✅ Revisa que el proyectil enemigo tenga Tag "EnemyProjectile"

### 9. El Boss No Aparece o No Funciona

**Síntoma:** El boss no hace nada o no se mueve.

**Soluciones:**
- ✅ Verifica que tenga `Rigidbody2D` con Gravity Scale = 0 (flota)
- ✅ Asegúrate que el array de `Fire Points` esté configurado (Size: 4)
- ✅ Comprueba que todos los Fire Points estén asignados
- ✅ Verifica que el prefab de proyectil esté asignado
- ✅ Asegúrate que el jugador tenga Tag "Player"

### 10. Los Checkpoints No Se Activan

**Síntoma:** Pasar por un checkpoint no lo activa.

**Soluciones:**
- ✅ Verifica que el Checkpoint tenga `BoxCollider2D` con "Is Trigger" MARCADO
- ✅ Asegúrate que el jugador tenga Tag "Player"
- ✅ Comprueba que el script `Checkpoint` esté adjunto
- ✅ Verifica que el jugador tenga un Collider

### 11. Los Coleccionables No Se Recogen

**Síntoma:** Pasar sobre un coleccionable no lo recoge.

**Soluciones:**
- ✅ Verifica que tenga `CircleCollider2D` con "Is Trigger" MARCADO
- ✅ Asegúrate que el jugador tenga Tag "Player"
- ✅ Comprueba que el script `Collectible` esté adjunto
- ✅ Verifica que GameManager esté en la escena

### 12. Los Disparos Enemigos No Dañan al Jugador

**Síntomas:**
- Los proyectiles enemigos pasan a través del jugador sin hacer daño
- Tocar enemigos directamente SÍ hace daño (si aplica)

**Causas posibles:**

#### Causa 1: Collider trigger faltante
El jugador no tiene un collider trigger. Para que `OnTriggerEnter2D` funcione, al menos uno de los dos colliders debe ser trigger.

**Solución:**
1. Abre el prefab **Player** en `Assets/Prefabs/Player.prefab`
2. Haz clic en **Add Component**
3. Agrega un segundo **Box Collider 2D**
4. Configura el nuevo collider:
   - ✅ Marca **Is Trigger** (MUY IMPORTANTE)
   - Ajusta el **Size** a (1, 1)
   - Deja el **Offset** en (0, 0)
5. Guarda el prefab

**Resultado:** El jugador tendrá dos colliders:
- Collider #1 (NO trigger): Para física - caminar sobre suelo
- Collider #2 (SÍ trigger): Para detectar proyectiles y enemigos

**⚠️ NO hagas el collider existente trigger**, o el jugador caerá a través del suelo.

#### Causa 2: Layer Collision Matrix mal configurada
El proyectil está en **Layer 9 (Projectile)** y el jugador en **Layer 6 (Player)**. Si estas capas no pueden colisionar, los proyectiles pasan de largo.

**Síntoma específico:** Tocar enemigos SÍ hace daño, pero los proyectiles NO.

**Solución:**
1. Ve a **Edit > Project Settings > Physics 2D**
2. Desplázate hasta **Layer Collision Matrix**
3. Busca la intersección entre **Player (Layer 6)** y **Projectile (Layer 9)**
4. ✅ Asegúrate que la casilla esté **MARCADA**
5. Aplica los cambios

**Solución rápida (temporal):**
1. Abre el prefab **EnemyProjectile** en `Assets/Prefabs/`
2. Cambia **Layer** de `Projectile` a `Default` (Layer 0)
3. Guarda el prefab
4. Prueba el juego

**Verificaciones adicionales:**
- ✅ El jugador debe tener Tag "Player"
- ✅ El prefab EnemyProjectile debe tener un collider con "Is Trigger" marcado
- ✅ El script `PlayerHealth` debe estar adjunto al jugador
- ✅ El prefab EnemyProjectile debe tener `Rigidbody2D`

### 13. La UI No Se Actualiza

**Síntoma:** Los corazones, score, etc. no cambian.

**Soluciones:**
- ✅ Verifica que `UIManager` esté en la escena
- ✅ Asegúrate que todas las referencias estén asignadas en UIManager:
  - Health Hearts (array de 3 Images)
  - Score Text
  - Dash Cooldown Fill
  - Todos los paneles
- ✅ Comprueba que el Player tenga `PlayerHealth`
- ✅ Verifica que GameManager esté en la escena

### 13. El Juego No Pausa con ESC

**Síntoma:** Presionar ESC no pausa.

**Soluciones:**
- ✅ Verifica que `GameManager` esté en la escena
- ✅ Asegúrate que `UIManager` esté en la escena
- ✅ Comprueba que el Pause Panel esté asignado en UIManager
- ✅ Verifica que el Pause Panel exista en la jerarquía

### 14. No Hay Sonido

**Síntoma:** No se escucha música ni efectos.

**Soluciones:**
- ✅ Verifica que `AudioManager` esté en la escena
- ✅ Asegúrate que los `AudioSource` componentes estén presentes
- ✅ Si no hay AudioClips asignados, es normal (son placeholders)
- ✅ Para añadir sonidos: Importa AudioClips y asígnalos en el array de Sounds
- ✅ Verifica que el volumen no esté en 0

### 15. La Cámara No Sigue al Jugador

**Síntoma:** La cámara está fija.

**Soluciones:**
- ✅ Verifica que la cámara tenga el script `CameraFollow`
- ✅ Asegúrate que el Player esté asignado como `Target` en CameraFollow
- ✅ Comprueba que `Smooth Speed` no sea 0 (recomendado: 0.125)
- ✅ Si usas Bounds, verifica que Min/Max Bounds sean correctos

### 16. El Jugador Se Traba en las Paredes

**Síntoma:** El jugador se "pega" a las paredes al saltar.

**Soluciones:**
- ✅ Reduce el tamaño del BoxCollider2D del Player a 0.9 x 0.9
- ✅ En Rigidbody2D del Player, cambia `Collision Detection` a "Continuous"
- ✅ Añade un `Physics Material 2D` con Friction = 0 al Player
- ✅ Marca "Freeze Rotation Z" en Rigidbody2D Constraints

### 17. El Jugador Muere Instantáneamente

**Síntoma:** El jugador muere al tocar cualquier cosa.

**Soluciones:**
- ✅ Verifica que `Max Health` en PlayerHealth sea 3 (no 0)
- ✅ Asegúrate que solo los enemigos tengan Tag "Enemy"
- ✅ Comprueba que las plataformas NO tengan Tag "Enemy"
- ✅ Verifica que los proyectiles enemigos tengan Tag correcto

### 18. No Puedo Cargar Entre Escenas

**Síntoma:** Los botones de menú no cambian de escena.

**Soluciones:**
- ✅ Verifica `File > Build Settings` que ambas escenas estén añadidas
- ✅ Asegúrate que los nombres de escena coincidan exactamente (case-sensitive)
- ✅ Comprueba que GameManager esté llamando `SceneManager.LoadScene()`
- ✅ Añade `using UnityEngine.SceneManagement;` al script

### 19. Errores de Compilación

**Síntoma:** Errores rojos en la consola de Unity.

**Soluciones Comunes:**

**"CS0246: The type or namespace 'TMPro' could not be found"**
```
Solución: Importa TextMeshPro
Window > TextMeshPro > Import TMP Essential Resources
```

**"NullReferenceException: Object reference not set"**
```
Solución: Revisa que todas las referencias estén asignadas en el Inspector
Busca el GameObject mencionado en el error y verifica sus componentes
```

**"GameObject with tag 'Player' could not be found"**
```
Solución: Asegúrate que el GameObject del jugador tenga Tag "Player"
```

### 20. Rendimiento Bajo / Lag

**Síntoma:** El juego va lento o con tirones.

**Soluciones:**
- ✅ En la ventana Game, desactiva "VSync"
- ✅ Reduce el número de enemigos en la escena
- ✅ Verifica que no haya loops infinitos en el código
- ✅ En Build Settings, cambia a "Release" en vez de "Development Build"

## 🔍 Herramientas de Debugging

### Debug.Log

Añade logs para rastrear problemas:
```csharp
Debug.Log("Mensaje de prueba");
Debug.LogWarning("Advertencia");
Debug.LogError("Error");
```

### Gizmos

Los scripts ya incluyen Gizmos. Para verlos:
- Selecciona el GameObject en la jerarquía
- Mira la Scene View (no Game View)
- Verás líneas de debug (rango de patrulla, detección, etc.)

### Console

Abre la consola de Unity:
- `Window > General > Console`
- Mira errores (rojo), warnings (amarillo), info (blanco)
- Double-click en un error para ir al código

## 📝 Checklist de Verificación Rápida

Antes de preguntar por ayuda, verifica:

- [ ] Todos los scripts están en las carpetas correctas
- [ ] Todos los GameObjects tienen los componentes necesarios
- [ ] Todas las referencias en el Inspector están asignadas (no "None")
- [ ] Los Tags y Layers están configurados correctamente
- [ ] Las escenas están añadidas en Build Settings
- [ ] No hay errores en la consola
- [ ] Has guardado la escena (Ctrl+S)
- [ ] Has guardado el proyecto (Ctrl+S después de cambiar assets)

## 🆘 Cómo Reportar un Problema

Si encuentras un bug no listado aquí, reporta con:

1. **Descripción clara:** ¿Qué esperabas que pasara? ¿Qué pasó en realidad?
2. **Pasos para reproducir:** Lista exacta de pasos
3. **Errores de consola:** Copia el mensaje completo de error
4. **Versión de Unity:** ¿Qué versión usas?
5. **Screenshots:** Si es un problema visual

## 💡 Consejos Generales

1. **Guarda frecuentemente** - Unity puede crashear
2. **Usa Control de Versiones** - Git es tu amigo
3. **Lee los errores completos** - No solo la primera línea
4. **Busca en Google** - Muchos problemas ya tienen solución
5. **Revisa el Inspector** - Muchos problemas son referencias no asignadas
6. **Prueba en Play Mode** - Algunos valores solo se ven cuando el juego corre
7. **Consulta la documentación de Unity** - docs.unity3d.com

---

**Si nada de esto funciona, asegúrate que has seguido SETUP_UNITY.md paso a paso.** 🔧
