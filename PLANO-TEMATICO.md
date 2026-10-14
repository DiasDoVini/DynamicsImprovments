# Plano temático das Artes da Guerra

Objetivo: dar arte a **toda arma do jogo** (varas de pesca ficam de fora por enquanto), agrupando por
**material de fabricação / família**, para que armas do mesmo material compartilhem tema, efeitos e
sprites. As 121 artes que já existem são o ponto de partida: as exclusivas atuais viram a "arte
âncora" da família a que pertencem.

---

## 1. Vocabulário: o que o mod já sabe fazer

Cada arte nova deve ser montada a partir destes blocos, não inventada do zero. Onde o bloco já existe,
o arquivo está indicado.

| Bloco | O que é | Já usado em |
| --- | --- | --- |
| Golpe segurado | a arma fica na mão, o mod controla o ângulo da lâmina e o dano sai da linha dela | `HeldArtProjectile` |
| Combo | vários movimentos encadeados, cada um com seu arco e seu tempo | `HeroComboProjectile`, `LightBladeCombo` |
| Carga e soltura | segura para carregar, solta para disparar; força escala com a carga | `ChargedShotProjectile` |
| Rajada | dispara a arma repetidamente seguindo o cursor | `RepeatingShotProjectile`, `ThrownRepeatProjectile` |
| Erupção em linha | algo irrompe do chão, ponto a ponto, para frente | `GroundEruption` (lava, espinhos) |
| Totem plantado | fica no chão agindo sozinho por um tempo | Colmeia, Árvore de Natal, sentinelas |
| Aura móvel | zona que acompanha o personagem | Nevasca |
| Personagem-projétil | o jogador vira o ataque (quica, voa, atravessa) | Kawai Jump, Falling Star |
| Investida / teleporte | aparece longe e atravessa o alvo | Flow Breaking, Eclipse |
| Corte de tela | uma linha que cruza tudo | Death Cut, Dimensional Slash |
| Dano acumulado | anota o que o alvo leva e devolve depois | Chave Mestra |
| Arremesso e impacto | manda o inimigo voando; o cenário é o segundo golpe | Rebatida |
| Buff que muda o golpe | por alguns segundos, cada ataque normal faz algo a mais | Passo Estelar, Presságio Sombrio, Frenesi |
| Parar o mundo | congela inimigos e tiros | Makahadoma |
| Marcar / quebrar | debuff que muda como o alvo recebe dano | Sinalizador, Quebra-Guarda |
| Terreno | coloca, converte ou pinta blocos, sempre reversível | Tempestade de Areia, Purificação |

Efeitos disponíveis: texturas procedurais (`ArtTextures`: brilho, lâmina, crescente, anel, corrente,
faixa), distorção e pulso de tela (AstralFx `DistortionSystem`), lente gravitacional (AstralFx
`LensSystem`), congelamento de IA (`FreezeGlobalNPC`), parada de tempo (`TimeStop`), clones
(`PhantomRenderer`), câmera (`ArtCamera`), escavação (`TileCarver`).

### 1.1 Base nova, trazida dos mods vizinhos

Três peças montadas agora, que todas as famílias vão usar (o resto do levantamento está no fim deste
arquivo):

- **`ArtPalette`** — 32 famílias, cada uma com três cores (halo, corpo, núcleo). É o que faz "arma do
  mesmo material parecer do mesmo material" sem decidir cor arte por arte. Ideia tirada do
  `Element.cs` do LunaticMovset, com as famílias trocadas pelas nossas.
- **`SlashRibbon`** — o desenho de corte que faltava: uma fita que engrossa no meio e afina nas duas
  pontas, desenhada três vezes (halo largo, corpo, núcleo fino). `DrawCrescent` para arco de golpe,
  `DrawCut` para corte reto, `DrawPath` para rastro por onde algo passou. Portado do `SlashArt.cs` do
  ExtendedMovset, que é o melhor efeito por linha de código dos três mods.
- **`ArtCamera.Shake`** e **`TimeStop.Grab`** — soco de câmera e "travada" de um instante no mundo
  quando um golpe pesado acerta. São duas linhas cada no lugar de uso e dão peso a qualquer arte.

---

## 2. Temas por família

A ideia: **um tema por material**, e dentro do tema cada arma usa um bloco diferente do vocabulário,
para que a família seja coerente sem que as artes virem cópias.

