# Artes da Guerra — cobertura

Estado do sistema em 26/09/2026. **281 artes** implementadas: 25 genéricas (pegam uma classe inteira de
armas) e 256 exclusivas (sobrepõem a genérica em armas específicas, via `Priority`).

As exclusivas se dividem em duas gerações: as **artes autorais** (as primeiras 96, uma a uma, listadas
na parte 2 abaixo) e as **artes de família** (as demais, feitas por material segundo o
[PLANO-TEMATICO.md](PLANO-TEMATICO.md), que cobrem 317 armas e ferramentas do vanilla).

Toda arte precisa do **Emblema de Guerra** equipado (`Content/Items/WarEmblem.cs`); o **Medalhão de
Debug** (`Content/Items/DebugMedallion.cs`) zera os cooldowns para teste.

---

## 1. Artes genéricas

Pegam qualquer arma que satisfaça a condição — inclusive armas de outros mods.

| Classe de arma | Condição no código | Arte | Cooldown | Arquivo |
| --- | --- | --- | --- | --- |
| Lanças | `ItemID.Sets.Spears` ou `aiStyle == Spear` | Arremessar Lança | 1,2s | `ThrowSpear.cs` |
| Espadas curtas | `useStyle == Rapier` | Estocada Tripla | 1s | `TripleStab.cs` |
| Espadas longas (corpo a corpo de balanço) | `useStyle == Swing`, sem picareta/machado/martelo | Uppercut Slash | 1,5s | `UppercutSlash.cs` |
| Ioiôs | `ItemID.Sets.Yoyo` ou `aiStyle == Yoyo` | Órbita | 7s | `MeleeGenericArts.cs` |
| Manguais | `aiStyle == Flail` | Martelada Sísmica | 2,5s | `MeleeGenericArts.cs` |
| Bumerangues | `aiStyle == Boomerang` | Ricochete | 3s | `MeleeGenericArts.cs` |
| Arcos | `useAmmo == Arrow` | Tiro Quíntuplo | 2s | `QuintupleShot.cs` |
| Metralhadoras e 11 armas convidadas | `useAmmo == Bullet` e (`useTime <= 12` ou lista `Invited`) | Rajada Supressora | 8s | `RangedGenericArts.cs` |
| Lança-foguetes | `useAmmo == Rocket` | Rocket Jump | 3s | `RangedGenericArts.cs` |
| Cajados mágicos | mágica com mana (não canalizada) + `Item.staff` | Sobrecarga | 2,5s | `MagicGenericArts.cs` |
| Livros de magia (mágica que não é cajado) | mágica com mana (não canalizada), fora de `Item.staff` | Tempestade de Páginas | 5s | `MagicGenericArts.cs` |
| Cajados de invocação | `DamageClass.Summon`, não-sentinela | Investida | 5s | `MagicGenericArts.cs` |
| Chicotes | `DamageClass.SummonMeleeSpeed` | Laço | 2,5s | `MagicGenericArts.cs` |
| Picaretas | `item.pick > 0`, sem canalizar | Túnel | 4s | `ToolArts.cs` |
| Machados (e machadelos) | `item.axe > 0`, sem canalizar | Timber! | 3s | `ToolArts.cs` |
| Martelos puros | `item.hammer > 0 && item.axe == 0` | Demolição | 4s | `ToolArts.cs` |
| Brocas e motosserras | `(pick ou axe) && item.channel` | Sobremarcha | 10s | `ToolArts.cs` |
| Redes de inseto | `ItemID.Sets.CatchingTool` | Varredura | 2s | `ToolArts.cs` |
| Varas de pesca | `item.fishingPole > 0` | Chamado do Pescador | 5min | `ExclusiveArts.cs` |
| Munição especial (tudo fora de Bullet/Arrow/Rocket) | à distância, `useStyle == Shoot`, com munição própria | Charged Shot | 4s | `SpecialAmmoArts.cs` |
| Armas de arremesso consumíveis | `consumable`, à distância, com dano e sem munição | Salva de Arremesso | 3s | `ThrownArts.cs` |
| Bombas, dinamites e granadas | `ItemID.Sets.ItemsThatCountAsBombsForDemolitionistToSpawn` | Bombardeio | 7s | `ThrownArts.cs` |
| Armas à distância sem munição | à distância, `useStyle == Shoot`, `useAmmo == None`, não consumível | Fogo Livre | 5s | `AmmolessArts.cs` |
| Mágicas canalizadas | mágica com mana e `item.channel` | Transe | 10s | `ChannelledArts.cs` |
| Cajados de sentinela | `item.sentry` | Bateria | 8s | `SentryArts.cs` |

