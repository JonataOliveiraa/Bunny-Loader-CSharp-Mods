## 0.11.0

- Arrastar a janela: segure a barra "Item Search" e arraste. A posição fica guardada até fechar o jogo (também ao mudar escala/tamanho) e nunca sai da tela. Opção "Arrastar a janela" liga/desliga.
- Configuração em números inteiros (%), sem as casas decimais longas: Escala 50 a 150, Largura e Altura 30 a 100.
- A janela não é mais centralizada na vertical: começa no alto, no meio da tela.

## 0.10.1

- A janela fica centralizada na vertical também, qualquer que seja a altura configurada.

## 0.10.0

- Configuração no menu de mods: Escala (0,5 a 1,5: texto, ícones e espaçamento), Largura e Altura (0,3 a 1,0 da tela). Muda na hora, sem reiniciar, mantendo a pesquisa.
- A coluna de filtros não tem mais barra de rolagem (a do jogo tem largura fixa e ficava grande e fora do lugar): rola arrastando o dedo ou com a roda do mouse; um arrasto não liga/desliga filtro.
- Histórico: com nenhum item selecionado, o painel da direita mostra os últimos itens clicados (com botão Limpar). Tocar de novo no item selecionado tira a seleção e volta ao histórico.
- As dicas (digite um nome, N resultados, nada encontrado) ficam no topo da lista da esquerda.

## 0.9.2

- Filtros viraram ícones pequenos (38 px) numa coluna estreita, com o nome ao passar o mouse/dedo: Terraria (cabeça do Guia), cada mod ativo com o icon.png padrão do mod (ou o primeiro item dele, se não tiver), Dano (espada), Blocos (terra) e Materiais (barra de ferro).
- A janela voltou a ser mais estreita (60% da tela, mínimo 580 px).

## 0.9.1

- Shimmer: a conversão 1 para 1 que gera o item aparece como receita ([Shimmer] + item de origem = item), logo abaixo das receitas, com aviso quando ainda está bloqueada neste mundo.
- Removida a desmontagem no shimmer (item -> ingredientes): só aparecem conversões 1 para 1.

## 0.9.0

- Filtros na coluna da esquerda: Terraria, um botão por mod ativo, Dano, Blocos e Materiais. Os botões só mudam de tonalidade (claro = ligado, escuro = desligado).
- Com a pesquisa vazia e filtros ativos, lista todos os itens que passam nos filtros.
- Histórico dos últimos 30 itens abertos, mostrado quando a pesquisa está vazia, com botão para limpar.
- O nome do mod de cada resultado vem do índice montado uma vez, sem reflexão por item.
- Removido o botão flutuante arrastável e o comando /search button; fica só o botão de toque.

## 0.8.0

- Botão de toque do Bunny Loader (igual ao do Boss Checklist) para abrir/fechar a pesquisa, com ícone próprio e nome em inglês, português e espanhol.
- Lojas: o preço que o NPC cobra aparece em todos os itens. O preço customizado da loja só é usado quando é maior que zero, e quando não há preço no item da loja usa o valor do item. Itens do Taberneiro mostram o preço em Medalhas do Defensor.
- Shimmer: a tabela de transformações agora é lida no Bunny Loader (lá ela é uma propriedade GameArray, não um campo int[], então antes ficava "n/a"). A seção mostra de onde o item vem, no que ele se transforma e a desmontagem (ingredientes devolvidos), calculada só quando o item é aberto.