| Família | Tema | Cara do efeito |
| --- | --- | --- |
| Cobre / Estanho | improviso desajeitado | poeira, rodopio, força bruta sem controle |
| Ferro / Chumbo | peso e guarda | pancada, escudo, quebra de armadura |
| Prata / Tungstênio | precisão limpa | corte fino, brilho frio, acerto certeiro |
| Ouro / Platina | ganância | moedas, dourado, saque |
| Meteorito | queda do céu | rocha quente, cratera, impacto |
| Demonita / Carmim | corrupção e sangue | sombra roxa, espinhos, sede de vida |
| Hellstone | lava | fissura, fogo no chão, explosão |
| Cobalto / Paládio | velocidade e fôlego | rastro veloz, múltiplos golpes, regeneração |
| Mithril / Oricalco | encanto floral | pétalas, glifos, energia mágica |
| Adamantite / Titânio | estilhaço | onda de choque, fragmentos, perfuração |
| Consagrado (Hallowed) | **luz** | feixes, prismas, cura, cegueira |
| Clorofita | mundo vivo | folhas, raízes, terreno que se mexe |
| Espectro | alma | roubo de vida, fantasmas, atravessar parede |
| Shroomite | furtividade | invisibilidade, tiro certeiro, cogumelo |
| Luminita | fim de jogo | o tema das quatro torres abaixo, combinado |
| Solar | erupção | fogo solar, meteoro, escudo em chamas |
| Vortex | tempestade | raio, buraco de vento, puxar |
| Nebulosa | prisma | cores, dano acumulado, arcano |
| Poeira Estelar | estrelas | invocações, chuva de estrelas, gravidade |
| Gelo / Frost Core | congelar | nevasca, prender, estilhaçar |
| Selva (espinho, vinha, esporo) | veneno vegetal | cipó, esporos, prender no lugar |
| Osso / Masmorra | morto-vivo | ossos, maldição, ceifa |
| Abóbora / Madeira Assombrada | colheita | espíritos, fogo de abóbora, medo |
| Besouro | couraça | impacto, defesa, empurrão |
| Marinho (tubarão, coral) | água | jato, maré, afogar |
| Abelha / Mel | enxame | abelhas, colmeia, lentidão pegajosa |
| Almas (Luz, Noite, Voo...) | conforme a alma | luz, sombra, velocidade |
| Eventos (Goblin, Pirata, Marciano, Lua...) | conforme o evento | o traço mais marcante de cada um |

---

## 3. Como as artes atuais se encaixam

As exclusivas que já existem viram âncora do seu tema e ditam o vocabulário do resto da família:

- **Consagrado/luz** já tem Excalibur (X-Calibur), True Excalibur (Excelsius), Beam Sword (Lâmina de Luz).
- **Corrupção/carmim** já tem Night's Edge, Light's Bane, Blood Butcherer, Scourge, Vampire Knives.
- **Gelo** já tem North Pole, Frostbrand, Ice Sickle (Makahadoma), Frost Daggerfish.
- **Selva** já tem Blade of Grass, Seedler, Bee Keeper, Beenade, Queen Spider.
- **Solar / Vortex / Nebulosa / Estelar** já têm Solar Eruption, Daybreak, Vortex Beater, Phantasm, Star Wrath, Starfury, Zenith, Meowmere, Influx Waver, Last Prism.
- **Masmorra/osso** já tem Bone Javelin, Keybrand, Death Sickle, Chain Guillotines.
- **Marinho** já tem Flairon, Purple Clubberfish, Xenopopper.

---

## 3.1 As famílias, arma por arma

O levantamento achou **428 armas**. Toda arma já tem arte hoje (as genéricas cobrem 100% por classe);
o que falta é a arte **da família**, que sobrepõe a genérica com `Priority 1`. As exclusivas atuais
ficam intocadas e servem de âncora.

**A regra que manda** (dada pelo Vini, e vale acima de tudo o resto):

1. A família define **tema, cor e vocabulário** — não o movimento.
2. **Tipos de arma diferentes dentro da mesma família não repetem arte.** Todas as espadas longas de
   madeira podem compartilhar *Lascar*; as espadas curtas, os arcos e os ioiôs de madeira precisam
   cada um da sua. O Vulcão e o arco de hellstone são ambos lava, mas não são a mesma arte.
3. Quando uma arte **se repete** entre armas do mesmo tipo (as oito espadas de madeira, por exemplo),
   o projétil sai **na cor daquela arma** — ébano roxo, sombria vermelha, pérola branca.

