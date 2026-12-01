## 2.0.2

The package now carries the compiled mod instead of its C# sources, so Bunny Loader loads it without compiling it on the device first.

## 2.0.0

Ported from JavaScript to C#. The Preview config button is gone because C# configs have no buttons: use /npcannounce preview. The s and % suffixes on sliders and the greyed-out Max Per NPC row are gone too, because the C# config screen has no such options. The banner's enter, show and exit times and the client's start-up wait are measured in real time instead of counted frames, so they keep their length at any frame rate.

# Changelog

## 1.0.0

- Port of NPC Unlock Announcer 1.1.0 to Bunny Loader: the six banner styles,
  the announcement sounds, banner duration, announcement frequency and the
  subtitles for every vanilla Town NPC, saved per world.
- The banner scales with the interface size and fits the screen width on
  phones.
- New Preview button in the settings to see the banner.
- Text in 12 languages.
