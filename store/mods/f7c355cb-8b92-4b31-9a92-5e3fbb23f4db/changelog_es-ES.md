# Registro de cambios

## 1.3.9 - 2026-12-27

- Corregido el intercambio de Genoshi que daba el objeto equivocado (por ejemplo una Llave sombría convertida en madera)
- Corregidas las espadas de Menace clavadas en el suelo invisibles: ahora se dibujan en la capa normal de proyectiles
- Optimización de rendimiento sin cambiar el comportamiento: eliminados escaneos que corrían cada tick sin que pasara nada (parado en la ciudad, el mod hacía miles de consultas inútiles al juego por tick)
- Peleas de jefe más ligeras: los proyectiles de jefe ya no escanean los 255 espacios de jugador cada tick, y la búsqueda de objetivo prueba la distancia antes de las comprobaciones caras
- Minions, centinelas y mascotas buscan objetivo nuevo cada pocos ticks en vez de cada tick (la adquisición puede tardar hasta ~0,1s); el polvo y las partículas fuera de pantalla ya no se procesan
- Los encuentros cinematográficos y las comprobaciones de mundo corren en intervalos en vez de cada tick (pueden tardar hasta 0,5s)
- Interfaz más ligera por frame y cachés de tipos/texturas en los caminos calientes
- Color del rayo Dragon de Seth corregido: el haz estaba lavado a blanco con franjas arcoíris y con más del doble del ancho de PC; ahora se dibuja con la textura de llamas del propio rayo teñida por el color de llama de Seth, en la escala original de PC. La misma corrección cubre el pilar Lunarflare, el rastro del Hummer y la transformación Skull
- Colores de rastro corregidos en la polilla del Gravekeeper, Void Bolt, Paraffin Flaming Bolt, Constellation Bolt y Baseball: ahora dibujan con su propia textura en vez del rastro dibujado antes. La cadena del Vinemonger y la llama de la mascota Master Paraffin ahora usan su recorte de frame en vez de comprimir la hoja de frames entera
- El sprite de la espada pesada ya no desaparece al golpear un enemigo, maniquí o jefe: la hoja ahora permanece visible durante la congelación de impacto, como en PC

## 1.3.7 - 2026-12-24

- Los pósteres de fotografía ahora muestran su foto: en el icono del inventario, la barra rápida y el álbum, en el objeto en el suelo y en el póster colocado en la pared
- Nombre del póster de fotografía corregido: ya no muestra la clave cruda de localización; cada póster ahora muestra "Póster: <NPC>" en tu idioma (el mismo formato se corrigió en algunos nombres de buffs y proyectiles, y se añadieron tres nombres de proyectiles de Seth que faltaban)
- Aviso gigante en la parte superior de la descripción del mod: los bugs y cualquier otra cosa deben reportarse en el servidor de Bunny Loader en Discord, a Mantovani

## 1.3.6 - 2026-12-13

- Nuevo botón táctil 'Furia del Vampiro': aparece con el vampiro del Báculo Escarlata invocado y desata su furia (el combo antiguo de Mayús + doble toque abajo sigue funcionando)
- Las habilidades de los conjuntos de armadura y el ataque de ejecución de La Hummer ahora indican el botón 'Habilidad de armadura' en sus descripciones; el botón también aparece montado en La Hummer con su mejora
- Sobres, cajas y bolsas del tesoro ahora dicen que toques 'Usar' en el inventario para abrir, en vez de clic derecho
- Corregido el Sobre de mazmorra que no se abría: vuelve a mostrar la opción de abrir y se abre con una llave dorada (sin llave, no se consume nada ni se da recompensa)
- Las descripciones de los objetos ahora indican el botón de ataque secundario en vez de clic derecho
- Corregida la centinela Grieta Cuántica de la Smart Stick que no causaba daño (al relámpago en cadena le faltaba la marca friendly; el relámpago del látigo Sparky tenía el mismo problema y se corrigió también)
- Corregido el spam de excepciones al dibujar armaduras cuando un valor de ranura de equipamiento caía fuera del rango válido (reportado con la JellySlimeplate; la misma protección se añadió al dibujo de la Crab Breastplate, la mascota Froglet y el Phantom Hat)
- Corregido el planeo de las armas heavy melee al caer con el analógico en diagonal hacia abajo (eliminado el freno de caída durante los balanceos)
- La reforja de armadura de Vulcano ahora usa la interfaz del Pulidor de armaduras: las piezas equipadas aparecen y se seleccionan tocando, con el coste en monedas mostrado antes de reforjar

