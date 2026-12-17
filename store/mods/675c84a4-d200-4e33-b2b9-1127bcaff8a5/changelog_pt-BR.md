# Changelog

Formato: versões do mais recente para o mais antigo. Datas no formato AAAA-MM-DD.

## 0.9.0 — 2026-12-17

### Adicionado
- **Adaptação ao derrotar**: matar inimigos também ensina a roda, com famílias de inimigos compartilhando a mesma adaptação (slimes, zumbis, esqueletos e outras variações; chefes continuam individuais).
- Categorias novas: **Maldição**, **Sangramento**, **Corrosão** e **Empurrão**, com mais debuffs do jogo base nas categorias existentes.
- **Aceleração por repetição** e **bônus ofensivo** contra alvos já aprendidos.
- **Guia** e **FAQ** dentro do mod, nas páginas do menu.
- Painéis da HUD **arrastáveis com o dedo** e acima do inventário, esmaecendo com ele aberto.

### Alterado
- Ao completar uma adaptação, a fonte **não causa mais dano nenhum** (antes causava 1), e completar cura **520 de vida**.
- Adaptar ao afogamento concede **guelras infinitas**.
- **Espada do Extermínio**: dano base 21, crescimento de 20% por adaptação completa (teto +400%).
- **Evolução**: dano até +262% e defesa até +137. **Energia reversa** mais forte (cura até 355).
- **Sprites refeitos no padrão do jogo** (roda, espada, ícones de categoria, botões de toque e ícone do mod), tooltips em linhas curtas nos cinco idiomas e a **roda inclinada girando sobre a cabeça**, igual no anime.
- Descrição refeita nos cinco idiomas, com banner e tema de cores do mod.

### Removido
- Categorias **Impacto direto** e **Sufocamento** (esta temporariamente, para revisão).
- Item e código de teste internos, que não faziam parte do jogo normal.

## 0.12.0 — 2026-12-16

### Removido
- **Impacto direto**: a categoria foi removida (categoria, opção "ligar/desligar", redução configurável, ícone, textos e documentação). Progressos antigos dela deixam de ser usados.

### Alterado
- **Imortalidade ao completar**: ao completar uma adaptação, o golpe daquela fonte não pode mais matar nem tirar vida. O mod mantém ao menos 1 de vida durante o golpe e restaura o dano recebido logo em seguida. Vale para inimigos, projéteis, lava, afogamento e queda.
- **Texto "1"** removido: o texto azul que aparecia quando um golpe era anulado não aparece mais.
- **Posições padrão da HUD**: Adaptação X 10 / Y 80, Inimigos X 10 / Y 30, Energia X 130 / Y 50. Quem já salvou posições próprias mantém as suas.

### Corrigido
- Descrições, tooltips, FAQ, guia, documentação e comando `/mahoraga reset` não citam mais o Impacto direto.

## 0.11.1 — 2026-12-16

### Adicionado
- **Guia do jogador** : como começar, estágios da adaptação, pontos necessários por categoria, Energia Amaldiçoada, Espada do Extermínio, Evolução, HUD, dicas, configurações e comandos.

### Corrigido
- **FAQ** atualizada
- **Descrição pública**: inclui Energia Amaldiçoada, Empurrão e os comandos novos.

## 0.11.0 — 2026-12-16

