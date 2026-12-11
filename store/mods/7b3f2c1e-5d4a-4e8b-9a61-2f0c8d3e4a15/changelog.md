# Changelog

## 1.0.1

- Fixed: keybinds did nothing when the touch button was not on the screen, or when the game runs in PC mode (for example a tablet running the PC layout). The mod now checks whether the loader really pressed the button, and if not it presses the button itself (Current / JustPressed / JustReleased and OnPress).

## 1.0.0

- First version: `/keybind list`, `/keybind <button> <key> [hold]`, `/keybind remove <button>`, `/keybind clear`.
