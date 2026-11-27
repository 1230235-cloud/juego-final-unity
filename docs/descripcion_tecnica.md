# Descripción Técnica del Proyecto: Laberinto 3D Interactivo

## 1. Resumen del Entorno y Arquitectura
El proyecto está desarrollado en **Unity (Unity 6)** utilizando el pipeline de renderizado **Universal Render Pipeline (URP)** y el lenguaje **C#**. La arquitectura sigue un diseño modular basado en componentes, desacoplando la gestión del estado global de la partida, la generación procedimental del entorno, el control del jugador en primera persona y las mecánicas de enemigos/trampas.

* **Motor:** Unity 6 (URP)
* **Lenguaje:** C#
* **Entrada de Usuario:** Unity New Input System (`UnityEngine.InputSystem`)
* **Interfaz de Usuario:** TextMeshPro (`TMPro`) y Unity UI (`Canvas`)

---

## 2. Sistemas Principales

### 2.1. Controlador del Jugador y Cámara en Primera Persona
* **`JugadorController.cs`:** Gestiona el desplazamiento tridimensional mediante un componente `CharacterController`. Calcula el movimiento relativo a la orientación local del jugador (`transform.forward` y `transform.right`), aplica gravedad constante (`-9.81f`) y controla los estados vitales (`puedeMoverse`, `estaMuerto`, `puntos`). Incluye métodos dedicados para la muerte (`Morir()`) y el restablecimiento completo de estadísticas y posición (`ReiniciarEstadisticas()`).
* **`CamaraPrimeraPersona.cs`:** Controla la rotación de vista mediante el movimiento del ratón (`Mouse.current.delta`), aplicando rotación vertical (*Pitch*) limitada entre $-80^\circ$ y $80^\circ$ en la cámara, y rotación horizontal (*Yaw*) en el cuerpo del jugador. Se bloquea automáticamente cuando `puedeMoverse` es falso (durante menús, preguntas de quiz o pantallas de derrota).
* **`AtaqueJugador.cs`:** Implementa la mecánica ofensiva del jugador proyectada hacia su dirección frontal (`transform.forward`).

### 2.2. Generación Procedimental y Gestión del Juego
* **`GeneradorMapa.cs`:** Construye dinámicamente el laberinto instanciando y posicionando variantes de cuadrantes (`VariantesQ1` a `VariantesQ4`) en coordenadas calculadas a partir del tamaño del mapa (`mitad`), garantizando variedad en cada partida o reinicio.
* **`GameManagerPuntos.cs`:** Controla el ciclo de vida de la partida (inicio, puntuación, condición de victoria al alcanzar la meta de puntos y condición de derrota). Coordina la activación de los paneles de UI y ejecuta `ReiniciarPartidaCompleta()` para limpiar el mapa, regenerar los cuadrantes y reactivar al jugador.
* **`QuizManager.cs` y `MenuPrincipalManager.cs`:** Administran el sistema de preguntas/vidas y la navegación inicial de la aplicación, sincronizando el bloqueo de movimiento y el estado del HUD.

### 2.3. Inteligencia Artificial, Peligros y Trampas
* **`Torreta.cs` y `ProyectilEnemigo.cs`:**
  * La torreta detecta al jugador respetando la oclusión de muros mediante `Raycast` y dispara proyectiles desde `PuntoDisparo`.
  * `ProyectilEnemigo` utiliza un `Rigidbody` cinemático con detección continua (`ContinuousSpeculative`) combinado con `Physics.SphereCastAll` y validación de proximidad en `FixedUpdate()` para garantizar impactos precisos tanto a corta como a larga distancia, destruyéndose al chocar con paredes sólidas (`!isTrigger`) o al eliminar al jugador.
* **`BotonTrampaSierra.cs` y `SierraLetal.cs`:**
  * `BotonTrampaSierra` detecta la activación por presión (`OnTriggerEnter`), anima el hundimiento del botón e instancia la sierra en la posición y orientación configuradas.
  * `SierraLetal` aplica rotación continua sobre su eje local (`Space.Self`), utiliza un `SphereCollider` en modo *Trigger* para evitar conflictos con mallas cóncavas y ejecuta una corrutina (`DesactivarTrasTiempo`) que la oculta tras 2 segundos o inmediatamente después de impactar al jugador.
* **`EnemigoPatrulla.cs` y `EnemigoSalud.cs`:** Gestionan el desplazamiento de enemigos móviles en los pasillos y su recepción de daño.

---

## 3. Flujo de Datos y Reinicio de Partida
1. **Inicio:** El jugador configura parámetros o inicia desde `PanelMenuPrincipal`. `MenuPrincipalManager` habilita el HUD y activa `jugador.puedeMoverse = true`.
2. **Exploración y Combate:** El jugador navega los cuadrantes generados, responde preguntas, recolecta puntos y esquiva o enfrenta torretas, enemigos y trampas de sierra.
3. **Derrota / Victoria:** Al recibir un impacto fatal (`jugador.Morir()`) o agotar vidas, se deshabilita el movimiento y se muestra `PanelGameOver`.
4. **Reinicio:** El botón `Btn_Reiniciar` invoca `ReiniciarPartidaCompleta()`, restableciendo variables internas (`estaMuerto = false`, `puedeMoverse = true`, `puntos = 0`), regenerando el mapa y devolviendo al jugador al punto inicial.