Na prática cada família rende de 1 a 4 artes, uma por tipo de arma que ela contém.

### Pré-hardmode

| Família | Armas | Arte nova | Bloco |
| --- | --- | --- | --- |
| Madeiras (8 tipos) | espada + arco de cada, Wood Yoyo | **Lascar** — a arma se estilhaça num leque de lascas que voltam a se juntar | tiro em leque |
| Cactos | Cactus Sword | **Espinheiro** — cerca de espinhos curta à frente | erupção em linha |
| Cobre / Estanho | 3 + 3 | **Sucata** — giro desengonçado de 360° que acerta tudo em volta e desequilibra | corte em crescente |
| Ferro / Chumbo | 3 + 3, Gravedigger | **Guarda de Ferro** — ergue a arma como escudo por 3s; o que for aparado volta como contragolpe | **novo: aparar/contra-atacar** |
| Prata / Tungstênio | 3 + 3 | **Estocada Certeira** — estocada longa e fina, crítico garantido | corte reto |
| Ouro / Platina | 3 + 3, Flinx Staff | **Fortuna** — os acertos cospem moedas que ferem e podem ser recolhidas | reaproveita a Ganância |
| Cajados de gema (7) | Amethyst→Diamond, Amber | **Prisma Bruto** — feixe que se divide em três, cor conforme a gema | feixe + paleta por gema |
| Meteorito | Space Gun, Meteor Staff (+Phaseblades já têm) | **Impacto** — um meteoro cai no cursor com cratera e onda | tiro do céu + cratera |
| Cristal | Chik, Crystal Storm, Magical Harp | **Cacos** — cacos orbitam e disparam em sequência | órbita |
| Demonita / Escama | Light's Bane✓, Demon Bow, Corrupt Yoyo, War Axe, Breaker | **Sopro Corrompido** — onda que amaldiçoa | corte + debuff |
| Carmim / Tecido | Blood Butcherer✓, Tendon Bow, Meatball, Crimson Yoyo | **Hemorragia** — sangramento que espalha para vizinhos | marca contagiante |
| Hellstone + Submundo | Fiery Greatsword✓, Molten Fury, Phoenix Blaster, Flamarang, Imp, Sunfury, Dark Lance, Flower of Fire, Flamelash✓ | **Fúria Fundida** — poça de lava que anda com o golpe | erupção (já existe) |
| Selva | Blade of Grass✓, Thorn Chakram, Snapthorn, Jungle Yoyo | **Cipoal** — cipós prendem numa área | erupção + prender |
| Abelha | Bee Keeper✓, Hornet, Hive Five, Bee Gun, Bee's Knees | **Enxame Real** (já existe) estendido à família | totem + enxame |
| Osso / Masmorra | Spinal Tap, Bone Sword, Marrow, Bone✓, Muramasa✓, Blue Moon, Aqua Scepter, Water Bolt, Magic Missile✓, Handgun | **Ossuário** — ossos giram e voltam | órbita + retorno |
| Gelo | Frostbrand✓, Ice Sickle✓, North Pole✓, Ice Blade, Ice Boomerang, Ice Bow, Frost Staff, Snowball Cannon, Cool Whip, Wand of Frosting | **Geada** — o chão congela e escorrega; quem está nele trava | terreno + prender |
| Deserto / Fóssil | Amber Staff, Sandgun✓, Mandible Blade, Storm Spear, Thunder Zapper | **Areia Viva** — o chão engole e cospe | terreno |
| Céu | Starfury✓, Nimbus Rod | **Corrente Ascendente** — coluna de vento que sobe e leva junto | zona vertical |
| Orbe / Coração | Musket, Vilethorn, Ball O'Hurt, Undertaker, Rotted Fork, Crimson Rod | **Eco do Orbe** — o mal do orbe vaza em espinhos ou sangue | conforme o lado |

### Hardmode — minérios e almas

