# Weapon Level

## Sobre o mod

Weapon Level adiciona progressão individual às armas. Cada arma ganha experiência ao participar da derrota de NPCs hostis e evolui de nível, melhorando seus atributos de combate.

A progressão é registrada separadamente para cada ID de arma em cada mundo. Isso significa que a mesma arma pode ter níveis e quantidades de experiência diferentes em outros mundos. O progresso das armas é salvo junto com o seu personagem.

No multijogador, cada jogador tem seus próprios níveis, experiência e gemas. Cada jogador que causa dano a um inimigo ganha experiência para a arma que está segurando. Todos precisam usar a mesma versão do mod.

Armas de invocação (Summon) e sentinelas (Sentry) também podem evoluir como equipamento de suporte: quando um jogador envolvido na derrota de um NPC possui armas Summon ou Sentry no inventário, elas também recebem a experiência daquela eliminação. A quantidade recebida aparece em um texto flutuante ciano.

## Atributos ganhos por nível

Os bônus começam a partir do Nível 2. Toda arma recebe:

- **+1 de dano fixo** por nível conquistado
- **+1% de dano total** por nível conquistado
- **+1% de chance de acerto crítico** a cada **2 níveis**
- **+1% de velocidade de uso** por nível conquistado, até o multiplicador máximo de **2x** a velocidade de uso original da arma
- **+0,02 de escala da arma** por nível conquistado, até um bônus máximo de **+1,0** (somente armas corpo a corpo)
- **-1% de custo de mana** por nível, até uma redução máxima de **-75%** (armas que usam mana)
- **+1 projétil bônus** a cada **10 níveis** (armas que disparam projéteis)

### Projéteis bônus

A cada 10 níveis, uma arma que dispara projéteis lança um projétil extra a cada uso. Cada projétil bônus:

- causa **10% do dano da arma** (mínimo de 1)
- surge com uma leve variação aleatória de posição
- acerta cada inimigo apenas uma vez

Projéteis bônus não se aplicam a armas sem projétil, nem a armas de invocação (Summon), sentinelas (Sentry), canalizadas ou que invocam por buff. O tooltip só mostra a linha de projétil bônus em armas que podem dispará-los.

### Tooltip

O tooltip da arma mostra o nível e a EXP, o dano resultante, a chance crítica, o custo de mana e a velocidade de uso, com a quantidade ganha em ciano. A escala é aplicada às armas corpo a corpo, mas não é exibida no tooltip.

## Experiência

### Experiência necessária para o próximo nível

A experiência necessária é calculada com base no nível atual da arma:

`EXP = 100 + (25 * nível * nível)`

Exemplos:
- Nível 1 → 125 EXP
- Nível 2 → 200 EXP
- Nível 3 → 325 EXP
- Nível 4 → 500 EXP
- Nível 5 → 725 EXP
- Nível 6 → 1.000 EXP

Qualquer experiência excedente é mantida quando a arma sobe de nível.

### Experiência ganha ao derrotar um NPC

A experiência é concedida somente quando um NPC hostil morre. A recompensa base é:

`EXP base = (25% da vida máxima do NPC) + (50% do dano do NPC) + (100% da defesa do NPC)`

Cada NPC derrotado aplica uma variação aleatória única entre **-5% e +5%** sobre a recompensa base:

`EXP final = EXP base * multiplicador aleatório (0,95 a 1,05)`

A mesma recompensa final é concedida a cada arma registrada como responsável por causar dano naquele NPC. Armas Summon e Sentry elegíveis que estejam no inventário dos jogadores envolvidos também recebem a recompensa como armas de suporte.

## Poções de experiência

O Mercador vende a **Poção de EXP de Arma (5%)**, disponível normalmente, e a **Poção Maior de EXP de Arma (10%)**, disponível somente no Hardmode. Cada poção aumenta a experiência recebida pelas armas por **4 minutos**. Se os dois efeitos estiverem ativos, somente o bônus maior de 10% é aplicado; os bônus não se acumulam.
