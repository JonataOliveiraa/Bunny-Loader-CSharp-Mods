# Mejoras para móviles · BetterMobileTerraria

Añade a Terraria para móviles la interfaz de PC, una distribución personalizable y el Workshop. Los ajustes de puntería, recogida de objetos y reforja también funcionan con la interfaz original.

## Mejoras para móviles

![Ajustes para móviles](intro/mobile.png)

- La puntería inteligente calcula dónde apuntar según el movimiento del enemigo y la trayectoria del proyectil. También se puede fijar el objetivo con el ratón o desactivar la puntería automática.
- Con el bloqueo del cursor, los ataques y la teletransportación siguen la posición del cursor incluso por debajo del zoom mínimo original (0.58×). Se activa por separado para el Cénit, el Primer Fractal, la Vara de la Discordia y la Vara de la Armonía.
- La lista de excepciones de la piedra que impide recoger objetos permite buscar y filtrar por categoría. Por defecto, a las excepciones originales se suman las monedas de cobre, plata, oro y platino.
- Se puede ajustar el tiempo entre reforjas y elegir qué modificadores se consideran óptimos, sin alterar la probabilidad de obtenerlos.
- La opacidad de los proyectiles aliados es ajustable. El límite de partículas puede fijarse a mano o dejarse en automático.

Algunos accesorios de utilidad conservan su efecto en las ranuras sociales. Cada uno tiene su propio interruptor.

![Efectos de los accesorios en ranuras sociales](intro/vanity.png)

## Distribución de la interfaz

En «Vídeo → Estilo de interfaz» se puede elegir entre el estilo de PC y la interfaz personalizada. Al desactivar ambos se recupera la distribución original.

La interfaz personalizada permite editar por separado la pantalla de juego y el inventario, incluidas las barras de vida y maná, el minimapa, la barra de acceso rápido, las ranuras, las pestañas y los botones habituales. En el editor, toca un control para usarlo o mantenlo pulsado para arrastrarlo. Si hay varios superpuestos, toca repetidamente para alternar entre ellos.

### Estilo de PC

- El menú principal, la creación de personajes, la selección de personajes y mundos, el multijugador, las pantallas de carga y los logros adoptan la distribución de PC.
- Se muestran los números de la barra de acceso rápido, las barras de vida y maná, el progreso de los eventos y la vida del jefe centrada en la parte inferior. El chat puede ir a la izquierda o a la derecha.
- El inventario permite apilar rápidamente, agrupar objetos similares, ordenar, dividir pilas, marcar favoritos y renombrar cofres. Conserva el bestiario, los gestos, la lista de jugadores y los controles de construcción.
- La pestaña de equipo permite alternar entre tres conjuntos y gestionar accesorios, objetos sociales, tintes, mascotas, monturas y viviendas de los NPC. Incluye opciones para desequipar rápidamente, marcar equipo como favorito y mostrar u ocultar accesorios.
- El panel de fabricación tiene una vista clásica y otra ampliada con filtros por categoría y nombre. También hay un interruptor para los cofres cercanos y un panel para recoger estandartes.
- Se adaptan los diálogos de los NPC, las tiendas, la consulta de recetas del Guía, la reforja, la peluquería, los maniquíes y las cómodas. Las tiendas permiten comprar y vender de forma continua o vender pilas enteras. El clic derecho con el Gran Diseño abre el menú de cableado.
- El menú del modo Viaje incluye investigación, duplicación, tiempo, clima, poderes personales, propagación y dificultad. La lista de duplicación tiene categorías y buscador. En solitario se puede investigar todo con un botón.

## Vídeo, mapa y cámara

![Opciones de vídeo](intro/video.png)

- Hay cuatro modos de iluminación: color, blanco, retro y psicodélico. La opacidad de los controles se ajusta en conjunto o por separado; los iconos de la interfaz tienen su propio ajuste.
- El zoom mínimo se configura en el menú principal entre 0.10× y 2.00×. Los valores muy bajos aumentan considerablemente la carga del dispositivo.
- Se puede alternar entre minimapa, mapa superpuesto y mapa a pantalla completa, cambiar el marco y ajustar el zoom y la opacidad del fondo. Toca los iconos de los accesorios informativos junto al minimapa para mostrar u ocultar sus datos.
- La cámara se abre desde el inventario de PC o con F4. En la vista normal oculta la interfaz temporalmente para hacer una captura con el sistema. En la vista de mapa exporta las zonas exploradas a PNG.

## Botones y cursor

En «Controles del juego → Editar» se puede añadir un botón de combinación y asignarle una secuencia de teclas, incluso repetidas. Con la pausa entre acciones, cada acción espera a que termine la anterior. Los ajustes de teclado, ratón y mando incluyen asignaciones para los mods.

El tamaño y la opacidad del cursor del ratón son ajustables. La regla y la cuadrícula láser siguen el cursor al medir. La interacción inteligente admite las funciones del clic derecho de los objetos originales y de algunos mods.

## Guardado y multijugador

«Guardar partida» aparece al final del menú de pausa solo en solitario y para el anfitrión. Guarda el mundo y el personaje actuales sin salir de la partida.

En multijugador, «Ver inventario» permite seleccionar a un jugador por su nombre y consultar su inventario, sus tres conjuntos de equipo, sus accesorios y sus mejoras permanentes. En partidas compatibles, cada consulta también sincroniza automáticamente los cuatro almacenes personales, la vida y el maná, sin tener que activar el uso compartido.

Desde la lista de jugadores se puede cambiar de equipo y activar o desactivar el JcJ. Arrastrar un objeto al chat inserta un enlace con la cantidad. Los borradores se conservan mientras sigas en el mismo mundo. `/help` indica de qué mod procede cada comando.

## Idiomas del juego original

El menú de idiomas del juego muestra todos los idiomas disponibles en Terraria sin mods. No hace falta instalar paquetes de idioma adicionales.

![Selección de idioma de Terraria](intro/languages.png)

## Steam Workshop

- Busca y descarga mundos y paquetes de recursos por palabra clave o ID de publicación con el teclado del sistema o el integrado. Al importar un mundo se conserva el original. No se garantiza la compatibilidad con mundos de versiones posteriores.
- Los paquetes de recursos se pueden activar, desactivar, ordenar y eliminar. Los recursos compatibles se aplican directamente en el juego. Se admiten texturas, interfaces, fuentes, idiomas, música y efectos de sonido. Los paquetes de idioma admiten iconos de objetos, cantidades, texto en color y alias de búsqueda.
- El gestor de mods muestra descripciones con imágenes, autores, licencias e historial de cambios. Los mods se activan o desactivan al reiniciar BunnyLoader.

## Otros cambios

- El equipo y las mejoras pueden elevar el maná máximo por encima de 400. En los estilos clásico y elaborado, las estrellas de maná siguen en una sola columna al superar los 200 puntos.
- Abrir el inventario ya no interrumpe el efecto de la pelota antiestrés si la partida no está en pausa.
- La pantalla de logros incluye una opción para restablecer el progreso. Se borra tras una segunda confirmación.
