# Cómo contribuir

## Antes de empezar

- Unity **6000.0.85f2** (ver README).
- Para las verificaciones sin Unity: .NET SDK 8 y Python 3.

## Flujo

1. Trabaja en una rama a partir de `main` y abre un pull request.
2. Antes de subir:
   ```bash
   bash Tools/verify.sh
   python3 Tools/check_data.py
   ```
   y corre los tests en *Window → General → Test Runner* (EditMode y PlayMode).
3. No reescribas historia ya publicada (nada de `push --force` en `main`).

## Commits

- Mensajes **en inglés**, en imperativo y claros: `Add Recipe ScriptableObject`,
  `Fix the shop button label`.
- Commits atómicos: un cambio con sentido propio por commit, que compile solo.
  Sin commits vacíos ni de relleno.
- Los primeros 69 commits del repositorio tienen mensajes en español; se
  dejaron así porque ya estaban publicados.

## Código

- C# con namespaces `SirIsaac.Core`, `SirIsaac.Data`, `SirIsaac.UI` y
  `SirIsaac.Game`. La UI se construye en código (`UIFactory`, `Layout`,
  `Widgets`) con coordenadas de Godot: origen arriba a la izquierda, y hacia abajo.
- Comentarios `///` en los miembros públicos.
- Textos visibles: siempre en `es`, `en` y `fr` dentro de
  `Assets/Resources/Data`. Los tests fallan si a un idioma le falta una clave.
- Assets nuevos: corre `python3 Tools/genmeta.py` para crear su `.meta` con
  GUID estable, o deja que Unity lo genere y súbelo junto al asset.
- Nada de claves en el repositorio: la de Talo va en
  `Assets/Resources/Config/talo_settings.json`, que está en `.gitignore`.

## CI y secretos

El workflow está en `ci/workflows/ci.yml` y se activa moviéndolo a
`.github/workflows/` (ver `ci/README.md`). Los jobs de Unity necesitan estos
secretos en *Settings → Secrets and variables → Actions*, que todavía **no**
están configurados:

| Secreto | Valor |
| --- | --- |
| `UNITY_LICENSE` | Contenido del archivo `.ulf` de una licencia Personal |
| `UNITY_EMAIL` | Correo de la cuenta de Unity |
| `UNITY_PASSWORD` | Contraseña de la cuenta de Unity |

Sin ellos, el workflow solo revisa los datos y omite tests y builds.