---

## 2. Artes exclusivas

### Corpo a corpo — espadas

| Arma | Arte | Cooldown | Arquivo |
| --- | --- | --- | --- |
| Muramasa | Dimensional Slash | 3s | `DimensionalSlash.cs` |
| Katana | Iaijutsu | 2,5s | `SwordAndSpearExclusives.cs` |
| Enchanted Sword | Hero's Combo | 2s | `SwordAndSpearExclusives.cs` |
| Excalibur | Sacred Treasure X-Calibur | 2,5s | `SacredTreasureXCalibur.cs` |
| True Excalibur | X-Calibur Excelsius | 5s | `ExclusiveArts.cs` |
| Night's Edge | Eclipse Total | 4s | `ExclusiveArts.cs` |
| True Night's Edge | Eclipse Absoluto | 7s | `ExclusiveArts.cs` |
| Terra Blade | Terraria | 5s | `ExclusiveArts.cs` |
| Phaseblades e Phasesabers (todas as cores) | A Força | 5s | `ExclusiveArts.cs` |
| Terragrim | Flying Slashes | 5s | `EndgameArts.cs` |
| Arkhalis | Final Cut | 5min | `EndgameArts.cs` |
| The Horseman's Blade | Hellowen | 5s | `ExclusiveArts.cs` |
| Zenith | Sword Brothers | 10s | `EndgameArts.cs` |
| Meowmere | Kawai Jump | 10s | `SwordArts.cs` |
| Star Wrath | Falling Star | 12s | `SwordArts.cs` |
| Starfury | Passo Estelar | 8s | `SwordArts.cs` |
| Influx Waver | Flow Breaking | 8s | `SwordArts.cs` |
| Death Sickle | Death Cut | 8s | `SwordArts.cs` |
| Ice Sickle | Makahadoma | 2min | `SwordArts.cs` |
| Seedler | Semente Gigante | 6s | `SwordArts.cs` |
| Christmas Tree Sword | Santa's Bad Boys List | 10s | `SwordArts.cs` |
| Bee Keeper | Colmeia | 8s | `SwordArts.cs` |
| Breaker Blade | Quebra-Guarda | 6s | `SwordArts.cs` |
| Fiery Greatsword | Erupção | 7s | `SwordArts.cs` |
| Blade of Grass | Raízes | 5s | `SwordArts.cs` |
| Light's Bane | Presságio Sombrio | 7s | `SwordArts.cs` |
| Blood Butcherer | Sede de Sangue | 7s | `SwordArts.cs` |
| Keybrand | Chave Mestra | 10s | `SwordArts.cs` |
| Beam Sword | Lâmina de Luz | 6s | `SwordArts.cs` |
| Frostbrand | Nevasca | 10s | `SwordArts.cs` |
| Purple Clubberfish | Rebatida | 5s | `SwordArts.cs` |

### Corpo a corpo — lanças, correntes e outros

