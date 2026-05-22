# Project Notes

- This repository is a Slay the Spire 2 C# / Godot mod named `RelicBarToggle`.
- The mod does not depend on `BaseLib`; it is a narrow Harmony patch against the vanilla `NRelicInventory`.
- The mod registers the Godot input action `relic_bar_toggle` with default key `T`.
- Pressing the toggle action while the relic inventory exists calls the game's own `NRelicInventory.AnimHide()` / `AnimShow()` methods. Newly created relic inventories call `HideImmediately()` if the global hidden state is already active.
- This mod has no custom assets and sets `"has_pck": false`; runtime installation should include only `RelicBarToggle.dll`, `RelicBarToggle.pdb`, and `RelicBarToggle.json`.
- `dotnet build` should not copy files into the user's game `mods` directory automatically.
- The first public release is `v0.1.0`.
