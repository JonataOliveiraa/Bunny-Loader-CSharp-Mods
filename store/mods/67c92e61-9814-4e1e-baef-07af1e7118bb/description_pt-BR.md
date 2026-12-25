> **Conteúdo de fã não oficial.** Este mod é um trabalho de fã, sem fins comerciais, inspirado em Cyberpunk 2077. Não é afiliado, endossado nem patrocinado pela CD Projekt Red. O logo/arte, a música, os ícones e os nomes de Cyberpunk 2077 (Maxtac, Sandevistan, Militech, Arasaka, Blackwall etc.) pertencem à CD Projekt Red e aos respectivos detentores; veja os Créditos no fim e o `license.md`.

**Cyberware Sandevistan** (estilo Cyberpunk).

Faça o ![](content/Content/Items/Accessories/ApogeeSandevistan.png) **Militech Apogee Sandevistan** (8 Hellstone Bar, 30 Wire, 4 Lens em qualquer bigorna) ou pegue no menu de mods e **equipe num slot de acessório** (ou num dos 10 slots de Cyberware do inventário). Só então o botão touch **Sandevistan** funciona (Configurações > Controles > Editar).

Com a habilidade ligada: a tela fica azul-clara, o mundo desacelera e você acelera, você tem **100% de esquiva** e toda criatura em **200 blocos** fica atordoada até desligar ou acabar. Equipado, ele também dá **+120 de vida máxima** e deixa um rastro de imagens residuais colorido pela sua velocidade (configurável no Config do mod).

## Ciberpsicose (Cyber Psychosis)

- Equipado: **0,5% de chance a cada 5 segundos**. Ao ligar: **5%** de ciberpsicose imediata. Usando: **10% por segundo**, no máximo **5 segundos** seguidos (depois, ciberpsicose). Recarga de **5 segundos** ao terminar; dá para desligar a qualquer momento.
- A ciberpsicose cancela tudo, **atordoa você por 3 segundos** sob um glitch vermelho e custa **200 de vida**. Cada Cyberware equipado soma chance e dano; abaixo de 15% de vida, ela **mata na hora**.
- Um painel no canto inferior esquerdo mostra a chance combinada por 5 segundos (e por minuto), a contagem até a ciberpsicose forçada e o aviso de vida baixa. Some quando você não usa nenhum Cyberware.
- Esses números são fixos e não mudam no Config.

## Cyberwares

- **Reinforced Muscles**: +3 de defesa, +40 de vida máxima, pulo de 36 blocos, sem dano de queda, dash (toque duplo ou botão Dash do jogo) a cada 0,5s com +20% de velocidade por 1s; 0,2%/5s de ciberpsicose.
- **Nano Plating**: +7 de defesa, +40 de vida máxima, -25% de dano recebido, regenera 20 de vida/s; 0,25%/5s.
- **Spring Joints**: +16 de vida máxima e +1 de defesa a cada 50 de vida máxima (×1,1).
- **BioDyne Berserk MK1**: +7 de defesa; botão **Berserk** próprio: por 5s, +75% de dano, +200% de velocidade de ataque, +40% de vida máxima e de regeneração, com banner BERSERK MODE. Desliga quando quiser; recarga de 20s. Duas habilidades juntas: 30% de ciberpsicose a cada 2s.
- **Adreno-Trigger**: +40 de vida máxima; acertar um inimigo ativa por 3s +35% de velocidade, 30% de esquiva e +80% de cura (recarga 2s).
- **Para Bellum**: +5,5% de defesa. **Titanium Bones**: +120 de vida máxima, +12 de defesa. **Carapace**: +40 de vida máxima, +19 de defesa, +35% de cura. **Gorilla Arm**: +10 de defesa, +20% de dano. **Jenkins' Tendons**: +22 de defesa, +30% de velocidade. **Clutch Padding**: +20% de velocidade de ataque, +5% corpo a corpo, +150% à distância.
- **Axolotl**: +5 de defesa, bônus de dano/velocidade/vida e **-15% de chance de ciberpsicose** (multiplica a chance por 0,85).
- **Microgenerator**: +2 de defesa, +50% de dano à distância; acertar um inimigo (balas incluídas) causa **200 de dano elétrico**, com choque que salta para inimigos próximos.
- **Militech Falcon Sandevistan**: como o Apogee, mas dura **20s**, recarga de **3s** e chances de ciberpsicose **60% menores**.
- **Second Heart**: +100 de vida máxima, regenera 50/s e cura tudo ao cair abaixo de 20% de vida (recarga 30s).
- Todos funcionam nos slots de Cyberware, de acessório (inclusive vaidade) e de armadura. Receitas em qualquer bigorna (`Common/Recipes/CyberRecipes.cs`).

## Cyberdeck Militech Canto Mk.6

+5 de defesa e +90% de dano mágico. Desbloqueia o botão **Blackwall Gateway**: atordoa até **200 inimigos** em **50 blocos**, causa dano mágico de **99% da vida máxima** de cada alvo quando a coluna de partículas vermelhas irrompe e incendeia os sobreviventes. Recarga de 5s, custa 50 de mana (só gasta se houver alvo).

