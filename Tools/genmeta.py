#!/usr/bin/env python3
"""Genera los archivos .meta que faltan dentro de Assets/.

Unity crea estos archivos al importar, pero el proyecto se escribió sin
editor. Cada GUID se deriva del md5 de la ruta del asset, así que es
estable: volver a correr el script nunca cambia un .meta existente.

Uso:  python3 Tools/genmeta.py
"""
import hashlib
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ASSETS = os.path.join(ROOT, "Assets")

TAIL = "  userData: \n  assetBundleName: \n  assetBundleVariant: \n"

FOLDER = "folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n" + TAIL
DEFAULT = "DefaultImporter:\n  externalObjects: {}\n" + TAIL
SCRIPT = ("MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n"
          "  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n" + TAIL)
TEXT = "TextScriptImporter:\n  externalObjects: {}\n" + TAIL
SHADER = ("ShaderImporter:\n  externalObjects: {}\n  defaultTextures: []\n"
          "  nonModifiableTextures: []\n" + TAIL)
SCENE = DEFAULT
ASMDEF = "AssemblyDefinitionImporter:\n  externalObjects: {}\n" + TAIL

FONT = """TrueTypeFontImporter:
  externalObjects: {}
  serializedVersion: 4
  fontSize: 16
  forceTextureCase: -2
  characterSpacing: 0
  characterPadding: 1
  includeFontData: 1
  fontNames:
  - %(name)s
  fallbackFontReferences: []
  customCharacters: 
  fontRenderingMode: 0
  ascentCalculationMode: 1
  useLegacyBoundsCalculation: 0
  shouldRoundAdvanceValue: 1
""" + TAIL

AUDIO = """AudioImporter:
  externalObjects: {}
  serializedVersion: 7
  defaultSettings:
    serializedVersion: 2
    loadType: %(load)d
    sampleRateSetting: 0
    sampleRateOverride: 44100
    compressionFormat: 1
    quality: 1
    conversionMode: 0
    preloadAudioData: 0
  platformSettingOverrides: {}
  forceToMono: 0
  normalize: 1
  loadInBackground: 0
  ambisonic: 0
  3D: 0
""" + TAIL

# Sprite único, sin mipmaps, sin reescalar a potencia de 2 y con tamaño
# máximo 4096 para conservar el tamaño en píxeles del arte original.
SPRITE = """TextureImporter:
  internalIDToNameTable: []
  externalObjects: {}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  bumpmap:
    convertToNormalMap: 0
    externalNormalMap: 0
    heightScale: 0.25
    normalMapFilter: 0
    flipGreenChannel: 0
  isReadable: 0
  streamingMipmaps: 0
  streamingMipmapsPriority: 0
  vTOnly: 0
  ignoreMipmapLimit: 0
  grayScaleToAlpha: 0
  generateCubemap: 6
  cubemapConvolution: 0
  seamlessCubemap: 0
  textureFormat: 1
  maxTextureSize: 4096
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  lightmap: 0
  compressionQuality: 50
  spriteMode: 1
  spriteExtrude: 1
  spriteMeshType: 0
  alignment: 0
  spritePivot: {x: 0.5, y: 0.5}
  spritePixelsToUnits: 100
  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
  spriteGenerateFallbackPhysicsShape: 0
  alphaUsage: 1
  alphaIsTransparency: 1
  spriteTessellationDetail: -1
  textureType: 8
  textureShape: 1
  singleChannelComponent: 0
  flipbookRows: 1
  flipbookColumns: 1
  maxTextureSizeSet: 0
  compressionQualitySet: 0
  textureFormatSet: 0
  ignorePngGamma: 0
  applyGammaDecoding: 0
  swizzle: 50462976
  cookieLightType: 0
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 4096
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 1
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  spriteSheet:
    serializedVersion: 2
    sprites: []
    outline: []
    customData: 
    physicsShape: []
    bones: []
    spriteID: 5e97eb03825dee720800000000000000
    internalID: 0
    vertices: []
    indices: 
    edges: []
    weights: []
    secondaryTextures: []
    spriteCustomMetadata:
      entries: []
    nameFileIdTable: {}
  mipmapLimitGroupName: 
  pSDRemoveMatte: 0
""" + TAIL


def guid_for(rel):
    return hashlib.md5(rel.replace(os.sep, "/").encode("utf-8")).hexdigest()


def body_for(path, is_dir):
    if is_dir:
        return FOLDER
    ext = os.path.splitext(path)[1].lower()
    name = os.path.splitext(os.path.basename(path))[0]
    if ext == ".cs":
        return SCRIPT
    if ext in (".json", ".txt", ".md", ".csv", ".xml", ".bytes"):
        return TEXT
    if ext == ".asmdef":
        return ASMDEF
    if ext == ".shader":
        return SHADER
    if ext in (".png", ".jpg", ".jpeg", ".tga"):
        return SPRITE
    if ext in (".ttf", ".otf"):
        return FONT % {"name": name.split("-")[0]}
    if ext in (".wav", ".ogg", ".mp3"):
        # La música se reproduce en streaming; los efectos se descomprimen.
        return AUDIO % {"load": 2 if "/music/" in path.replace(os.sep, "/") else 0}
    return DEFAULT


def write_meta(path, is_dir):
    meta = path + ".meta"
    if os.path.exists(meta):
        return False
    rel = os.path.relpath(path, ROOT)
    with open(meta, "w", encoding="utf-8", newline="\n") as fh:
        fh.write("fileFormatVersion: 2\nguid: %s\n" % guid_for(rel))
        fh.write(body_for(path, is_dir))
    return True


def main():
    if not os.path.isdir(ASSETS):
        return 0
    created = 0
    for dirpath, dirnames, filenames in os.walk(ASSETS):
        dirnames[:] = [d for d in dirnames if not d.startswith(".")]
        for d in dirnames:
            created += write_meta(os.path.join(dirpath, d), True)
        for f in filenames:
            if f.endswith(".meta") or f.startswith("."):
                continue
            created += write_meta(os.path.join(dirpath, f), False)
    # Borra .meta huérfanos (su asset ya no existe)
    for dirpath, _, filenames in os.walk(ASSETS):
        for f in filenames:
            if f.endswith(".meta") and not os.path.exists(os.path.join(dirpath, f[:-5])):
                os.remove(os.path.join(dirpath, f))
    print("metas nuevos:", created)
    return 0


if __name__ == "__main__":
    sys.exit(main())
