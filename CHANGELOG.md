# Changelog

Formato basado en [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/).

## [Unreleased]

### Agregado

- Accesibilidad: tamaño de texto, reducir movimiento y patrón en días bloqueados.
- Pool de ingredientes de la mesa y lecturas de datos sin copia para los textos.
- Tests EditMode (días, progreso, guardado, tienda, propinas, paciencia,
  gravedad, textos, utilidades) y PlayMode (tweens, timers, arranque).
- Validador de `days.json`, menú *Sir Isaac* en el editor y `Tools/check_data.py`.
- Workflow de GitHub Actions con game-ci (en `ci/workflows`, pendiente de activar).
- README, CONTRIBUTING, CREDITS y este changelog.

## [0.5.0] - Port a Unity

Reescritura completa del juego de Godot 4.5 en Unity 6 (6000.0.85f2), con la
misma versión que mostraba el menú del original.

### Agregado

- Managers equivalentes a los autoloads: `GlobalManager`, `AudioManager`,
  `DayManager`, `GameController`, `UILayer`.
- Los 6 días con gravedad, paciencia, manías, pedidos dobles, propinas,
  tienda y jefa final.
- Todas las pantallas: splash, menú, opciones, créditos, intro, selección de
  día, tienda, tarjeta del día, pausa y pantalla final con ranking Talo.
- Textos en español, inglés y francés; progreso y volumen guardados.

### Cambiado respecto a Godot

- La pausa también congela los ingredientes y la barra de progreso.
- El splash muestra su imagen.
- Íconos SVG convertidos a PNG.
