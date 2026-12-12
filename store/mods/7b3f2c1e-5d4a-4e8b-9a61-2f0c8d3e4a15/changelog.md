# Changelog

## 1.0.4

- Also reads the Android key states. `/keybind debug` lists held keys.

## 1.0.3

- Also reads the keyboard directly. Added `/keybind debug` and `/keybind press <button>`.

## 1.0.2

- Keys now only queue a tap through the loader. Removed the manual button driving from 1.0.1.

## 1.0.1

- Fixed: keybinds did nothing when the touch button was not on the screen, or when the game runs in PC mode (for example a tablet running the PC layout). The mod now checks whether the loader really pressed the button, and if not it presses the button itself (Current / JustPressed / JustReleased and OnPress).

## 1.0.0

- First version: `/keybind list`, `/keybind <button> <key> [hold]`, `/keybind remove <button>`, `/keybind clear`.
