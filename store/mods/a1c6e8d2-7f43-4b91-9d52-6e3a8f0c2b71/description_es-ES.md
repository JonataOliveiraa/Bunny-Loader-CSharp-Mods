# Weapon Level

## Sobre el mod

Weapon Level añade progresión individual a las armas. Cada arma gana experiencia al participar en la derrota de NPC hostiles y sube de nivel, mejorando sus atributos de combate.

La progresión se registra por separado para cada ID de arma en cada mundo. Esto significa que la misma arma puede tener niveles y cantidades de experiencia distintos en otro mundo. El progreso de las armas se guarda junto con tu personaje.

En multijugador, cada jugador tiene sus propios niveles, experiencia y gemas. Cada jugador que daña a un enemigo gana experiencia para el arma que sostiene. Todos deben usar la misma versión del mod.

Las armas de invocación (Summon) y los centinelas (Sentry) también pueden evolucionar como equipo de apoyo: cuando un jugador implicado en la derrota de un NPC tiene armas Summon o Sentry en el inventario, estas también reciben la experiencia de esa eliminación. La cantidad recibida aparece en un texto flotante cian.

## Atributos ganados por nivel

Los bonos comienzan a partir del Nivel 2. Cada arma recibe:

- **+1 de daño fijo** por nivel conseguido
- **+1% de daño total** por nivel conseguido
- **+1% de probabilidad de golpe crítico** cada **2 niveles**
- **+1% de velocidad de uso** por nivel conseguido, hasta un multiplicador máximo de **2x** la velocidad de uso original del arma
- **+0,02 de escala del arma** por nivel conseguido, hasta un bono máximo de **+1,0** (solo armas cuerpo a cuerpo)
- **-1% de coste de maná** por nivel, hasta una reducción máxima de **-75%** (armas que usan maná)
- **+1 proyectil extra** cada **10 niveles** (armas que disparan proyectiles)

### Proyectiles extra

Cada 10 niveles, un arma que dispara proyectiles lanza un proyectil adicional en cada uso. Cada proyectil extra:

- inflige el **10% del daño del arma** (mínimo 1)
- aparece con una ligera variación aleatoria de posición
- golpea a cada enemigo una sola vez

Los proyectiles extra no se aplican a armas sin proyectil, ni a armas de invocación (Summon), centinelas (Sentry), canalizadas o que invocan mediante un efecto. El tooltip solo muestra la línea de proyectil extra en las armas que pueden dispararlos.

### Tooltip

El tooltip del arma muestra el nivel y la EXP, el daño resultante, la probabilidad de crítico, el coste de maná y la velocidad de uso, con la cantidad ganada en cian. La escala se aplica a las armas cuerpo a cuerpo, pero no se muestra en el tooltip.

## Experiencia

### Experiencia necesaria para el siguiente nivel

La experiencia necesaria se calcula según el nivel actual del arma:

`EXP = 100 + (25 * nivel * nivel)`

Ejemplos:
- Nivel 1 → 125 EXP
- Nivel 2 → 200 EXP
- Nivel 3 → 325 EXP
- Nivel 4 → 500 EXP
- Nivel 5 → 725 EXP
- Nivel 6 → 1.000 EXP

Cualquier experiencia sobrante se conserva cuando el arma sube de nivel.

### Experiencia obtenida al derrotar a un NPC

La experiencia solo se concede cuando muere un NPC hostil. La recompensa base es:

`EXP base = (25% de la vida máxima del NPC) + (50% del daño del NPC) + (100% de la defensa del NPC)`

Cada NPC derrotado aplica una variación aleatoria única de entre **-5% y +5%** sobre la recompensa base:

`EXP final = EXP base * multiplicador aleatorio (0,95 a 1,05)`

La misma recompensa final se concede a cada arma registrada como responsable de dañar a ese NPC. Las armas Summon y Sentry elegibles que estén en el inventario de los jugadores implicados también reciben la recompensa como armas de apoyo.

## Pociones de experiencia

El Comerciante vende la **Poción de EXP de Arma (5%)**, disponible normalmente, y la **Poción Mayor de EXP de Arma (10%)**, disponible solo en el Hardmode. Cada poción aumenta la experiencia recibida por las armas durante **4 minutos**. Si ambos efectos están activos, solo se aplica el bono mayor del 10%; los bonos no se acumulan.
