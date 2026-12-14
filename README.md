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
