# FAQ - Dúvidas frequentes

## 1. O que esse mod faz?
Ele adiciona um sistema de adaptação inspirado no Mahoraga, de Jujutsu Kaisen. Quanto mais você sofre um tipo de dano (ou derrota um tipo de inimigo), mais a Roda da Adaptação aprende. Quando a adaptação se completa, aquela fonte não te machuca mais (você fica imune a ela) e você recupera 520 de vida.

## 2. Como eu pego a Roda e a Espada?
- **Roda da Adaptação**: bigorna → 12 Barras de Ouro + 8 Obsidiana.
- **Espada do Extermínio**: bigorna de mithril → Roda da Adaptação + 12 Barras de Hellstone + 6 Barras de Ouro.

Ao entrar em um mundo, o mod também entrega os dois itens se você não tiver nenhum deles.

## 3. A Roda não está aprendendo nada. O que houve?
A Roda só aprende, protege e gera energia enquanto está **equipada em um slot de acessório**. Fora dele, o progresso já ganho fica guardado, mas nada novo é aprendido.

## 4. A que a Roda consegue se adaptar?
- **Debuffs**: Fogo, Veneno (inclui Fedor), Gelo, Choque, Controle, Maldição, Sangramento e Corrosão.
- **Empurrão** (knockback), inclusive de aliados e outros jogadores.
- **Eventos ambientais**: queda, afogamento e lava.
- **Inimigos** (por família ou individualmente) e **projéteis**.

## 5. Como funciona a progressão da adaptação?
Você ganha pontos ao:
- Ser atingido por um inimigo ou projétil: +1
- Derrotar um inimigo comum: +2
- Derrotar um chefe: +8
- Repetir a mesma fonte várias vezes em até 10 segundos: bônus de até +2 por evento

Debuffs e eventos ambientais rendem pontos enquanto você está sob o efeito. Enquanto aprende, o dano daquela fonte vai diminuindo (até 50% para inimigos e projéteis). Ao completar, você fica imune àquela fonte e recupera 520 de vida.

Os pontos necessários dependem da dificuldade (padrão: 125%). Exemplo: uma família de inimigos pede 20 pontos, ou seja, cerca de 10 abates.

## 6. O que são as “famílias” de inimigos?
Variações do mesmo tipo compartilham a mesma adaptação. Exemplo: todos os slimes (azul, verde, de gelo, de lava…) contam como Slimes.

Chefes são sempre individuais. Inimigos de outros mods também podem entrar em famílias se o nome interno seguir o padrão.

## 7. O que é a Energia Amaldiçoada?
É um recurso do mod inspirado na obra de Jujutsu Kaisen:
- Enche quando você toma dano (60% do dano recebido, até 40 por golpe) e também regenera aos poucos.
- Máximo base 100, +15 por adaptação completa, até 400.
- Serve para duas habilidades:
  - **Reforço Corporal (Z)**: aumenta dano e defesa enquanto estiver ativo.
  - **Energia Reversa (X)**: gasta 40 de energia para curar.

## 8. Qual o dano máximo da Espada do Extermínio?
- Base: 21.
- Crescimento próprio da espada: +20% por adaptação completa, até ×5 (105 de dano, com 20 adaptações).
- Com a Evolução no máximo (+262%, com 27 adaptações): cerca de 380.
- Com o Reforço Corporal no máximo (+50%): cerca de 570.

Valores aproximados, sem contar buffs, acessórios e críticos. A partir de 3 adaptações completas a espada também solta cortes de luz.

## 9. Quais são os comandos?
- `/mahoraga status`: mostra o progresso de todas as categorias.
- `/mahoraga reset all` ou `/mahoraga reset <categoria>`: reinicia o progresso. Categorias: fire, poison, frost, shock, control, curse, bleed, corrosion, knockback.
- `/mahoraga reforco`: liga ou desliga o Reforço Corporal.
- `/mahoraga reversa`: usa a Energia Reversa.

Os dois últimos servem para quem joga no celular, onde as teclas Z e X podem não existir.

## 10. O progresso salva?
Sim. O progresso fica no personagem e não some se você tirar a Roda. Nas configurações de Jogabilidade dá para desligar o salvamento (**Salvar adaptações**) ou apagar tudo ao morrer (**Reiniciar ao morrer**).

## 11. Funciona em multiplayer?
Ainda não. No momento só o jogador local aprende. A sincronização para multiplayer ainda não foi implementada.

## 12. Como vejo o meu progresso?
Pela HUD (painéis de adaptação, inimigos e energia) ou pelo comando `/mahoraga status`. Os painéis podem ser movidos ou desligados na aba HUD das configurações.

## 13. A IA foi usada no desenvolvimento?
Sim, de forma pontual.
A IA foi usada como ferramenta de apoio no desenvolvimento de algumas mecânicas deste mod. Ela ajudou em partes pontuais do processo, mas não define nem representa o projeto como um todo. O conceito, a estrutura e a identidade do mod continuam sendo trabalho humano.

## 14. Por que aparece o erro “tipo do manifesto deve ser mod, texture ou font”?
Isso acontece quando se tenta abrir o pacote .bl diretamente no BL Editor de forma incorreta. O arquivo precisa ser importado como pacote de mod (não como projeto de fonte solto).