## Immunoblockers

Poção (Alchemy Table: 20 Bezoar, 40 Soul of Sight, 5 Hallowed Bar). Dá o buff **Immunoblock** por **5 minutos**: **-60% de chance de ciberpsicose** (×0,4). Acumula: cada poção é uma dose com cronômetro próprio e reduz a chance de novo.

## Maxtac (NPCs hostis)

Nunca surgem sozinhos: só quando uma equipe é invocada. Resistem ao seu Sandevistan (têm o próprio), deixam rastro igual ao seu e atravessam paredes voando quando perdem você de vista. Somem quando você morre. Cada um tem **30% de chance** de soltar um Cyberware ao morrer (o Canto Mk.6 nunca cai assim).

- **Mantis**: 36.000 de vida, 50 de defesa, 100 de dano de contato, corre na sua velocidade e dá dash em você.
- **Tanker**: 90.000 de vida; mantém 20 blocos de distância e dispara rajadas de feixes dourados (50 de dano).
- **Ranger**: 60.000 de vida; mantém 20 blocos e dispara 50 balas em 2 segundos (80 de dano), depois descansa 1s.
- **Netrunner**: 30.000 de vida; mantém 30 blocos e, a cada 8s, hackeia você: atordoa por 1s, desliga seu Sandevistan e causa 100 de dano direto (quebre a linha de visão para cancelar).

## Maxtac Summoner

Consumível (50 Soul of Might, 70 Soul of Fright, 36 Hellstone Bar, 15 Soul of Light, 20 Soul of Night, em qualquer bigorna). Uma linha vermelha surge sob seus pés, a **Maxtac Siren** toca, a nave desce de 50 para 20 blocos e a equipe (Mantis, Tanker, Ranger, Netrunner) é lançada, com o **Maxtac Theme** tocando até todos morrerem. A cada 5 ciberpsicoses, uma equipe também é invocada sozinha.

## Armas

Quase todas **não usam munição**, têm carregador e recarga, e as balas ativam o choque do Microgenerator. Receitas em qualquer bigorna; números nos arquivos `*Stats.cs` em `Common/Stats/`.

- **Apparition**: pistola, feixe azul de 90 de dano; a cada 3 tiros, bala explosiva de 200 + eletricidade. **Liberty**: 60 de dano, ricocheteia. **Nue Maiko**: 5% da vida máxima por tiro e veneno em alvo com 40% ou menos. **Tamayura**: 80 de dano, 10% de headshot de 20% da vida máxima. **Quasar**: como a Apparition, carregador de 20 e explosão de 10% da vida máxima. **Unity**: 30 de dano, atravessa paredes e inimigos.
- **HMG**: 1 tiro a cada 0,2s, 5 de dano, 20% de travar por 10s a cada recarga. **Defender**: 30 de dano, nunca trava, ricocheteia e atravessa. **MA70 / MA70 Collection**: 60 de dano, balas verdes explosivas.
- **Umbra / Masamune** (Default, Rogue, Arasaka 2077): linha de rifles automáticos, cada um pede o anterior. **Kyubi Myers**, **Umbra Legendary**, **Saratoga**, **Shingen**, **Dian**, **Sor22**, **Achilles**, **Nekomata Breakthrough** (feixe que se divide em 10 balas teleguiadas), **Tactician** e **Erebus** (feixe vermelho, 20 tiros/s, Blackwall Gateway em inimigo com 20% de vida) completam o arsenal de fogo.
- **Burya Revolver**: 4 balas explosivas; sem nenhum Cyberware, cada tiro custa 50 de vida. **Overture Cassidy** (300) e **Kerry** (100). **Silverhand Revolver**: balas vermelhas de % da vida máxima, rajada carregada de 6 tiros e modelo que gira.
- **Carnage Default/Mox** e **Igla Sovereign**: escopetas de leque de projéteis, sem munição.
- **Errata / Scalpel / Black Unicorn**: katanas com rastro colorido; a cada 10 golpes, dash invulnerável em direção ao cursor. **Chainsword**: segure para erguer e fatiar sem parar quem estiver ao alcance. **Butcher's Knife, Machete, Kukri, Sword Witcher** e outras lâminas corpo a corpo.
- **Granadas (8)**: Cutting, EMP, Flash, Frag, Incendiary, Ozobs Nose, Recon e Smoke — arremessáveis, acumuláveis, explodem na parede, no inimigo ou após ~0,8s.
- **Armas de arremesso (7)** e **corpo a corpo iniciais (8)**: machados, facas, bastões, pé de cabra etc., com receitas simples em qualquer bigorna.

## Créditos

- Código do mod e assets originais: **Mary** e **Mracula** (licença MIT, veja `license.md`).
- Logo/arte, música (Maxtac Siren / Maxtac Theme), ícones e nomes de personagens, itens, facções e lugares de Cyberpunk 2077: **CD Projekt Red** e respectivos detentores. Conteúdo de fã não oficial e sem fins comerciais; sem afiliação, endosso ou patrocínio da CD Projekt Red. A licença MIT não cobre esse material.
