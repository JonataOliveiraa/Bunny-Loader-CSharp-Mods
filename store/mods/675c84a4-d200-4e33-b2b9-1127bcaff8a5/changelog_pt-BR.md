## Changelog

Formato: versões do mais recente para o mais antigo. Datas no formato AAAA-MM-DD.

## 1.9.2 — 2027-01-02

### Corrigido

- A redução de dano de queda, lava e afogamento não se soma mais à redução do inimigo ou projétil que te atinge no mesmo instante (por exemplo, ser atingido por um inimigo durante a queda).
- A limpeza de debuffs da Energia Reversa não remove mais efeitos utilitários ou auto-impostos (Vela d'Água, Vela das Sombras, Embriagado, Shimmer e semelhantes); usa a mesma lista de exclusão da adaptação automática.
- As texturas estáticas do Corte Dimensional e da HUD são liberadas ao descarregar e pedidas de novo ao recarregar o mod.
- O cache de buffs não suportados é limpo ao descarregar.
- Uma lista corrompida de memória adaptativa ou de adaptações dinâmicas no arquivo do personagem agora é ignorada com aviso no log, em vez de impedir o personagem de carregar.

### Melhorado

- A família do inimigo é guardada em cache por tipo de NPC (limpa ao descarregar), evitando trabalho repetido a cada golpe.

### Removido

Changelog em inglês, e o banner do mod foram removidos para correção, podem ser adicionados nas atualizações futuras.

## 1.9.0 — 

### Adicionado

- **Opções de acessibilidade** (aba Visual): *Roda reativa* liga ou desliga as reações da roda a novas ameaças, golpes em chefes e conclusões; *Efeitos reduzidos* reduz o brilho e as faíscas.
- Traduções das novas opções nos cinco idiomas.

## 1.8.0 — 

### Adicionado

- **Estágios visuais da Roda**: quatro níveis visuais conforme as adaptações completas (5, 15 e 30). Estágios maiores deixam o brilho mais forte; são apenas visuais e não dão bônus de combate.
- **Histórico de ameaças**: o comando `/mahoraga historico` lista as ameaças reconhecidas, agrupadas em NPCs, projéteis, ambiente, debuffs e outros, com progresso e resistência. Mostra no máximo 20 linhas.

## 1.7.0 — 2027-01-01 Feliz Ano Novo! 🎉

### Melhorado

- Som da espada: o som de corte toca no máximo uma vez por tick, para o ataque carregado e o golpe normal não tocarem juntos.
- Onda: o nível mais brilhante ficou um pouco menos luminoso (potência de luz 1,7 → 1,4, opacidade do brilho 0,85 → 0,75), para não ofuscar o cenário.
- Corte Dimensional: o tom azul frio foi trocado por branco-prateado, mais próximo do visual pretendido