| Arma | Arte | Cooldown | Arquivo |
| --- | --- | --- | --- |
| North Pole | Instant Freeze | 1,2s | `SpearExclusives.cs` |
| Mushroom Spear | Mushroom Madness | 1,2s | `SpearExclusives.cs` |
| Gungnir | Forceful Throw | 2,5s | `SwordAndSpearExclusives.cs` |
| Solar Eruption | Meteore Hunter | 7s | `EndgameArts.cs` |
| Daybreak | Apocalipse | 5s | `EndgameArts.cs` |
| Chain Knife | Python | 2,5s | `ExclusiveArts.cs` |
| Chain Guillotines | Medusa | 4s | `ExclusiveArts.cs` |
| Golem Fist | Calidus | 5s | `ExclusiveArts.cs` |
| KO Cannon | Trauma | 7s | `ExclusiveArts.cs` |
| Flairon | Water Prision | 4s | `EndgameArts.cs` |
| Flying Knife | Enxame | 6s | `EndgameArts.cs` |
| Scourge of the Corruptor | Mad Attack | 4s | `ExclusiveArts.cs` |
| Vampire Knives | Chuva Escarlate | 6s | `ExclusiveArts.cs` |
| Shadowflame Knife | Enxame das Sombras | 5s | `EndgameArts.cs` |
| Umbrella / Tragic Umbrella | Vendaval | 5s | `ExclusiveArts.cs` |

### À distância

| Arma | Arte | Cooldown | Arquivo |
| --- | --- | --- | --- |
| Revolver | Quick Silver | 5s | `GunArts.cs` |
| Quad-Barrel Shotgun | Charged Shot | 5s | `GunArts.cs` |
| Xenopopper | Bubble Hell | 4s | `GunArts.cs` |
| Onyx Blaster | Onix Obsidian | 6s | `GunArts.cs` |
| Vortex Beater | KaBum | 6s | `GunArts.cs` |
| Phantom Phoenix | Fênix Nova | 5s | `EndgameArts.cs` |
| Phantasm | Phantom Note | 5s | `EndgameArts.cs` |

### Munição especial

| Arma | Arte | Cooldown | Arquivo |
| --- | --- | --- | --- |
| Star Cannon | Constelação | 6s | `SpecialAmmoArts.cs` |
| Super Star Cannon | Supernova | 7s | `SpecialAmmoArts.cs` |
| Sandgun | Tempestade de Areia | 7s | `SpecialAmmoArts.cs` |
| Blowpipe, Blowgun, Dart Pistol, Dart Rifle | Dardo Perfurante | 4s | `SpecialAmmoArts.cs` |
| Flamethrower | Backdraft | 6s | `SpecialAmmoArts.cs` |
| Elf Melter | Meltdown | 7s | `SpecialAmmoArts.cs` |
| Coin Gun | Ganância | 5s | `SpecialAmmoArts.cs` |
| Flare Gun | Sinalizador de Alvo | 10s | `SpecialAmmoArts.cs` |
| Stynger | Bomba Cluster | 6s | `SpecialAmmoArts.cs` |
| Snowball Cannon | Avalanche | 5s | `SpecialAmmoArts.cs` |
| Candy Corn Rifle | Açúcar Puro | 6s | `SpecialAmmoArts.cs` |
| Jack 'O Lantern Launcher | Colheita | 6s | `SpecialAmmoArts.cs` |
| Stake Launcher | Estaca no Coração | 5s | `SpecialAmmoArts.cs` |
| Nail Gun | Pregar no Lugar | 7s | `SpecialAmmoArts.cs` |
| Clentaminator / Clentaminator 2 | Purificação | 5s | `SpecialAmmoArts.cs` |

### Arremesso consumível

| Arma | Arte | Cooldown | Arquivo |
| --- | --- | --- | --- |
| Shuriken | Tempestade de Aço | 5s | `ThrownArts.cs` |
| Spiky Ball | Campo Minado | 5s | `ThrownArts.cs` |
| Beenade | Enxame Real | 6s | `ThrownArts.cs` |
| Frost Daggerfish | Cardume Congelante | 6s | `ThrownArts.cs` |
| Bone Javelin, Bone Dagger | Espeto | 5s | `ThrownArts.cs` |
| Molotov Cocktail | Mar de Chamas | 6s | `ThrownArts.cs` |
| Holy Water, Unholy Water, Blood Water | Batismo | 5s | `ThrownArts.cs` |

### Sem munição

