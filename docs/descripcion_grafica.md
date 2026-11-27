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

## Capturas del Proyecto

![Torreta y proyectil en primera persona](media/01-torreta-fp.png)
![Pasillos e iluminación URP del laberinto](media/02-pasillo-laberinto.png)
![Pantalla de derrota Has Muerto](media/03-pantalla-derrota.png)
