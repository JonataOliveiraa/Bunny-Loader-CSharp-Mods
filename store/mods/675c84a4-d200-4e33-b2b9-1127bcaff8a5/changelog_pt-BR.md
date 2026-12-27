## Changelog

Formato: versões do mais recente para o mais antigo. Datas no formato AAAA-MM-DD.

## 0.15.5 — 2026-12-27

- Descrições, guia, FAQ e dicas dos itens corrigidos para os números reais: espada +23% por adaptação completa (até +150%), cortes de luz a partir de 6 adaptações (até 8), 500 de vida curados ao completar, Evolução até +275% de dano e +155 de defesa.
- Botões de toque nomeados como funcionam no celular em todos os idiomas; nenhuma tecla de teclado no texto do jogador.
- Mais leve e suave: dois arquivos de som duplicados removidos (o mesmo som, mantido uma vez), busca de alvo das ondas escalonada entre elas, desenho do rastro limitado ao rastro real, guardas mortos de servidor dedicado removidos.
- Publicado por Mantovani com permissão do autor; Umgallego continua sendo o autor.

## 0.15.4 — 2026-12-27

- Otimização: a onda não percorre mais todos os NPCs a cada tick; ela procura a cada 6 ticks e só revalida o alvo guardado entre as buscas. Menos partículas de rastro por onda, e a espada lê os dados do jogador uma vez por cálculo de dano!

## 0.15.3 — 2026-12-24

- Novos sprites da Espada do Extermínio e da onda.
- **Onda reformulada**: cresce ao sair, guina de leve para o inimigo mais próximo (cerca de 16 blocos), desacelera sobre o alvo para acertar várias vezes (até 5 acertos, a cada 10 ticks por inimigo) e some aos poucos. Cada acerto seguinte do mesmo corte causa 12% menos dano (máx. -48%), mantendo o poder total controlado.
- **Visual**: rastro de energia azul, brilho e faíscas na onda, explosão ao acertar e rastro azul na lâmina durante o golpe.
- Guia e FAQ corrigidos: as ondas começam com 4 adaptações completas.


## 0.15.2 — 2026-12-23 

- **Balanceamento**: o dano somado de Evolução e Reforço tem teto de ×4,5. Com a Evolução alta, o Reforço ainda dá no mínimo +15% de dano (no início e no meio do jogo nada muda). A defesa somada de todos os bônus do mod (guarda adaptativa, Reforço, Evolução e domínio) tem teto de +170.
- **Segurança com outros mods**: valores de resistência inválidos ou desconhecidos são ignorados, nunca viram imunidade; os ganchos de dano recebido e de bônus ofensivo capturam erros inesperados, registram uma vez no log e deixam o golpe seguir sem modificação.
- **Desempenho**: a chave do alvo é calculada uma vez por golpe (eram duas); a reconciliação periódica percorre as adaptações uma vez (eram três); o painel da HUD guarda as linhas visíveis por tick em vez de recalcular várias vezes por quadro; a tabela de recarga por inimigo tem limite.
- **Interface**: uma barra fina sob o título do painel mostra o progresso para o próximo nível de domínio.
- **Salvamento**: um registro de domínio danificado não impede mais o personagem de carregar (é ignorado e o domínio recomeça em 0).


## 0.15.1 — 2026-12-21

### Domínio de combate
A adaptação continua sendo o sistema principal; o domínio soma bônus pequenos e com teto.

- **Domínio de combate** (níveis 0 a 10), independente do progresso de cada adaptação. Cresce com ameaças diferentes que causam dano relevante (+2 na primeira vez), lutas em que você participa (+1), lutas longas (+3), adaptações concluídas durante a luta (+4) e uso do Reforço ou da Reversa na luta (+1). Golpes abaixo de 6 de dano ou 3% da vida máxima nunca contam, cada ameaça rende pontos de luta no máximo 4 vezes e os pontos de luta têm recarga de 30 s: levar dano de uma fonte inofensiva não aumenta o domínio.
- **Defesa**: contra uma ameaça em aprendizado (ainda não completa), até 6% menos dano (proporcional ao progresso), até +3% contra sequências repetidas, até 20% menos repulsão e até +20% na resistência a debuffs já aprendidos (resistência total limitada a 90%). A redução extra gasta 1,5 de energia por golpe e não funciona sem energia. A partir do nível 3, +1 de defesa a cada 3 níveis (máx. +3) durante a luta, com ao menos uma adaptação completa.
- **Ataque**: contra uma ameaça estudada que te atacou no último 1,5 s, até +5% de dano (proporcional ao progresso), somado ao bônus ofensivo existente. Nada contra ameaças não estudadas.
- **Energia**: custos até 5% mais baratos; a redução total (evolução + domínio) nunca passa de 35%.
- **Revisão da Energia Reversa**: a regeneração passiva da evolução não soma com a cura da Reversa enquanto ela está ligada, e a vida roubada por golpes tem teto de 2% da vida máxima por segundo.
- **Espada do Extermínio**: até +10% de dano pelo domínio, separado do teto de crescimento (+150%) e só com ao menos uma adaptação completa.
- **HUD**: o título do painel mostra o nível ("Dom. N"); subir de nível exibe um aviso; `/mahoraga status` mostra nível, pontos, ameaças conhecidas e lutas.
- Nova opção **Domínio de combate** (liga/desliga), nos cinco idiomas.

## 0.12.0 — 2026-12-20

