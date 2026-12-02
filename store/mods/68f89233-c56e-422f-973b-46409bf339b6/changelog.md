# Changelog

## 2.2.2

- The package now carries the compiled mod instead of its C# sources, so Bunny Loader loads it without compiling it on the device first.

## 2.2.1

- The packaged emojis (`smile`, `heart`, `star`...) are now added to the world the first time they are used, so they show on the World page and are saved in the world file like any other emoji. Before, only images from the Upload folder went there, which made the World page look empty.
- The board now says *Added 'name' to the world.* when an emoji is added, and, if adding fails, says why (for example a folder that cannot be written) instead of a generic message.
- A packaged emoji and a shared one may now have the same name (no more `smile2`).
- The log shows when the world's emojis are cleared (`ClearWorld`), to help find problems.

## 2.2.0

- The **Rescan** button is now **World**: the board has an Emoji page (packaged emojis and your Upload folder) and a World page (the emojis shared in this world). The Emoji page rescans your folder every time you open it or come back to it.
- Shared emojis (images and sounds) are now saved **in the world file**, like the Soundboard mod: the host or single player saves them with the world and they are loaded back with it. Every emoji you use in a world is added to it automatically.
- The World page status line shows the role (single player / client / host), how many emojis are in the world and what is downloading, to help find problems.
- Added a safety net for drawing: if the player draw layer does not draw an emoji in a frame, an interface layer draws it above the head instead. The draw layer now uses the same position as the ExampleMod's layer (before the head layer).
- Shared emojis are forgotten and their cache deleted between worlds (`ClearWorld`); the host loads them back from the world file.
- Limits: 16 MB per world (was 8 MB per session).
- Added `description.md`: a detailed guide (quick start, the board, sounds, settings, multiplayer, the world file, bundling, troubleshooting).

## 2.1.0

- Emojis can play a sound: a sound file with the same name next to the image (`smile.png` + `smile.ogg`; ogg, mp3, wav, m4a, aac or flac, up to 400 KB). Emojis without a sound file only show their image.
- Works for packaged emojis and for images in the Upload folder; the sound is shared together with the image in multiplayer and everyone hears it when the emoji is shown.
- Your own emoji plays at full volume; other players' emojis fade with distance.
- A `*` after an emoji's name in the board means it has a sound. The packaged `smile` emoji comes with a small sample sound.
- New settings in Mod Configuration: **emoji size above heads** (16-128 px) and **emoji sound volume** (0-100%, 0 = off).
- Shared emojis are now identified by the image and its sound together. Protocol changed: **every player must install 2.1.0**.

## 2.0.0

- Multiplayer rebuilt on the same model as the Soundboard mod: images go in 24 KB pieces, one packet per update; a player who joins waits a moment, then asks the host for the list and downloads what is missing.
- Shared emojis are identified by the SHA-1 of the image, so the same image never downloads twice and ids always match between devices.
- A tile shows `...` while its image is still downloading.
- The host checks every upload itself (PNG header, size, hash, limits) and logs packets it cannot read.
- Textures are created on the game thread only, never while a packet is being handled.
- The emoji draw layer now anchors on the player's center, exactly like the ExampleMod's layer.
- Network messages from the host (sharing, rejected...) show on the board and in chat.
- Limits: 120 KB per image, 10 images per player, 60 images and 8 MB per session.
- Protocol changed: **every player must install 2.0.0**.

## 1.2.1

- Fixed multiplayer on the phone's host: the host has `Main.netMode` 3 (client and server at once), so it ignored every packet and never told the others about its own emoji.
- Packets are now handled by their type, not by guessing the role.
- Added log lines starting with `EmojiBoard` and a "found N images" line in the board, to make problems easier to find.

## 1.2.0

- Using a local image in multiplayer shares it automatically first, then shows it.
- Local images appear in the same list as the shared emojis, with a **+** badge. **Rescan** reloads the Upload folder.

## 1.1.0

- The upload panel was merged into the emoji panel: **+ Add** switched the board to your local images.
- Added the **+** badge on every local image.

## 1.0.0

- Renamed from Custom Emoji to **EmojiBoard** (new uid: remove the old mod).
- English is now the default language (interface, chat messages, config, logs).

## Before the rename (Custom Emoji 1.0 - 1.3.1)

- Emojis from your own PNG images (max 256x256) shown above the character, with a pop-in, bobbing and fade-out; 4 seconds, 1 second cooldown.
- Packaged emojis in `Assets/Emojis`, and a touch button / `/emoji` command.
- Sharing images to the server while playing, deleted when leaving the world.
- Draggable floating button and panels, positions remembered.
- Mod Configuration: floating button size and panel size, applied immediately.
