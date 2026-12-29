[English](README.md) | **Português (Brasil)**

# Dynamics Improvements

Mod para tModLoader (Terraria) que adiciona e melhora mecânicas do jogo. A primeira grande peça são as **Artes da Guerra**: ataques especiais ativados por tecla, específicos para cada arma ou classe de arma.

- Autor: Vini
- Versão: 0.1
- Lado: cliente e servidor (`side = Both`)
- Dependência de mod: AstralFx (biblioteca de efeitos visuais, referenciada em `build.txt`)
- Integração opcional: MultiEquip (via `Mod.Call`, sem referência de assembly)

## Funcionalidades

- **Artes da Guerra**: cerca de 280 artes. Arte genérica por classe de arma (lanças, espadas curtas e longas, arcos, ioiôs, manguais, bumerangues, armas de fogo, lança-foguetes, cajados e livros mágicos, invocação, chicotes, ferramentas, munição especial, arremessáveis, bombas, sentinelas e outras) e artes exclusivas que sobrepõem a genérica em armas específicas, incluindo as "artes de família" por material de fabricação.
- Funciona com armas de outros mods quando elas se encaixam nas condições das artes genéricas.
- **Emblema de Guerra**: acessório necessário para usar as artes. Receita: 10 madeiras + 10 pedras, numa bancada de trabalho.
- **Medalhão de Debug**: acessório de teste que zera o tempo de espera das artes. Receita: 1 bloco de terra.
- Algumas artes são carregadas (segure o botão para aumentar a força).
- Efeitos próprios: congelamento/parada de tempo, rastros e fitas de corte, distorção de fenda dimensional (shader `DimensionalRift`).
- Localização em português (pt-BR) e inglês (en-US).
- **Integração com MultiEquip** (opcional): as artes de armas iguais equipadas no MultiEquip podem disparar uma após a outra ou todas juntas, cada uma feita por um clone.

A lista completa de artes, cooldowns e arquivos está em [ARTES-DA-GUERRA.md](ARTES-DA-GUERRA.md). O plano de temas por família de material está em [PLANO-TEMATICO.md](PLANO-TEMATICO.md).

## Uso

1. Fabrique o **Emblema de Guerra** e equipe-o como acessório.
2. Segure uma arma com arte e pressione a tecla da arte: **botão do meio do mouse** (padrão) ou **F** como alternativa. Com o MultiEquip usando o botão do meio, resta apenas o F.
3. Com o MultiEquip ativo e armas iguais equipadas, **Q** alterna entre disparar as artes em sequência ou todas ao mesmo tempo.
4. Os atalhos podem ser reconfigurados em Configurações > Controles ("Arte da Guerra" e "Modo das Artes Conjuntas").

O tooltip de cada arma mostra o nome da arte, a descrição e o tempo de espera.

## Pré-requisitos

- Terraria com [tModLoader](https://github.com/tModLoader/tModLoader) (Steam)
- .NET SDK 8.0 (`net8.0`)
- O mod **AstralFx** compilado, em uma pasta irmã deste projeto (`..\AstralFx`), pois o `.csproj` referencia `..\AstralFx\bin\Debug\net8.0\AstralFx.dll`

## Build e instalação

1. Clone este repositório dentro de `Documents\My Games\Terraria\tModLoader\ModSources\` (ou aponte o tModLoader para ele), com o AstralFx ao lado.
2. O `.csproj` importa `tMLMod.targets` de `C:\Program Files (x86)\Steam\steamapps\common\tModLoader\`. Se o tModLoader estiver em outro caminho, ajuste essa linha em `DynamicsImprovments.csproj`.
3. No tModLoader, abra **Workshop > Develop Mods** e use **Build + Reload** (ou compile com `dotnet build`).

### Shaders

O shader fonte fica em `Shaders/DimensionalRift.fx`, e o binário compilado em `Assets/Effects/DimensionalRift.fxc` já está versionado. Para recompilar, use `compile-shaders.ps1`, que depende do projeto `ShaderCompiler` da pasta irmã `..\LunaticMovset-tools`.

## Estrutura do projeto

```
DynamicsImprovments.cs   Classe principal do mod
build.txt                Metadados e dependências do mod
description.txt          Descrição exibida no tModLoader
Assets/Effects/          Shaders compilados (.fxc)
Shaders/                 Shaders fonte (.fx), ignorados no build do mod
Common/
  Effects/               Câmera, paleta, texturas, fantasmas, distorção e fitas de corte
  Freeze/                Congelamento e parada de tempo
  Integration/           API do MultiEquip (Mod.Call)
  Tools/                 Auxiliares de mineração
  WeaponArts/            Núcleo do sistema de artes: jogador, tecla, tooltip, alvos, projéteis base
Content/
  Buffs/                 Buffs das artes e Congelamento Profundo
  Items/                 Emblema de Guerra e Medalhão de Debug
  Projectiles/           Projéteis de cada arte
  WeaponArts/            Definição das artes (genéricas, exclusivas, de família)
Localization/            Textos pt-BR e en-US (.hjson)
Properties/              launchSettings.json
```

## Documentação adicional

- [ARTES-DA-GUERRA.md](ARTES-DA-GUERRA.md): cobertura de todas as artes
- [PLANO-TEMATICO.md](PLANO-TEMATICO.md): plano temático por família de armas
- [MULTIEQUIP-API-PROMPT.md](MULTIEQUIP-API-PROMPT.md): contrato da integração que o MultiEquip deve implementar

## Licença

Nenhum arquivo de licença foi definido neste repositório.