### Adicionado
- **Energia Reversa contínua**: ligue para curar uma % da vida máxima por segundo enquanto ela gasta energia. Você anda 15% mais devagar, seus golpes roubam 4% do dano como vida, e ela desliga sozinha com a vida cheia ou sem energia. Há uma recarga curta e uma exaustão depois.
- **Maestria da energia**: as adaptações completas deixam os custos até 30% mais baratos, a regeneração até +100% e a cura da Reversa até 6% da vida máxima por segundo. Com 8 adaptações o Reforço mantém 25% da regeneração; com 10 a Reversa remove um debuff a cada 2 segundos.
- **Botões de energia clicáveis** (Reforço e Reversa) no painel da HUD, com estados de pronto, ativo e recarga.
- Novas opções: *Energia máxima (%)*, *Regeneração de energia (%)* e *Botões de energia*, traduzidas nos cinco idiomas.
- A regeneração de energia agora acompanha a energia máxima, e cada golpe que você acerta devolve um pouco de energia.

### Corrigido
- **A posição da HUD agora fica salva no personagem** (antes voltava ao padrão toda vez que o jogo abria). Mudar X/Y nas configurações restaura a posição.
- Tirar a Roda ou morrer agora desliga o Reforço e a Energia Reversa.

### Documentação
- Nova licença, Guia e FAQ atualizados (categoria Explosão, painel único da HUD, energia máxima 500, vida recuperada ao completar).

### Agradecimento!
- Um obrigado especial ao canal **Chefão-71** por postar um vídeo sobre o mod!

## 0.11.0 — 2026-12-18

### Adicionado
- **Adaptação a explosões**: projéteis hostis explosivos (bombas, granadas, foguetes e similares) compartilham uma categoria *Explosão*. Ao completar, você fica imune; enquanto aprende, o dano é reduzido aos poucos.
- **Regeneração passiva evolutiva**: cura lenta ao longo do tempo que cresce com adaptações completas (teto baixo para continuar útil sem quebrar o jogo).
- Ícone de explosão e traduções nos cinco idiomas.

### Alterado
- Banner refeito em JPEG em tamanho comum, para aparecer na página do mod.
- Texto de uso do `/mahoraga reset` atualizado (remove Impacto, inclui Explosão).

### Agradecimentos
- Obrigado especial ao **Mantovani** por refazer os sprites do mod!

## 0.10.0 — 2026-12-17

### Adicionado
- **Guia** e **FAQ** dentro do mod.
- Painéis da HUD **arrastáveis com o dedo**, acima do inventário.

### Alterado
- Ao completar uma adaptação, a fonte **não causa mais dano nenhum** (antes causava 1) e completa cura **520 de vida**.
- Adaptar ao afogamento concede **guelras infinitas**.
- **Espada do Extermínio**: dano base 21, crescimento de 20% por adaptação completa (teto +400%).
- **Evolução**: dano até +262% e defesa até +137. **Energia reversa** mais forte (cura até 355).
- HUD de completados mostra "Completo · imune".
- **Sprites refeitos no padrão do jogo**, tooltips em linhas curtas nos cinco idiomas e a **roda inclinada girando sobre a cabeça**.
- Descrições refeitas nos cinco idiomas, com tema de cores do mod.

### Removido
- Categorias **Impacto direto** e **Sufocamento** (esta temporariamente, para revisão).
- Item e código de teste internos.

## 0.9.0 — 2026-12-15

### Adicionado
- **Adaptação ao derrotar**: matar inimigos também ensina a roda, com **famílias de inimigos** compartilhando a mesma adaptação (chefes continuam individuais).
- Categorias novas: **Maldição**, **Sangramento**, **Corrosão** e **Empurrão**.
- Mais debuffs do jogo base nas categorias existentes (incluindo Fedor como Veneno).
- **Aceleração por repetição** e **bônus ofensivo** contra alvos já aprendidos.
- Página de **FAQ**.

## 0.8.0 — 2026-12-13

### Adicionado
- **Espada do Extermínio**: cresce com adaptações completas e, a partir de 3, libera cortes de luz.
- Receita: Roda da Adaptação + barras de Hellstone + barras de Ouro, na bigorna de mithril.

## 0.7.0 — 2026-12-13

### Adicionado
- **Energia Amaldiçoada**: enche ao tomar dano; gasta em **Reforço Corporal** (Z) e **Energia Reversa** (X).
- Botões de toque e feedback na interface.

## 0.6.0 — 2026-12-12

### Adicionado
- Sons da roda (clique, badalo, subida, pulso) e animação mais viva (pulso de escala, partículas, brilho).
- Opção visual para ligar/desligar os sons da roda.

## 0.5.0 — 2026-12-12

### Adicionado
- Adaptação por **tipo de projétil**.
- Eventos ambientais: **queda**, **lava** e **afogamento**, cada um com progresso próprio.
- **Evolução**: aumento permanente de dano e defesa a cada adaptação completa.
- Cura leve ao completar uma adaptação.

## 0.4.0 — 2026-12-11

### Adicionado
- Adaptação **progressiva** (0% a 100% de resistência enquanto aprende).
- Adaptação individual por inimigo.
- Configuração de redução máxima contra inimigo específico.
- Textos de combate ("Adaptando X%", "Resistido").

### Alterado
- Adaptação completa a inimigo: dano fixo em 1 (depois substituído por imunidade total).

## 0.3.0 — 2026-12-10

### Adicionado
- Sistema de adaptação com seis categorias: fogo, veneno, gelo, choque, controle e impacto direto.
- HUD compacta, ícones de adaptação completa.
- Comandos `/mahoraga status` e `/mahoraga reset`.
- Configurações de jogabilidade e visual.

## 0.2.0 — 2026-12-09

### Adicionado
- Roda da Adaptação (acessório) que aprende com o fogo.

## 0.1.0 — 2026-12-08

### Adicionado
- Projeto base: manifesto, classe principal e sistema de log.
