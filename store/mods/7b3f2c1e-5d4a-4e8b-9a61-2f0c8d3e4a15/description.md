# Touch Keybinds

Press a keyboard key instead of tapping a mod's on-screen touch button.

## Commands

| Command | What it does |
|---|---|
| `/keybind list` | Lists every mod touch button and the key it is bound to |
| `/keybind <button> <key>` | Binds a key to a touch button (a tap per key press) |
| `/keybind <button> <key> hold` | Same, but the button stays pressed while the key is held |
| `/keybind remove <button>` | Removes the binding of a button |
| `/keybind clear` | Removes all your bindings |

`<button>` is the name shown by `/keybind list`. It is not case sensitive. If two mods
have a button with the same name, use `ModName/ButtonName`.

`<key>` can be a letter, a digit, `F1`-`F12`, `num0`-`num9`, an arrow, `space`, `shift`,
`ctrl`, `alt`, `tab`, `enter`, `home`, `end`, ... or a symbol such as `;` `,` `.` `/`.

## Examples

```
/keybind list
/keybind ExampleTouchButton X
/keybind ExampleHoldButton C hold
/keybind remove ExampleTouchButton
```

## Notes

- Bindings are saved per character.
- Keys are ignored while the chat box is open or while you edit a sign.
- The touch button does not need to be on your screen. Bound keys work either way.
- Joysticks are not supported, they need a drag direction.
- A key also keeps doing what the game already uses it for (W, A, S, D, space ...).
  Pick free keys.
