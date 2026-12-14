# Sir Isaac's Pastry & Apples — Unity

Versión en Unity del juego de **The Glitch Girls** para la Sanda Game Jam 2025.
El original está hecho en Godot 4.5
([SandaGameJam2025](https://github.com/The-glitch-girls/SandaGameJam2025));
este repositorio lo reescribe completo en C#.

Isaac Newton abre una cafetería: atiende a personajes históricos, elige la
receta que piden, atrapa los ingredientes que cruzan la mesa con la "gravedad"
de cada día y cocina antes de que se acabe el tiempo. Son 6 días, con tienda de
mejoras entre días, una jefa final en el día 6 y ranking global.

## Cómo abrir el proyecto

1. Instala **Unity 6 LTS 6000.0.85f2** (la versión exacta está en
   `ProjectSettings/ProjectVersion.txt`). Desde Unity Hub: *Installs → Install
   Editor → 6000.0.85f2*, o agrega uno ya instalado con *Locate*.
2. Clona el repositorio:
   ```bash
   git clone https://github.com/The-glitch-girls/sir-isaacs-pastry.git
   ```
3. En Unity Hub: *Projects → Add → Add project from disk* y elige la carpeta.
4. Abre `Assets/Scenes/Main.unity` y presiona **Play**.

La escena está vacía a propósito: `GameRoot` (`Assets/Scripts/Game/GameRoot.cs`)
arranca solo con `RuntimeInitializeOnLoadMethod`, crea los managers (como los
autoloads de Godot) y muestra el splash, que lleva al menú principal.

La primera apertura importa todos los assets y tarda unos minutos.

## Por qué el pipeline integrado (Built-in) y uGUI

- El juego es 2D de interfaz: sprites, texto y tweens, sin luces, sombras ni
  post-procesado. URP no aporta nada que se use aquí y agrega un paquete,
  assets de configuración y un renderer 2D que mantener.
- Con Built-in el proyecto abre y compila sin paquetes de render, y los
  builds WebGL son más livianos.
- Toda la pantalla es uGUI construido desde código con `UnityEngine.UI.Text`
  y fuentes TTF, como los `Control` y `Label` de Godot. Así no hace falta
  generar assets de TextMeshPro, y el contenido (días, recetas, textos) sale
  de los JSON originales.
- Si más adelante se quiere URP, nada del código depende del pipeline.

## Configuración del proyecto

- Serialización forzada a texto y archivos `.meta` visibles con GUID estables
  (`Tools/genmeta.py` genera los `.meta` de assets nuevos).
- Git LFS solo para archivos de más de ~50 MB; hoy ninguno lo necesita.
- Escenario fijo de 1152×648 escalado a la ventana con bandas negras, igual
  que `canvas_items` + `keep` en Godot.

## Estructura

```
Assets/
├── Editor/                 # Menú "Sir Isaac": validar days.json, saves, idioma, saltar a pantallas
├── Resources/
│   ├── Art/                # Fondos, sprites, ingredientes, recetas, UI, íconos
│   ├── Audio/              # Música (music/) y efectos (sfx/)
│   ├── Config/             # talo_settings.example.json (la clave real no se versiona)
│   ├── Data/               # JSON del juego: days, recetas, ingredientes, textos es/en/fr
│   ├── Fonts/              # Macondo y Libre Baskerville (OFL)
│   └── Shaders/            # Escala de grises y cambio de tono
├── Scenes/Main.unity       # Escena vacía; GameRoot construye todo
├── Scripts/
│   ├── Core/               # JSON, guardado, tweens, timers, pool, animación por keyframes
│   ├── Data/               # ScriptableObjects (días, recetas, ingredientes, mejoras)
│   ├── Game/               # Managers, pantallas, nivel de la cafetería, clientes
│   └── UI/                 # Escenario, fábrica de UI, layout, widgets, estilos
└── Tests/
    ├── EditMode/           # Lógica: días, progreso, tienda, gravedad, textos...
    └── PlayMode/           # Tweens, timers y arranque del juego
ci/                         # Workflow de GitHub Actions (ver ci/README.md)
Tools/                      # Verificación de compilación sin Unity y chequeo de datos
```

Cada script de Godot tiene su equivalente con el mismo nombre en inglés, por
ejemplo `day_manager.gd` → `DayManager.cs` (repartido en archivos parciales por
tema) y `final_screen.gd` → `FinalScreen.cs`.

## Cómo agregar un día

Todo el contenido de los días está en `Assets/Resources/Data/days.json`. Para
agregar uno, copia un día existente al final de la lista `"days"` y cambia:

| Campo | Qué hace |
| --- | --- |
| `id` | Identificador único (`day_7`); se usa en el progreso guardado |
| `icon` | Ingrediente que se muestra en la carta (`Art/pastry/ingredients/<icon>.png`) |
| `customers`, `time` | Clientes a atender y segundos disponibles |
| `lives`, `max_lives` | Vidas al empezar y máximo |
| `fake_count`, `ingredients_pool_size` | Ingredientes falsos e ingredientes totales por receta |
| `movement` | Gravedad: `conveyor`, `reverse`, `wind`, `rain`, `float` o `mix` (con lista `movements`) |
| `base_duration`, `speed_increase`, `min_duration`, `spawn_interval` | Velocidad de los ingredientes |
| `patience` | Segundos que espera un cliente (0 = sin límite) |
| `double_orders` | Cuántos clientes piden dos porciones |
| `character_rules` | `true` activa las manías de cada personaje (`character_rules` al final del archivo) |
| `tip` | Propina por porción |
| `tint` | Color del café ese día |
| `title`, `description`, `visit_texts` | Textos en `es`, `en` y `fr` |
| `boss` | Opcional: jefa del día (ver el día 6) |

Después, en Unity, usa **Sir Isaac → Validate days.json** (también corre solo al
guardar el archivo) o, sin Unity, `python3 Tools/check_data.py`. La selección de
días, la tienda y el progreso se adaptan solos a la nueva cantidad de días.

## Verificar sin abrir Unity

```bash
bash Tools/verify.sh          # compila juego, herramientas de editor y tests con dotnet
python3 Tools/check_data.py   # revisa que los JSON sean válidos y days.json esté completo
```

`verify.sh` usa las DLL del editor instalado (`UNITY_EDITOR_DATA` o
`~/unity/6000.0.85f2/Editor/Data`). Compila, pero no ejecuta los tests: eso se
hace en *Window → General → Test Runner* o en CI (ver `ci/README.md`).

## Ranking global (Talo)

El ranking usa la API REST de [Talo](https://trytalo.com) (`TaloClient.cs`).
La clave de acceso **no** está en el repositorio:

1. Copia `Assets/Resources/Config/talo_settings.example.json` como
   `talo_settings.json` en la misma carpeta (está en `.gitignore`).
2. Pon la clave del proyecto de Talo en `access_key`.

Sin ese archivo el juego funciona igual y la pantalla final muestra el ranking
vacío. El leaderboard se llama `Sir Isaac's Pastry and Apple's Ranking`, como en
Godot.

## Estado del port

Reescrito completo. Compila con `Tools/verify.sh`; **todavía no se ha jugado en
el editor de Unity** porque falta activar la licencia, así que el
comportamiento en tiempo de ejecución y el aspecto visual están sin verificar.

### Checklist de paridad con Godot

- [x] Arranque: autoloads → `GameRoot`, splash con fundido, música
- [x] Menú principal con botones de papel (polígonos), cursor de mano, salir y versión
- [x] Opciones: volumen de música y SFX guardados, resolución, idioma
- [x] Créditos desde `credits.json` con enlaces
- [x] Intro con texto que se escribe solo y botón para omitir
- [x] Selección de día: cartas, bloqueo, mejor puntaje, completado
- [x] Tienda entre días con mejoras de `upgrades.json`
- [x] Tarjeta de presentación del día con datos y manías de personajes
- [x] 6 días desde `days.json` con `DayManager`
- [x] Gravedad por día: cinta, reversa, viento, lluvia, flotar y mezcla
- [x] Clientes con entrada, paciencia, manías, pedidos dobles y propinas
- [x] Jefa del día 6 con banner
- [x] Recetario de Newton, minijuego de ingredientes, cocina y resultado
- [x] HUD: corazones, reloj, mensajes del cliente con efecto de escritura
- [x] Pausa con continuar, reiniciar y menú
- [x] Pantalla final: animación, resumen del día, nombre, ranking Talo, confeti y lágrimas
- [x] Progreso guardado: días desbloqueados, mejores puntajes, propinas y mejoras
- [x] Textos en español, inglés y francés
- [x] Arte, audio y fuentes con créditos (`CREDITS.md`)

### Diferencias conocidas con Godot

- La pausa congela también los ingredientes y la barra de progreso (en Godot
  seguían moviéndose).
- La enciclopedia lista todos los ingredientes del juego.
- El sonido de reacción de Newton suena una vez (en Godot se reproducía dos).
- Tras enviar un puntaje, el ranking pide la página 0 a Talo.
- El código heredado del tazón y del minijuego de recolección (sin uso en
  Godot) no se portó.
- Los íconos SVG se convirtieron a PNG.
- El splash muestra su imagen: en Godot el `TextureRect` tenía tamaño 0 y no
  se veía.

### Agregado en Unity

- Accesibilidad (*Opciones → Accesibilidad*): tamaño de texto, reducir
  movimiento y patrón en los días bloqueados para no depender del color.
- Pool para los ingredientes que cruzan la mesa.
- Tests EditMode y PlayMode, validador de `days.json`, menú de herramientas y
  workflow de CI.

## Versión web (WebGL) en Vercel

El juego se puede exportar para navegador y publicarlo como sitio estático en
Vercel, así se juega desde un link sin instalar nada. Funciona mejor en
computadora; en celular aparece un aviso porque está pensado para mouse y teclado.

Requisitos: Unity **6000.0.85f2** con el módulo **Web Build Support** y una
licencia activa (en Linux, instalado en `~/unity/6000.0.85f2/Editor/Unity`).

1. Con el editor cerrado para este proyecto, genera el build:
   ```bash
   bash Tools/build_webgl.sh
   ```
   Llama a `SirIsaac.EditorTools.WebGLBuild.Build` en batchmode (también está en
   el menú **Sir Isaac → Build WebGL**), deja el resultado en `Builds/WebGL/`
   (carpeta ignorada por git) y copia ahí `Tools/webgl/vercel.json`.
2. Pruébalo en local:
   ```bash
   python3 -m http.server 8080 --directory Builds/WebGL
   ```
   y abre <http://localhost:8080>.
3. Publícalo en Vercel desde la carpeta del build:
   ```bash
   cd Builds/WebGL
   vercel deploy --prod
   ```
   La primera vez Vercel pregunta a qué proyecto asociarlo; usa uno nuevo, por
   ejemplo `sir-isaacs-pastry`.

Cómo está configurado:

- Compresión **Gzip con decompression fallback**: los archivos comprimidos se
  llaman `.unityweb` y el propio juego los descomprime en JavaScript, así que
  Vercel no necesita enviar cabeceras `Content-Encoding`.
- El archivo de datos pesa unos 107 MB. Los despliegues anónimos de Vercel
  (sin iniciar sesión) rechazan archivos de más de 100 MB; en ese caso usa
  `SPLIT_DATA_MB=60 bash Tools/build_webgl.sh`, que parte el archivo de datos
  en trozos y la página los vuelve a unir en el navegador.
- `vercel.json` solo fija el `Content-Type` de los archivos del build y evita
  que queden en caché versiones viejas.
- Memoria inicial de 256 MB, que crece según haga falta hasta 2048 MB.
- Plantilla propia `Assets/WebGLTemplates/SirIsaac`: fondo negro, el juego 16:9
  (1152×648) ajustado a la ventana, botón de pantalla completa y guardado
  automático del progreso en el navegador.

## Contribuir

Ver [CONTRIBUTING.md](CONTRIBUTING.md). Los cambios están en
[CHANGELOG.md](CHANGELOG.md) y los créditos en [CREDITS.md](CREDITS.md).
