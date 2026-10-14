# Prompt para a sessão do MultiEquip

Copie tudo abaixo da linha para a outra sessão.

---

Trabalhe no mod **MultiEquip** (`C:\Users\Vini\Dev\MultiEquip`).

## Contexto

Tenho um segundo mod, **DynamicsImprovments** (`C:\Users\Vini\Dev\DynamicsImprovments`), que adiciona
"Artes da Guerra": ataques especiais por arma, ativados com uma tecla (F, ou botão do meio do mouse
quando o MultiEquip não está usando esse botão).

Ele já foi escrito para conversar com o MultiEquip por **`Mod.Call`**, sem referência de assembly,
para que os dois projetos continuem independentes e cada um compile sozinho. Falta o outro lado:
o MultiEquip precisa **responder** a essas chamadas. Nada do que existe hoje deve mudar de
comportamento; é só expor o que já existe, mais uma novidade (o item 5).

O lado que já está pronto está em `DynamicsImprovments\Common\Integration\MultiEquipApi.cs`, e é a
referência do contrato. Leia esse arquivo antes de começar.

## O que fazer

Implemente `public override object Call(params object[] args)` em `MultiEquip.cs` (crie um arquivo
próprio, por exemplo `Common/MultiEquipApi.cs`, e deixe o `Call` apenas repassando, se ficar mais limpo).

O primeiro argumento é sempre o nome do comando, como `string`. Comandos:

### 1. `"ApiVersion"` → `int`
Retorna `1`. Se algum dia o contrato abaixo mudar de forma incompatível, suba esse número.

### 2. `"MultiEquipActive", Player player` → `bool`
`true` quando o jogador está de fato usando o MultiEquip, ou seja, **módulo equipado E o toggle da
tecla V ligado** (`MultiEquipPlayer.HasModule && MultiEquipPlayer.Enabled`).

Isso decide quem fica com o botão do meio do mouse: enquanto for `true`, o outro mod deixa de usar
esse botão e só aceita F.

### 3. `"GetOrderTwins", Player player, Item weapon` → `Item[]`
Os itens do grid do MultiEquip que são "irmãos" da arma passada, ou seja:

- a arma passada pertence a alguma `OrderKind` (use `OrderRules.Classify`);
- o amuleto daquela Order está equipado (`OrderPlayer.WornOrders[(int)kind]`);
- o item do grid é da **mesma** Order;
- o item passado em `weapon` não entra na lista (compare por referência, não por tipo: podem ser
  duas espadas iguais);
- em ordem de grid (mesma ordem que `OrderPlayer.ActiveSlots` usa).

Se não houver nenhum, retorne um array vazio, nunca `null`. Se o amuleto não estiver equipado,
retorne vazio também.

### 4. `"GetCompanionPosition", Player player, Item twin` → `Vector2?`
A posição atual da cópia flutuante daquele item, ou `null` se não existir cópia no momento.
(As cópias são os projéteis `OrderCompanion`.) Retorne o centro do projétil.

### 5. `"SummonCompanions", Player player, Item weapon, int ticks` → `bool`
Esta é a única parte nova de verdade.

Hoje as cópias só aparecem enquanto o jogador **usa** o item (`OrderPlayer.PostItemCheck` detecta o
uso). As Artes da Guerra não são um uso normal de item: o jogador aperta a tecla e o outro mod faz o
ataque com projéteis próprios. Então preciso de uma "janela de uso externo":

- ao receber a chamada, trate a Order da arma como ativa por `ticks` ticks, exatamente como se o
  jogador estivesse usando aquele item;
- durante a janela, as cópias devem ser invocadas e se comportar normalmente (perseguir alvo,
  atacar, atirar, minerar), com as mesmas regras de sempre, inclusive não gastar munição;
- a janela deve cair sozinha ao terminar o tempo, ao trocar de item, ao morrer ou ao sair do mundo;
- se o jogador começar um uso normal do item durante a janela, o uso normal manda, sem duplicar cópias;
- só o cliente dono precisa disso (`Player.whoAmI == Main.myPlayer`), como o resto do sistema de Orders;
- retorne `true` se a janela foi aberta, `false` se não (sem amuleto, sem módulo, item sem Order,
  `ticks <= 0`).

## Regras para o `Call`

- Nunca lance exceção para fora: comando desconhecido, número errado de argumentos ou tipo errado
  retornam `null` (e, em caso de tipo errado, um `Mod.Logger.Warn` ajuda a depurar).
- Compare o nome do comando ignorando maiúsculas/minúsculas.
- Aceite `Player` e `Item` direto, e trate `null` sem quebrar.
- Não mude nada do comportamento atual do mod: amuletos, grid, toggle V, munição e cópias continuam
  como estão. O `Call` só lê o estado e, no caso 5, abre a janela.

## Depois de implementar

- Documente no `README.md`, numa seção nova "## API para outros mods", com a tabela dos 5 comandos,
  seus argumentos e retornos, e a observação de que a versão da API é a 1.
- Teste no jogo: com módulo equipado e o amuleto da Order de espada, com 3 espadas no grid,
  `GetOrderTwins` precisa devolver 2 itens; com a tecla V desligada, `MultiEquipActive` vira `false`.
- Compile com `dotnet build` na pasta do mod (feche o tModLoader ou desative o mod antes, senão o
  empacotamento falha com TML003).

## Aviso sobre a tecla

O MultiEquip mapeia itens no botão do meio do mouse. O outro mod já cede esse botão sozinho quando
`MultiEquipActive` é `true`, então **não mude nada nos controles do MultiEquip**.
