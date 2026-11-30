# Soundboard

A draggable button in the world opens a soundboard of **your own sounds**.
The mod ships with **no sounds**: you bring them.

## How to use

1. Unzip your sounds (OGG, MP3, WAV, M4A, AAC or FLAC).
2. Put the files in `Android/data/com.bunnyloader/Soundboard/`
   (the mod creates this folder the first time you enter a world; subfolders are fine).
3. Enter a world, tap the speaker button, then tap **Import**.
4. Tap any sound to play it.

## Bundling sounds inside the mod

Put files in `content/Assets/Sounds/` (subfolders are fine), zip the mod again and import it.
They show up on the board right away, with no Import step.

## The button

- **Drag** it anywhere; the position is saved.
- **Tap** it to open or close the board.

## The board

- **Import** copies new files from the folder into the board's library.
- **Stop** stops the music (short sounds end on their own).
- **Clear** empties the library (tap twice). Your original files are not touched.
- **- / +** change the soundboard volume, from 0% to 200% (sounds only). Above 100% a second copy plays on top, which can distort loud sounds. The game's own sound effects volume applies too.
- Tabs: **Mine** (sounds on this device) and **World** (sounds saved in the world).

## Music

Any sound **longer than 10 seconds** plays as music (OGG, MP3 or WAV only): the game's music switches to it and it loops until you tap it again. Only one music plays at a time, and **Stop** or leaving the world stops it. Music volume is the game's music volume (the soundboard volume does not apply).

## Multiplayer

- In **Mine**, tap **Up** next to a sound to save it in the world (online: up to 10 s and 2 MB per sound; 24 MB and 80 sounds per world).
- In **World**, tap a sound to play it **for everyone**. Players download the sounds when they join; a sound shows `...` until it arrives.
- Sounds are stored in the world file, so they come back every time the host opens that world. Only the host can remove them (the red X).
- **Single player has no length limit** (up to 8 MB per sound): long sounds and music can be saved in the world too. When that world is hosted, they stay in the world but are marked `(solo)` and only play in single player.
- Everyone needs the same version of the mod (the loader's mod sync handles that).

## Tips

- Sounds are meant to be short (a few seconds). Files over 6 MB are skipped; long audio is music.
- The game font has no accents: they are removed when showing names. Name files without accents if you want them to look right.