| Família | Armas | Arte nova | Bloco |
| --- | --- | --- | --- |
| Cobalto / Paládio | espada, lança, besta de cada | **Ímpeto** — investida com silhuetas; paládio cura no caminho | investida |
| Mithril / Oricalco | espada, alabarda, besta de cada | **Pétalas** — pétalas orbitam e perseguem | órbita + perseguir |
| Adamantite / Titânio | espada, lança, besta de cada | **Onda de Choque** — o golpe racha o chão em leque | erupção em leque |
| Consagrado | Excalibur✓, Gungnir✓, Hallowed Repeater, Durendal, Jousting Lance, Light Disc, Optic Staff, Drax | **Julgamento** — pilar de luz no cursor que cega e queima | pilar + cegueira |
| Clorofita | Claymore, Saber, Partisan, Shotbow, True Excalibur✓, Venom Staff, Greataxe, Warhammer | **Cerca Viva** — gaiola de folhas em volta dos inimigos, reversível | **novo: terreno temporário** |
| Almas da Luz | Sky Fracture, Crystal Storm, Light Disc, Chik | **Fagulha** — faíscas que ricocheteiam entre inimigos | ricochete (já existe) |
| Almas da Noite | Cursed Flames, Golden Shower, Onyx Blaster✓, Dao of Pow, Magical Harp | **Maldição** — chama amaldiçoada que salta | ricochete + debuff |
| Almas do Poder/Visão/Medo | Megashark, Optic Staff, Flamethrower✓ | conforme a arma-mãe | — |
| Espectro / Masmorra tardia | Shadowbeam, Inferno Fork, Spectre Staff, Paladin's Hammer, Sniper Rifle, Magnet Sphere, Keybrand✓, Tactical Shotgun | **Alma Roubada** — o dano vira cura e o ataque atravessa parede | roubo de vida |
| Mímicos | Daedalus, Flying Knife✓, Crystal Vile Shard, Dart Rifle✓, Clinger, Chain Guillotines✓, Soul Drain, Fetid Baghnakhs, Magic Dagger | **Emboscada** — o baú morde: agarra e cospe | **novo: agarrar e arremessar** |

### Eventos e chefes

| Família | Armas | Arte nova |
| --- | --- | --- |
| Duende | Shadowflame Bow/Hex Doll/Knife✓, Combat Wrench | **Chama Sombria** — fogo negro que marca |
| Pirata | Cutlass, Pirate Staff, Anchor | **Abordagem** — âncora que puxa o alvo até você |
| Lua de Abóbora | Horseman's✓, Bat Scepter, Raven Staff, Candy Corn✓, Jack O'Lantern✓, Dark Harvest, Stake Launcher✓ | **Colheita Negra** — círculo de foices girando |
| Lua Gelada | Christmas Tree✓, Razorpine, Blizzard Staff, Snowman Cannon, Elf Melter✓, Chain Gun, Candy Cane, Fruitcake, Red Ryder | **Presente Explosivo** — embrulhos que saltam e estouram |
| Marciano | Xenopopper✓, Xeno Staff, Laser Machinegun✓, Electrosphere, Influx Waver✓, Charged Blaster✓ | **Raio Trator** — puxa tudo para um ponto e detona |
| Exército Antigo | sentinelas✓, Brand of the Inferno, Monk staffs, Flying Dragon, Aerial Bane, Betsy's Wrath, Sky Dragon's Fury, Phantom Phoenix✓ | **Eterniade** — postura de guarda que devolve o golpe |
| Eclipse Solar | Death Sickle✓, Psycho Knife, Toxic Flask, Nail Gun✓ | **Terror** — invisibilidade curta e um golpe pelas costas |
| Lua de Sangue | Sanguine, Bloody Tear, Drippler Crippler, Vampire Frog, Blood Rain Bow | **Maré Vermelha** — chuva de sangue que cura você |
| Rainha Abelha / Esqueletron / Deerclops / PdC | Bee Keeper✓, Book of Skulls, Pew-matic, Weather Pain, Houndius✓, Breaker Blade✓, Clockwork, Laser Rifle | arte por chefe, tema do chefe |
| Plantera | Grenade Launcher, Venus Magnum, Nettle Burst, Leaf Blower, Flower Pow, Wasp Gun, Seedler✓, Pygmy | **Floração** — a arma brota e ataca sozinha por um tempo |
| Golem | Stynger✓, Possessed Hatchet, Heat Ray, Staff of Earth, Golem Fist✓ | **Punho de Pedra** — soco de pedra gigante |
| Duque Fishron | Flairon✓, Tsunami, Razorblade Typhoon, Tempest, Bubble Gun | **Ciclone** — redemoinho que suga |
| Imperatriz | Piercing Starlight, Nightglow, Eventide, Kaleidoscope, Terraprisma, Stellar Tune | **Aurora** — leque de lâminas de prisma |
| Senhor da Lua | Meowmere✓, Star Wrath✓, Terrarian, SDMG, Celebration MK2, Last Prism✓, Lunar Flare, Rainbow Crystal✓, Lunar Portal✓ | arte própria por arma (são poucas e marcantes) |
| Ioiôs (todos, 21) | Wood→Terrarian | **o fio** — família própria: comprimento, âncora, prender o ioiô no alvo |