## 1.3.5 - 2026-12-11

- Corregido un cierre al golpear con el Tomo del Monolito tras sesiones largas (un objeto en caché obsoleto podía anular la consulta del enfriamiento del escudo); revisados los enfriamientos de Zweihander, Chikage, Gran Gaboonga y Tijeras Excéntricas, que ya usan un objeto vivo/nuevo

## 1.3.4 - 2026-12-10

- Corregido el Caos Astral que no disparaba (la carga nunca aparecía porque la animación de uso era demasiado corta para que se disparara el tiro)

## 1.3.3 - 2026-12-10

- Se han corregido los cofres del Barco Encallado y los cofres bloqueados de Basalto: los 3 cofres Gélidos del barco ahora se abren sin llave, cada uno con un objeto principal diferente (Guante Helado, Báculo de Explosión Estelar, Klobbe), y los 7 cofres bloqueados se abren con llave — exactamente 1 cofre del Campeón (Memento Vivere, Historia Épica de Seth, Alas de Seth, Caja de Música Antigua de Basalto) y 6 cofres Tectónicos con armas y accesorios diferentes. El botín sigue siendo el correcto tras recargar el mundo
- El Barco Encallado ahora aparece enterrado dentro del bioma de hielo subterráneo, con nieve y hielo a su alrededor
- Las estrellas doradas del Exceso de maná ahora se muestran correctamente, con el mismo tamaño que las estrellas azules
- Los iconos de habilidades (llama de Solsticio, barra de Vínculo Etéreo y efectos de los súbditos) ahora permanecen anclados al jugador con cualquier zoom
- Se ha corregido el teletransporte del Espejo de Retorno, el Espejo de Unidad y el Teléfono Espacial
- Se ha corregido que la interfaz del Caldero de pociones se abriera sola durante el combate cerca de él — ahora solo se abre cuando lo tocas
- Se han corregido los enfriamientos de los objetos que se quedaban atascados
- Se ha corregido que el minijefe Breathtaker no apareciera (la cerilla ahora cae correctamente)
- Varias correcciones para igualar la versión de PC del mod
- Corregido el Caos Astral que no disparaba (solo se veía la animación de levantar el libro)
- Corregido el Globo Celestial que no ocultaba la transformación de hombre lobo/tritón al cerrar el ojo
- Corregidas las notificaciones de desbloqueo de foto, que aparecían como claves sin traducir en lugar de texto

## 1.3.2 - 2026-12-07

- Se ha corregido el fallo por desbordamiento de pila al equipar el Fragmento de Piedra Brillante o el Cráneo Atractivo de noche e invocar un súbdito o un centinela
- La interfaz del Pulidor de armaduras se ha rehecho con el estilo nativo de Terraria — ahora funciona con todas las armaduras vanilla y de mods, muestra el prefijo y el efecto de cada pieza, y solo consume un kit al pulir
- Se ha corregido hablar con Spirit tras derrotar a su jefe
- Se ha corregido la Lazurita (mena, lingote y ladrillo) y otros objetos colocables que no se apilaban
- Pequeñas mejoras de rendimiento

## 1.3.0 - 2026-12-05 - 1.3: varias correcciones y mejoras generales

- Correcciones de armadura (media y baja de la auditoría) y gores faltantes corregidos.
- Corazón Vudú corregido: el efecto del primer golpe ya no se queda atascado en pantalla, y los proyectiles invisibles ya no permanecen y lastran los FPS — el daño doble sigue funcionando.
- Grupos de recetas corregidos (las recetas de la Túnica del Observador de Estrellas y del Gancho del Cazador vuelven a funcionar).
- Pulidor de armaduras en inglés para jugadores internacionales.
- Las descripciones largas de una sola línea ahora se dividen en líneas.
- Varias correcciones y mejoras generales en el port.