| Arma | Arte | Cooldown | Arquivo |
| --- | --- | --- | --- |
| Harpoon | Fisgada | 3s | `AmmolessArts.cs` |
| Piranha Gun | Frenesi | 10s | `AmmolessArts.cs` |
| Toxikarp | Maré Tóxica | 7s | `AmmolessArts.cs` |
| Painter's Paintball Gun | Mão de Tinta | 5s | `AmmolessArts.cs` |
| Confetti Gun | Festa | 10s | `AmmolessArts.cs` |

### Mágicas canalizadas

| Arma | Arte | Cooldown | Arquivo |
| --- | --- | --- | --- |
| Magic Missile | Salva Guiada | 5s | `ChannelledArts.cs` |
| Flamelash | Rastro de Cinzas | 5s | `ChannelledArts.cs` |
| Rainbow Rod | Prisma | 6s | `ChannelledArts.cs` |
| Laser Machinegun | Cano Aberto | 7s | `ChannelledArts.cs` |
| Charged Blaster Cannon | Assédio | 7s | `ChannelledArts.cs` |
| Medusa Head | Olhar de Pedra | 8s | `ChannelledArts.cs` |
| Last Prism | Prisma Total | 10s | `ChannelledArts.cs` |

### Sentinelas

| Arma | Arte | Cooldown | Arquivo |
| --- | --- | --- | --- |
| DD2 Explosive Trap (T1-T3) | Corrente de Armadilhas | 8s | `SentryArts.cs` |
| DD2 Lightning Aura (T1-T3) | Tempestade | 8s | `SentryArts.cs` |
| DD2 Ballista (T1-T3) | Salva de Balistas | 8s | `SentryArts.cs` |
| DD2 Flameburst (T1-T3) | Barragem | 8s | `SentryArts.cs` |
| Queen Spider Staff | Ninhada | 7s | `SentryArts.cs` |
| Staff of the Frost Hydra | Três Cabeças | 9s | `SentryArts.cs` |
| Rainbow Crystal Staff | Prisma Cristalino | 9s | `SentryArts.cs` |
| Lunar Portal Staff | Portal Duplo | 9s | `SentryArts.cs` |
| Houndius Shootius | Olho Vigilante | 8s | `SentryArts.cs` |

---

## 3. O que falta

### 3.1 Buracos de cobertura genérica

Categorias inteiras de arma que hoje **não recebem arte nenhuma**:

| Categoria sem arte | Por que escapa | Exemplos |
| --- | --- | --- |
| Armas de bala lentas fora da lista `Invited` | `useTime > 12` e não estão nomeadas uma a uma | sobretudo armas de outros mods |

### 3.2 Exclusivas sugeridas (ainda não feitas)

Ideias, não compromisso — a escolher conforme a vontade.

**Espadas:** Volcano, Chlorophyte Claymore, Bladetongue, Fetid Baghnakhs, Chlorophyte Saber, Cutlass.

**Ioiôs:** Terrarian, Kraken, Valkyrie Yoyo, Yelets, Amarok, Hive-Five.

**Manguais:** Sunfury, Dao of Pow, Blue Moon, Ball O' Hurt, Anchor.

**Bumerangues:** Possessed Hatchet, Paladin's Hammer, Light Disc, Bananarang, Shroomerang.

**Arcos:** Tsunami, Pulse Bow, Daedalus Stormbow, Eventide, Aerial Bane, Hellwing Bow.

**Armas de fogo:** S.D.M.G., Megashark, Chain Gun, Celebration MK2, Electrosphere Launcher, Snowman Cannon.

**Mágicas:** Razorblade Typhoon, Nebula Blaze, Lunar Flare, Bat Scepter, Magnet Sphere, Rainbow Gun,
Golden Shower, Crystal Storm, Nimbus Rod.

**Invocação:** Stardust Dragon Staff, Terraprisma, Xeno Staff, Optic Staff, Blade Staff, Raven Staff.

**Chicotes:** Kaleidoscope, Morning Star, Firecracker, Durendal, Dark Harvest.

**Ferramentas:** Drax / Picksaw, Laser Drill, Shroomite Digging Claw, Chlorophyte Jackhammer.