### Sobras

Armas de vendedor, NPC de cidade, Shimmer, Halloween e as "armas-ferramenta" (machados, martelos,
motosserras que se balançam) ficam na genérica que já as cobre, e recebem arte de família só se a
família a que pertencem já estiver feita.

---

## 4. O que os mods vizinhos têm de aproveitável

Levantamento feito em `ExtendedMovset`, `LunaticMovset` e `terraria-lunatic-movset-mod`. O que já foi
trazido está marcado; o resto fica como reserva para quando uma família pedir.

| Peça | Onde está | Situação |
| --- | --- | --- |
| Fita de corte em três passes | `ExtendedMovset/Common/Effects/SlashArt.cs` | **trazido** como `SlashRibbon` |
| Tabela de cores por elemento | `LunaticMovset/Content/Elements/Element.cs` | **trazido** como `ArtPalette` |
| Soco de câmera | `LunaticMovset/Content/Elements/Projectiles/ElementProjectile.cs` | **trazido** como `ArtCamera.Shake` |
| Travada de um instante no mundo | `ExtendedMovset/Content/Projectiles/JudgmentCutEnd.cs` | **trazido** como `TimeStop.Grab` |
| Filtro de distorção com várias fontes | `LunaticMovset/Common/SpellDistortionSystem.cs` + `LunaticMovset-tools/Shaders/SpellDistortion.fx` | já temos o do AstralFx; trocar só se faltar tipo de deformação |
| Projétil dirigido por dados (um bolt, um feixe, uma zona, todos configurados por tabela) | `LunaticMovset/Content/Elements/Projectiles/SpellSpec.cs` | **a adotar na parte 5** — é o que evita 100 arquivos novos |
| Shader de preenchimento por canal (pinta sprite mantendo sombreado) | `LunaticMovset-tools/Shaders/CosmicRobe.fx` | reserva, para famílias que pedirem sprite "vivo" |
| Primitivas de pose do jogador (`Occupy`, `Hover`, `Lean`, `Drive`, combo com janela) | `ExtendedMovset/Common/Movesets/MovesetPlayer.cs` | reserva; nosso `HeldArtProjectile` cobre a maior parte |
| Agarrar e arremessar inimigo | `LunaticMovset/.../Exclusives.Void.Light.cs` | arquétipo que o mod ainda não tem — bom para uma família de corrente/chicote |
| Limpar imunidade antes do golpe final | `ExtendedMovset/Content/Projectiles/JudgmentCutEnd.cs` | truque para finalizações acertarem tudo |
| Carve de terreno com orçamento por tick | `LunaticMovset/Common/TileCarver.cs` | já vem pelo AstralFx |

## 5. Como as artes das famílias serão escritas

Com mais de cem armas pela frente, escrever uma classe por arte não se sustenta. O plano é o padrão
do `SpellSpec` dos vizinhos, adaptado:

- **Três projéteis genéricos dirigidos por dados** — um tiro (voa, persegue ou cai), uma zona (fica,
  pulsa, aplica efeito) e um corte (fita desenhada, linha de dano). Cada um lê uma "receita" de uma
  tabela: família, cor, tamanho, duração, debuff, comportamento.
- **A arte vira uma linha de declaração** em vez de um arquivo: arma, receita, multiplicador, tempo
  de espera.
- **Só ganha classe própria** a arte que faz algo que nenhuma receita cobre — como as exclusivas que
  já existem, que ficam exatamente como estão.

---

## 6. Progresso da execução (26/09/2026)

**273 artes** no total: 25 genéricas, 96 autorais e **152 de família**, cobrindo **264 armas** do
vanilla por família — sem nenhuma arma reivindicada por duas famílias (verificado por varredura das
listas `Weapons`).

Famílias fechadas:

