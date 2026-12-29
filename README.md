**English** | [Português (Brasil)](README.pt-BR.md)

# Dynamics Improvements

A tModLoader (Terraria) mod that adds and improves game mechanics. The first major piece is the **Arts of War** (*Artes da Guerra*): special attacks triggered by a key, specific to each weapon or weapon class.

- Author: Vini
- Version: 0.1
- Side: client and server (`side = Both`)
- Mod dependency: AstralFx (visual effects library, referenced in `build.txt`)
- Optional integration: MultiEquip (via `Mod.Call`, no assembly reference)

## Features

- **Arts of War**: about 280 arts. A generic art per weapon class (spears, short and long swords, bows, yoyos, flails, boomerangs, firearms, rocket launchers, staves and magic books, summoning, whips, tools, special ammunition, throwables, bombs, sentries and others) and exclusive arts that override the generic one on specific weapons, including the "family arts" by crafting material.
- Works with weapons from other mods when they fit the conditions of the generic arts.
- **War Emblem**: accessory required to use the arts. Recipe: 10 wood + 10 stone, at a work bench.
- **Debug Medallion**: test accessory that zeroes the arts' cooldown. Recipe: 1 dirt block.
- Some arts are charged (hold the button to increase their strength).
- Custom effects: time freeze/stop, slash trails and ribbons, dimensional rift distortion (`DimensionalRift` shader).
- Localization in Portuguese (pt-BR) and English (en-US).
- **MultiEquip integration** (optional): the arts of identical weapons equipped in MultiEquip can fire one after another or all together, each performed by a clone.

The full list of arts, cooldowns and files is in [ARTES-DA-GUERRA.md](ARTES-DA-GUERRA.md) (Portuguese). The theme plan by material family is in [PLANO-TEMATICO.md](PLANO-TEMATICO.md) (Portuguese).

## Usage

1. Craft the **War Emblem** and equip it as an accessory.
2. Hold a weapon that has an art and press the art key: **middle mouse button** (default) or **F** as an alternative. With MultiEquip using the middle button, only F remains.
3. With MultiEquip active and identical weapons equipped, **Q** toggles between firing the arts in sequence or all at the same time.
4. The keybinds can be reconfigured in Settings > Controls ("Arte da Guerra" and "Modo das Artes Conjuntas").

Each weapon's tooltip shows the art's name, description and cooldown.

## Prerequisites

- Terraria with [tModLoader](https://github.com/tModLoader/tModLoader) (Steam)
- .NET SDK 8.0 (`net8.0`)
- The **AstralFx** mod built, in a folder next to this project (`..\AstralFx`), since the `.csproj` references `..\AstralFx\bin\Debug\net8.0\AstralFx.dll`

## Build and installation

1. Clone this repository inside `Documents\My Games\Terraria\tModLoader\ModSources\` (or point tModLoader to it), with AstralFx next to it.
2. The `.csproj` imports `tMLMod.targets` from `C:\Program Files (x86)\Steam\steamapps\common\tModLoader\`. If tModLoader is in another path, adjust that line in `DynamicsImprovments.csproj`.
3. In tModLoader, open **Workshop > Develop Mods** and use **Build + Reload** (or build with `dotnet build`).

### Shaders

The shader source is in `Shaders/DimensionalRift.fx`, and the compiled binary in `Assets/Effects/DimensionalRift.fxc` is already versioned. To recompile, use `compile-shaders.ps1`, which depends on the `ShaderCompiler` project in the sibling folder `..\LunaticMovset-tools`.

## Project structure

```
DynamicsImprovments.cs   Main mod class
build.txt                Mod metadata and dependencies
description.txt          Description shown in tModLoader
Assets/Effects/          Compiled shaders (.fxc)
Shaders/                 Source shaders (.fx), ignored in the mod build
Common/
  Effects/               Camera, palette, textures, ghosts, distortion and slash ribbons
  Freeze/                Time freeze and stop
  Integration/           MultiEquip API (Mod.Call)
  Tools/                 Mining helpers
  WeaponArts/            Core of the arts system: player, key, tooltip, targets, base projectiles
Content/
  Buffs/                 Arts' buffs and Deep Freeze
  Items/                 War Emblem and Debug Medallion
  Projectiles/           Projectiles for each art
  WeaponArts/            Art definitions (generic, exclusive, family)
Localization/            pt-BR and en-US texts (.hjson)
Properties/              launchSettings.json
```

## Additional documentation

- [ARTES-DA-GUERRA.md](ARTES-DA-GUERRA.md) (Portuguese): coverage of all arts
- [PLANO-TEMATICO.md](PLANO-TEMATICO.md) (Portuguese): theme plan by weapon family
- [MULTIEQUIP-API-PROMPT.md](MULTIEQUIP-API-PROMPT.md) (Portuguese): contract of the integration that MultiEquip must implement

## License

No license file has been defined in this repository.
