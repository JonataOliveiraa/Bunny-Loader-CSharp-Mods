# Emoji Board

A draggable button opens a **board of emojis made from your own images**. Tap one and it floats above your character's head for everyone to see, with a sound if you want. In multiplayer the emojis are shared through the host and saved **in the world file**.

The mod ships with three sample emojis (`smile`, `heart`, `star`; `smile` also has a small sound). Everything else is yours.

## Quick start

1. Make a PNG, **256x256 or smaller**, **120 KB or less** (for example `cat.png`).
2. Copy it into the mod's **Upload** folder:
   `Android/data/com.bunnyloader/bunny_packs/<uid>/Upload/`
   (`<uid>` is the mod's own folder; it is created the first time you start the game with the mod. You need a file manager that can open `Android/data`.)
3. Enter a world and tap the round **emoji button** on the screen.
4. Your image is on the **Emoji page** with a **+** badge. Tap it.
5. The emoji appears above your head for 4 seconds. In multiplayer it is added to the world first, then shown, and everybody sees it.

## The button

- **Tap** it to open or close the board.
- **Drag** it (hold your finger on it and move) to put it anywhere. The position is saved.
- Its size can be changed in the settings (see *Settings*).

## The board

The board is a window you can **drag** too: hold your finger on its background (not on a button). Its position is saved.

- **X** closes it. **<** and **>** change the page of emojis (12 per page).
- Two pages, switched with the **World** / **Back** button:
  - **Emoji page** (the one that opens first): the **packaged emojis** that come with the mod, then **every image in your Upload folder**. An image with a **+** badge is not in the current world yet. Tap an image to use it.
  - **World page**: every emoji that has been **used in this world** (yours and other players'), with their sounds. Tap one to show it. An emoji appears here the first time someone uses it.
- The Emoji page looks at your Upload folder every time you open the board or come back to it, so copy new files in at any moment and just reopen the board.
- A **\*** after a name means the emoji has a **sound**.
- A **...** badge means the image (or its sound) is still being downloaded from the host.
- The line under the board is a status line. On the World page it says who you are (*single player*, *client* or *host*), how many emojis are in the world and how many are downloading.

## Using an emoji

- Tap it in the board. The board closes and the emoji shows above your head for **4 seconds** (with a small pop-in, a gentle bob and a fade-out). There is a **1 second** pause before you can send the next one.
- Chat commands:
  - `/emoji` opens or closes the board.
  - `/emoji name` shows the emoji with that name (for example `/emoji smile`).
  - `/emojiupload file_name` uses an image from your Upload folder, adding it to the world if needed. **Capitals count** in the file name.
- A key / touch button called **Open Emoji Menu** is registered too. It can be placed as a touch button in the game's control editor.

## Sounds with emojis

An emoji plays a sound **only if a sound file with the same name sits next to the image**:

| Image | Sound | Result |
|---|---|---|
| `cat.png` | `cat.ogg` | image **and** sound |
| `dog.png` | (none) | image only |

- Sound formats: **OGG, MP3, WAV, M4A, AAC, FLAC**, up to **400 KB**. Short sounds work best (a few seconds); use OGG or MP3 for anything longer, because a WAV of that size is only a few seconds.
- It works the same for the **Upload** folder and for the **packaged** emojis (`Assets/Emojis/`).
- In multiplayer the sound travels **with** the image, so everyone who can see the emoji can hear it. Your own emoji plays at full volume; other players' emojis get quieter the farther away they are.
- Turn emoji sounds down, or off, with the **sound volume** setting. The game's own sound effects volume applies too.
- Name rule: the sound must have the **same name** as the image, before the extension (`cat.png` + `cat.ogg`). Letters, digits, `_` and `-` are best.

## Settings

*Mod Configuration -> Emoji Board* (in the pause menu). Press **Apply** and everything changes at once, no restart. These settings are yours alone: they only change how **you** see and hear things.

| Setting | Range | Default | What it does |
|---|---|---|---|
| Emoji button size | 32 - 96 | 52 | Size of the floating button. |
| Emoji panel size (%) | 50 - 140 | 100 | Scales the whole board (tiles, buttons and text). |
| Emoji size above heads | 16 - 128 | 44 | Size, in pixels, of the longest side of an emoji above a character. |
| Emoji sound volume (%) | 0 - 100 | 100 | Volume of emoji sounds. 0 turns them off. |

## Multiplayer

- The phone that hosts the world is the server (and plays too). Everyone needs the **same version of the mod**.
- When you use an image that is not in the world yet, it is **sent to the host in small pieces**, the host checks it and tells everybody, and every device downloads it. Then the emoji shows. Players who join later ask the host for the list a moment after entering and download what they are missing.
- Every emoji used in a world is added to it **automatically**, packaged emojis included (the first time you use `smile`, a copy goes into the world and shows on the World page). There is no separate upload step. The board says *Added 'name' to the world.* when it happens.
- The same image is only stored once, even if two players use it.
- Limits: **10 emojis per player** per session, **60 emojis and 16 MB per world**. Images over 120 KB, over 256x256, or that are not real PNG files are refused (the board tells you why).

## The world file

Like the Soundboard mod, the shared emojis (images **and sounds**) are stored **in the world file**. The host (or single player) saves them together with the world and they come back every time that world is loaded. Each device also keeps a temporary cache in the mod's `Session` folder; it is deleted when you leave the world and cleaned up again when the game starts. Players who only join do not keep anything in their own worlds.

## Bundling emojis inside the mod

1. Put images (and sounds) in `Assets/Emojis/` inside the mod folder, for example `Assets/Emojis/wave.png` and `Assets/Emojis/wave.ogg`.
2. Zip the **contents** of the mod folder (so that `manifest.json` is at the top level), rename the `.zip` to `.bl`, and import it.
3. They show on the Emoji page right away, for every player who has the mod, with no Upload step. Up to 100 packaged emojis; each image 256x256 or smaller.

## Tips

- The game font has **no accents**: names are cleaned to letters, digits, `_` and `-` (at most 24 characters), so name your files that way.
- Small, simple pictures with a transparent background look best above a head.
- If you change an image but keep its name, the board treats it as a new emoji (the picture is what counts, not the name).
- Keep sounds short: everyone in the world hears them.

## If something does not work

1. **Nothing shows above the head.** Try the packaged `smile` in a single-player world first. If that works, the problem is in the sharing, not the drawing.
2. **My image is not on the Emoji page.** Check that the file is a real PNG, 256x256 or smaller and under 120 KB, and that it is in the `Upload` folder of the installed mod (the folder with your `<uid>`). Close and reopen the board. The status line says how many images were found and how many were skipped.
3. **The other player sees `...` forever.** The image has not arrived yet: look at the status line on their World page. If it says *asking the host...*, they have not received the list from the host.
4. **Log.** The mod writes lines starting with `EmojiBoard` to `Android/data/com.bunnyloader/logs/bunny_<date>.txt` (packets received, emojis stored, errors). Send those lines from both phones when asking for help.