| Leva | Famílias | Arquivo |
| --- | --- | --- |
| 1 | madeiras, cobre/estanho, ferro/chumbo, prata/tungstênio, ouro/platina, cajados de gema | `OreFamilyArts.cs` |
| 2 | meteorito, demonita, carmim, hellstone/submundo | `PreHardmodeFamilyArts.cs` |
| 3 | selva, abelha, osso/masmorra, gelo, deserto, céu, orbe/coração | `BiomeFamilyArts.cs` |
| 4 | cobalto/paládio, mithril/oricalco, adamantite/titânio, consagrado, clorofita | `HardmodeOreFamilyArts.cs` |
| 5 | ioiôs marcantes, lua de sangue, eclipse solar, duende | `YoyoAndEventArts.cs` |
| 6 | Plantera, Golem, Fishron, Imperatriz, Senhor da Lua, fragmentos lunares | `BossFamilyArts.cs` |
| 7 | marinho/pesca, espectro/masmorra tardia, mímicos | `MarineSpectreArts.cs` |
| 8 | pirata, lua de abóbora, lua gelada, marciano, Exército Antigo, almas | `EventFamilyArts.cs` |
| 9 | bumerangues, lanças simples, armas de pólvora, chicotes menores, invocações menores, sobras | `MiscFamilyArts.cs` |

O que ficou de fora de propósito: **varas de pesca** (pedido seu), armas-ferramenta (machados,
martelos, motosserras — seguem na genérica de ferramenta) e as armas de dano zero.

### O que falta

- Rever equilíbrio: várias artes de família saíram com números "de primeira passada".
- Famílias menores que ainda usam só a genérica: Shroomite, besouro, algumas armas de NPC de cidade.
- As artes autorais pendentes de ajuste fino que você listar no teste.

---

## 7. Equilíbrio e ferramentas (26/09/2026)

**281 artes**, cobrindo **317 armas e ferramentas** por família.

### Vara de pesca

O buff era 30% fixo para qualquer vara. Agora escala com a **força da vara**: 2% por ponto de
`fishingPole`, o que vai de 10% na vara de madeira a 100% na Golden Fishing Rod, e a duração também
escala — de um a cinco minutos. Uma vara melhor responde melhor, como devia ser desde o começo.

### Equilíbrio

Dois problemas estruturais que valiam por dezenas de artes:

- **`ArtBolt` não tinha imunidade local.** Um tiro com perfuração infinita acertava o mesmo inimigo
  seis vezes por segundo. Agora tem, com 20 ticks entre acertos no mesmo alvo.
- **`ArtZone` batia a cada 24 ticks por cinco segundos** — doze acertos por zona, e várias artes
  soltam seis zonas. Passou para 45 ticks e quatro segundos de vida.

E os ajustes pontuais: Guarda de Ferro (3s→2s, devolução 250%→180%, espera 7s→10s), Empurrão de Ombro
(empurrão e baque menores), Tiro Perfeito (400%→300%, espera 5s→8s), Kawai Jump (espera 10s→15s, já
que a duração triplicou), Automático (24→16 tiros), Tambor Cheio (20→14), Pólvora Negra (12→8 bagos)
e Mil Cortes (14→10).

### Ferramentas

Sete artes de ferramenta, por família, todas sobre o trabalho e não sobre a luta:

| Ferramenta | Arte | O que faz |
| --- | --- | --- |
| Picareta/machadela de hellstone | **Veio de Fogo** | tira o veio inteiro de hellstone ou obsidiana (até 90 blocos) e dá dois minutos de imunidade a lava |
| Picaretas consagradas (Pickaxe Axe, Drax, Picksaw) | **Visão Sagrada** | trinta segundos marcando minério, armadilhas (em vermelho) e inimigos (em laranja) ao redor |
| Picareta de ouro/platina | **Faro do Ouro** | seta de moedas apontando para o ouro mais próximo por um minuto, e o veio sob o cursor sai inteiro |
| Ferramentas espectrais | **Escavação Espectral** | cava 7×7 no cursor, de longe |
| Ferramentas de luminita | **Perfuração Lunar** | abre uma esfera de seis blocos de raio, com drops |
| Ferramentas de clorofita | **Rebrota** | planta até vinte mudas na grama ao redor |
| Picaretas de cobre a tungstênio | **Poço** | abre um poço de 2×22 debaixo do cursor |

A regra do veio: ele só segue **minério e gemas** (`MiningHelper.IsVeinTile`). Terra e pedra estão de
fora de propósito — seguir um veio de pedra apagaria metade do mundo num clique.
