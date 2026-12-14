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
