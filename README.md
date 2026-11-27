# Juego Laberinto 3D (Unity)

## Documentación
- [Descripción Técnica](docs/descripcion_tecnica.md)
- [Descripción Gráfica](docs/descripcion_grafica.md)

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
---

# Descripción Gráfica y Visual del Proyecto

## 1. Dirección de Arte y Ambientación
El proyecto presenta una estética **3D estilizada de mazmorra (*Low-Poly Dungeon*)** combinada con una interfaz de usuario de inspiración **retro / fantasía pixelada (*Pixel UI Fantasy*)**. Esta fusión crea un contraste claro entre la inmersión tridimensional en primera persona y la legibilidad inmediata de los elementos en pantalla.

* **Ambientación:** Laberinto subterráneo cerrado compuesto por muros de piedra texturizada, pisos modulares de ladrillo/roca y corredores estrechos diseñados para generar tensión y exploración.
* **Perspectiva:** Cámara en primera persona (`First-Person View`) posicionada a la altura de los ojos del personaje, con un plano de recorte cercano ajustado (`Near = 0.03`) para evitar atravesar visualmente las paredes al acercarse a las esquinas.

---

## 2. Escenario, Iluminación y Efectos (URP)
El entorno está ensamblado mediante cuadrantes modulares (`Variantes`) que integran geometría arquitectónica y utilería (*props*) temática:

* **Arquitectura y Materiales:** Muros de piedra (`Paredes`), suelos empedrados (`Suelo`), puertas de acceso (`PuertaQ1`, `Puerta_Salida`) y límites perimetrales que definen las rutas del laberinto.
* **Utilería y Detalles Ambientales:** Antorchas de pared (`Torch`), fogatas (`Campfire`), calderos (`Cauldron`), cadenas metálicas (`Chain_Metal`), sacos y pociones (`Potion_Blue`) que enriquecen visualmente los pasillos y sirven como puntos de referencia espacial para el jugador.
* **Iluminación:** Configurada bajo **Universal Render Pipeline (URP)**, combinando luz direccional base con luces puntuales cálidas (tonos naranja y ámbar procedentes de antorchas y fogatas) que proyectan sombras suaves y acentúan la atmósfera de mazmorra.

---

## 3. Personajes, Enemigos y Elementos Dinámicos
* **Jugador (Modelo Modular):** Basado en un personaje robótico modular (`RandomModularRobots_Prefab`) equipado con `Animator` para estados de desplazamiento (`Caminando`), adaptado para operar sin obstruir la vista en primera persona.
* **Torretas y Proyectiles:** Estructuras mecánicas (`WGX_TP03_02`) con base y cabezal giratorio (`TURRET_BOT`, `TURRET_TOP`) que apuntan hacia el jugador y emiten proyectiles visibles con trayectoria recta.
* **Trampas Mecánicas:**
  * **Botón de Presión:** Elemento en el suelo que ofrece retroalimentación visual inmediata al hundirse físicamente cuando el jugador lo pisa.
  * **Sierra Circular:** Prefab metálico con rotación continua a alta velocidad (`720°/s`) que emerge repentinamente y desaparece tras cumplir su ciclo o impactar.

---

## 4. Interfaz de Usuario (UI) y Tipografía
La interfaz está construida sobre un `Canvas` escalable con recursos de estilo **Pixel UI Fantasy** y componentes **TextMeshPro**:

* **Paleta y Marcos:** Paneles con bordes ornamentados tipo pergamino y estandarte (`ribbon`) en tonos tierra, madera y rojo carmesí para estados críticos.
* **Tipografía:** Uso de fuentes estilizadas (`LiberationSans` y `Blood Victim Zombie SDF`) para diferenciar los textos informativos de los mensajes de impacto como *"HAS MUERTO"* o *"Has perdido tus tres vidas"*.
* **Pantallas Principales:**
  1. **Menú Principal (`PanelMenuPrincipal`):** Botones enmarcados (*Jugar*, *Salir*) sobre fondo texturizado.
  2. **Configuración y Quiz (`PanelConfiguration` / `PanelQuizActivo`):** Sliders, campos de entrada y botones de opción múltiple (`A`, `B`, `C`) junto con indicadores en tiempo real de puntuación (`Txt_Score`), vidas (`Txt_Vidas`) y temporizador (`Txt_Temporizador`).
  3. **Pantalla de Derrota (`PanelGameOver`):** Estandarte rojo centralizado con mensaje de estado y botón de acción directa (`Btn_Reiniciar`).
---

## Evidencia Visual

### Combate con torreta en primera persona
![Torreta y proyectil en primera persona](docs/media/01-torreta-fp.png)

### Exploración e iluminación del laberinto
![Pasillos e iluminación URP del laberinto](docs/media/02-pasillo-laberinto.png)

### Interfaz de derrota (Game Over)
![Pantalla de derrota Has Muerto](docs/media/03-pantalla-derrota.png)
