# Changelog

## 1.3.9 - 2026-12-27

- Corrigida a troca do Genoshi dando o item errado (por exemplo Chave Sombria virando madeira)
- Corrigidas as espadas da Menace presas no chão invisíveis: agora desenham na camada normal de projéteis
- Otimização de desempenho sem mudar comportamento: removidos scans que rodavam todo tick sem nada acontecendo (parado na cidade, o mod fazia milhares de consultas ao jogo por tick à toa)
- Lutas de chefe mais leves: projéteis de chefe não varrem mais os 255 slots de jogador todo tick, e a busca de alvo testa distância antes das checagens caras
- Minions, sentries e pets procuram alvo novo a cada poucos ticks em vez de todo tick (aquisição pode atrasar até ~0,1s); poeira e partículas fora da tela não são mais processadas
- Encontros cinematográficos e checagens de mundo rodam em intervalos em vez de todo tick (podem atrasar até 0,5s)
- Interface mais leve por frame e caches de tipos/texturas nos caminhos quentes
- Cor do raio do Dragon do Seth corrigida: o feixe estava lavado pra branco com franjas arco-íris e mais que o dobro da largura do PC; agora desenha com a textura de chamas do próprio raio tingida pela cor de chama do Seth, na escala original do PC. O mesmo conserto cobre o pilar Lunarflare, a trilha do Hummer e a transformação Skull
- Cores de trilha corrigidas na mariposa do Gravekeeper, Void Bolt, Paraffin Flaming Bolt, Constellation Bolt e Baseball: agora desenham com a própria textura em vez da trilha desenhada antes. A corrente do Vinemonger e a chama do pet Master Paraffin agora usam o recorte de frame em vez de espremer a folha de frames inteira
- Sprite da espada pesada não some mais ao acertar inimigo, boneco ou chefe: a lâmina agora fica visível durante o congelamento de impacto, como no PC

## 1.3.7 - 2026-12-24

- Pôsteres de fotografia agora mostram a foto: no ícone do inventário, da hotbar e do álbum, no item no chão e no pôster colocado na parede
- Nome do pôster de fotografia corrigido: não mostra mais a chave crua de localização; cada pôster agora mostra "Pôster: <NPC>" no seu idioma (o mesmo formato foi corrigido em alguns nomes de buffs e projéteis, e três nomes de projéteis do Seth que faltavam foram adicionados)
- Aviso gigante no topo da descrição do mod: bugs e qualquer outra coisa devem ser reportados no servidor do Bunny Loader no Discord, para o Mantovani

## 1.3.6 - 2026-12-13

- Novo botão touch 'Fúria da Vampira': aparece com a vampira do Cajado Escarlate invocada e libera a fúria dela (o combo antigo de Shift + toque duplo para baixo continua funcionando)
- Habilidades dos conjuntos de armadura e o ataque de execução da The Hummer agora indicam o botão 'Habilidade da armadura' nas descrições; o botão também aparece montado na The Hummer com o upgrade dela
- Envelopes, caixas e bolsas do tesouro agora dizem para tocar em Usar no inventário para abrir, em vez de clique direito
- Corrigido o Envelope da Masmorra não abrindo: ele volta a mostrar a opção de abrir e abre com uma Chave Dourada (sem chave, nada é consumido e nenhuma recompensa é dada)
- Descrições dos itens agora indicam o botão de ataque secundário em vez de clique direito
- Corrigida a sentinela Fenda Quântica da Smart Stick não causando dano (faltava a flag friendly no relâmpago em cadeia; o relâmpago do chicote Sparky tinha o mesmo problema e foi corrigido junto)
- Corrigido o spam de exceção ao desenhar armaduras quando um valor de slot de equipamento caía fora do limite válido (reportado com a JellySlimeplate; a mesma guarda foi adicionada ao desenho da Crab Breastplate, do pet Froglet e do Phantom Hat)
- Corrigido o hover das armas heavy melee ao cair com o analógico na diagonal para baixo (removido o freio de queda durante os swings)
- A reforja de armadura do Vulcano agora usa a interface do Polidor de Armadura: as peças vestidas aparecem e são selecionadas por toque, com o custo em moedas mostrado antes de reforjar

## 1.3.5 - 2026-12-11

- Corrigido um crash ao acertar com o Tomo Monólito após sessões longas (um item em cache obsoleto podia zerar a consulta do cooldown do escudo); cooldowns de Zweihander, Chikage, Big Gaboonga e Eccentric Scissors conferidos, já usam item vivo/fresco

## 1.3.4 - 2026-12-10

- Corrigido o Caos Astral que não atirava (a carga nunca nascia porque a animação de uso era curta demais para o tiro disparar)

## 1.3.3 - 2026-12-10

- Corrigidos os baús do navio e os baús trancados do Basalto: os 3 baús Frostbite do navio agora abrem sem chave, cada um com um item principal diferente (FrostyGlove, Starburst Staff, Klobbe), e os 7 baús trancados abrem com chave — exatamente 1 baú do Champion (Memento Vivere, Epic Seth Lore, Seth Wings, Basalt Old Music Box) e 6 baús Tectonic com armas e acessórios diferentes. O loot continua certo depois de recarregar o mundo
- O navio agora nasce enterrado dentro do bioma de gelo subterrâneo, com neve e gelo ao redor
- As estrelas douradas do excesso de mana agora aparecem corretamente, com o mesmo tamanho das estrelas azuis
- Os ícones de habilidades (chama da Solstice, barra do Vínculo Etéreo e gimmicks dos lacaios) agora ficam grudados no jogador em qualquer zoom
- Corrigido o teleporte dos espelhos Relay, Unity e Space Cell Phone
- Corrigido a UI do caldeirão abrindo sozinha durante a luta perto dele — agora só abre quando você toca nele
- Corrigidos os cooldowns de itens que ficavam travados
- Corrigido o míni-chefe Breathtaker que não spawnava (o fósforo agora dropa corretamente)
- Várias correções para deixar o port igual à versão de PC do mod
- Corrigido o Caos Astral que não atirava (só fazia a animação de levantar o livro)
- Corrigido o Globo Celestial que não escondia a transformação de lobisomem/tritão ao fechar o olho
- Corrigido as notificações de desbloqueio de foto que apareciam como chaves cruas em vez de texto

## 1.3.2 - 2026-12-07

- Corrigido o crash de estouro de pilha ao equipar Fragmento de Pedra Brilhante ou Crânio Atrativo à noite e invocar um lacaio ou sentinela
- Interface do Polidor de Armadura refeita no estilo nativo do Terraria — agora funciona com todas as armaduras do jogo e de mods, mostra o prefixo e o efeito de cada peça, e só consome um kit ao polir
- Corrigido falar com a Spirit depois de derrotar o chefe dela
- Corrigido Lazurite (minério, barra e tijolo) e outros itens colocáveis que não empilhavam
- Pequenas otimizações de desempenho

## 1.3.0 - 2026-12-05 - 1.3: várias correções e melhorias gerais

- Correções das armaduras (média e baixa da auditoria) e dos gores não encontrados.
- Coração de Vodu corrigido: o efeito do primeiro golpe não fica mais preso na tela, e os projéteis invisíveis não ficam mais vivos para sempre derrubando o FPS — o dano dobrado continua funcionando.
- Grupos de receitas corrigidos (as receitas do Manto do Observador de Estrelas e do Gancho do Caçador funcionam de novo).
- Polidor de Armadura em inglês para jogadores internacionais.
- Tooltips longos de uma linha só agora quebrados em linhas.
- Várias correções e melhorias gerais no port.