### Alterado
- **Imunidade ao completar**: ao completar uma adaptação, o jogador fica imune ao dano daquela fonte. Antes, tomava 1 de dano. Vale para categorias, eventos ambientais e inimigos.
- **Afogamento**: ao completar a adaptação ao afogamento, o jogador recebe o buff **Guelras** de forma infinita (respiração debaixo d'água), então o dano de afogamento para.
- **Espada do Extermínio**: dano base de 28 para **21**; crescimento por adaptação completa de 12% para **20%**. O teto de +400% continua o mesmo.
- **Ajustes de balanceamento**:
  - Cura ao completar uma adaptação: 100 → **520**.
  - Evolução: fator de crescimento 1,04 → **1,05**; teto de dano 2,50 → **2,62** (+262%); teto de defesa 120 → **137**.
  - Energia reversa: cura base 48 → **80**; teto da cura 160 → **355**.
- **HUD**: o painel de completados mostra "Completo · imune" em vez de "Completo · 1 de dano".
- **Documentação** (pasta `Documentation`): arquivos reorganizados e atualizados para os valores do código, com índice em `README.md`.

### Removido (temporariamente)
- **Adaptação ao sufocamento** foi removida temporariamente para revisão e testes, porque ainda não conseguimos resolver o dano contínuo. Progressos já salvos dessa categoria deixam de ser usados.

### Corrigido
- Descrições e tooltips que citavam os valores antigos de dano (1 de dano), cura, dano base e crescimento da espada.

## 0.10.0 — 2026-12-15

### Adicionado
- **Adaptação ao empurrão (knockback)**: cada golpe com empurrão forte ensina a categoria *Empurrão*, vindo de qualquer fonte, inclusive de outros jogadores em PvP. Ao completar, o empurrão é anulado; antes disso, é reduzido conforme o progresso.
- **Debuff Fedor (Stinky)** agora conta como Veneno.
- **FAQ**: página de dúvidas frequentes sobre o mod.
- **Guia**: página de guia adicionada (ainda como "Em breve").

### Alterado
- Ao completar qualquer adaptação contra uma adversidade, o jogador recupera **100 de vida** automaticamente, antes 8.
- Limite de evolução aumentado: dano até +250% (antes +120%) e defesa até +120 (antes +55).


## 0.9.1

- Corrigidos erros de compilação no BunnyLoader (detecção de chefes, nomes de NPC e buffs de corrosão).

## 0.9.0 — 2026-12-15

### Adicionado
- **Adaptação ao derrotar**: matar um inimigo também ensina a roda. O progresso é gradual (cada abate vale 2 pontos; chefes valem 8), então é preciso derrotar vários da mesma família. Inimigos de estátua e critters não contam.
- **Famílias de inimigos**: variações compartilham uma adaptação (slime azul, verde, de gelo, de lava... = *Slimes*; também zumbis, esqueletos, olhos demoníacos, morcegos, vermes, mímicos, águas-vivas, piranhas, formigas-leão, abutres, aranhas, goblins, piratas e lihzahrds). Funciona também com NPCs de outros mods cujo nome interno siga esses padrões. Chefes continuam individuais.
- **Aceleração por repetição**: sofrer ou derrotar a mesma fonte várias vezes em 10 s rende pontos extras (+1 a cada 3 seguidas, até +2).
- **Adaptação ofensiva**: golpes contra alvos já aprendidos causam mais dano, proporcional ao progresso (até +25%, configurável).
- **Mais debuffs do Terraria**: Fogo agora inclui Fogo do Inferno, Queimadura e Amanhecer; Veneno inclui Peçonha; Gelo inclui Queimadura Gélida II e Congelado; Controle inclui Teia, Petrificado, Silêncio, Horrorizado e A Língua.
- Três categorias novas: **Maldição** (Inferno Amaldiçoado, Chama das Sombras, Maldito, Escuridão, Cegueira, Obstruído), **Sangramento** e **Corrosão** (Icor, Armadura Quebrada, Fraqueza, Armadura e Arma Murchas, Gosmento), com ícones e opção de ligar/desligar.
- Opções: *Adaptar ao derrotar*, *Agrupar variações* e *Bônus ofensivo (%)*.

### Alterado
- Pontos base de inimigos comuns: 12 → 16 (≈ 10 abates com a dificuldade padrão). Chefes: 24.
- O painel de inimigos mostra o nome da família.

### Compatibilidade
- Saves antigos continuam válidos: o progresso por tipo (`npc_<tipo>`) é lido junto com o da família, vale o maior.

## 0.8.0 — 2026-12-13

### Alterado
- **Menu de configurações reorganizado** em três abas: Jogabilidade, Visual e HUD.
- Valores que eram decimais (dificuldade, redução, evolução, velocidade, intensidade) agora são porcentagens inteiras, que o menu mostra limpas: `Dificuldade (%)`, `Redução de inimigos (%)` etc.
- Rótulos encurtados para não sobrepor o trilho dos sliders.
- Títulos de seção agrupados por assunto.
- Painéis de HUD separados: **adaptação** (efeitos), **inimigos** (alvo atual e contador) e **energia** (fixo na tela). Cada um tem visibilidade e posição próprias na aba HUD.
- O painel de energia mostra a quantia atual e máxima, o gasto ou a recuperação por segundo, o último ganho ou gasto e a recarga da energia reversa.

### Corrigido
- Valores decimais longos no menu (`0.46046448`).
- Títulos de seção que apareciam no meio das opções.
- Texto da barra de energia misturado ao painel de adaptação..

### Observação
- Como os campos de configuração mudaram de nome e tipo, as opções salvas voltam ao padrão na primeira vez.

## 0.7.1 — 2026-12-13

### Adicionado
- Botões flutuantes de toque para o celular: **Z** (reforço corporal) e **X** (energia reversa). Aparecem nos controles de toque do Bunny Loader, com os mesmos nomes das teclas.

## 0.7.0 — 2026-12-13

### Adicionado
- **Energia Amaldiçoada**: recurso próprio do jogador. Máximo de 100, +15 por adaptação completa (teto 400). Enche com o dano sofrido (60% do dano, até 40 por golpe) e regenera devagar.
- **Reforço corporal** (tecla Z ou `/mahoraga reforco`): toggle. Enquanto ativo, drena energia e aumenta dano (até +50%) e defesa (até +20). Exige a Roda equipada.
- **Energia reversa** (tecla X ou `/mahoraga reversa`): gasta 40 de energia para curar (48 de vida, +4% por adaptação completa, máx. 160). Recarga de 15 s e exaustão de 5 s, com recuperação de energia reduzida.
- Barra de Energia Amaldiçoada na HUD (roxo; ciano com reforço; cinza quando exausto).
- Comandos `/mahoraga reforco` e `/mahoraga reversa`, para usar no celular, onde as teclas podem não existir.
- Tradução das teclas, dos avisos e dos comandos nos cinco idiomas!

### Alterado
- Descrição da Roda da Adaptação menciona a energia amaldiçoada e os comandos novos.

### Corrigido
- Mensagem de log do sistema atualizada para a versão atual.

## 0.6.2 — 2026-12-12

### Adicionado
- Adaptação ao **sufocamento** : cada exposição ao debuff Sufocamento acumula progresso. Ao completar: 1 de dano e imunidade ao debuff.

### Alterado
- Nomes de queda, afogamento, lava, sufocamento e projéteis agora vêm das traduções (antes, o jogo mostrava português em qualquer idioma).
- Textos da HUD e do chat ("Adaptando X%", "Completo · 1 de dano", "Projétil") traduzidos.
- Descrição da Roda da Adaptação inclui o sufocamento.
- Resumo do mod e descrição pública reescritos.

### Removido
- Função de ajuste de dano pós-golpe que não fazia nada.

### Corrigido
- Mensagem de log do sistema mostrava a versão antiga.

## 0.6.1 — 2026-12-12

### Corrigido
- Erro de compilação na entrega automática de itens: o namespace `Mahoraga.Content` conflitava com a classe `Mahoraga`. Agora a importação usa `using`.

## 0.6.0 — 2026-12-12

### Adicionado
- Entrega automática: ao entrar num mundo, o jogador recebe a Roda da Adaptação e a Espada do Extermínio se não tiver nenhuma das duas.
- Idiomas: espanhol (es-ES), russo (ru-RU) e chinês simplificado (zh-Hans).

### Alterado
- Descrições detalhadas da roda e da espada.

## 0.5.2 — 2026-12-12

### Alterado
- Dano base da Espada do Extermínio: 46 → 28.
- Cortes de luz crescem com a evolução, acima de 3 adaptações: 1 corte a mais a cada 4 adaptações (máx. 4), 4% maior por adaptação (máx. 2x), 3% mais rápido por adaptação (máx. 1,8x).
- Novas artes PNG da espada e da roda.

## 0.5.1 — 2026-12-12

### Corrigido
- Erro de compilação: faltava `using Microsoft.Xna.Framework.Graphics` no projétil da espada.

## 0.5.0 — 2026-12-12

### Adicionado
- Espada do Extermínio: dano base 46, +12% por adaptação completa (teto +400%).
- A partir de 3 adaptações completas, cada golpe libera uma onda de luz que atravessa até 3 inimigos.
- Receita: Roda da Adaptação + 12 Barras de Hellstone + 6 Barras de Ouro, na bigorna de mithril.

## 0.4.5 — 2026-12-12

### Alterado
- Clique, badalo e subida da roda substituídos.

## 0.4.4 — 2026-12-12

### Alterado
- Sons da roda refeitos com síntese própria: clique de engrenagem, badalo de bronze, subida com sino na conclusão e pulso grave.
- Nenhum código alterado.

## 0.4.3 — 2026-12-11

### Adicionado
- Sons: clique ao expor, badalo ao avançar de estágio, florescimento ao completar, pulso ao resistir.
- Animação: pulso de escala, giro mais vivo, partículas douradas.
- Configuração visual para ligar/desligar os sons da roda.

## 0.4.2

### Alterado
- Evolução: escala padrão 1,0; crescimento 1,04ⁿ; teto +120% de dano e +55 de defesa.
- Textos do menu de configuração em pt-BR e en-US.

## 0.4.1

### Alterado
- Rebalanceamento: adaptação e evolução mais lentas no começo.
- NPC/projétil: 12 golpes base. Eventos: 16 exposições base.
- Redução máxima em progresso: 50%. Completo continua em 1 de dano.
- Evolução: crescimento 1,035ⁿ; teto +40% de dano e +18 de defesa.
- Cura ao completar: 8 de vida.

## 0.4.0

### Adicionado
- Projéteis: adaptação por tipo de projétil.
- Eventos: queda, lava e afogamento, cada um com progresso próprio.
- Evolução: aumento exponencial e percentual de dano e defesa a cada adaptação completa.
- Regeneração leve de vida ao completar uma adaptação.

## 0.3.3

### Alterado
- Adaptação completa a um tipo de inimigo: dano fixo em 1.
- HUD: nome do inimigo ou categoria, barra mais clara, contador de adaptações.
- Feedback de combate: mostra "1" quando o golpe é anulado.

## 0.3.2

### Alterado
- Cerca de 5 golpes do mesmo inimigo completam a adaptação a ele.
- Textos "Adaptando X%" e "Resistido".
- Debuff completo: imunidade e remoção imediata do debuff ativo.

## 0.3.1

### Adicionado
- Adaptação progressiva e percentual: a resistência cresce de 0% a 100%.
- Adaptação individual por inimigo (`npc_<tipo>`).
- Configuração de redução máxima contra inimigo específico.

## 0.3.0

### Adicionado
- Sistema de adaptação com seis categorias: fogo, veneno, gelo, choque, efeitos de controle e impacto direto.
- HUD compacta, ícones de adaptação completa e comandos `/mahoraga status` e `/mahoraga reset`.
- Configurações de jogabilidade e visual.

## 0.2.0

### Adicionado
- Roda da Adaptação (acessório) que aprende com o fogo.

## 0.1.0

### Adicionado
- Projeto base: manifesto, classe principal e sistema de log.