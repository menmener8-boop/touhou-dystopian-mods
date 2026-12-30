# After a game update

A game update can rename or remove things the mod uses.

1. Start the game once.
2. Open `checkup.txt` in the mod's folder. It says what is missing.
3. If a **name** changed, fix it in `src/GameNames.cs`.
4. [Build](BUILDING.md) again. A compile error points to code the game changed.
5. Replace the `.dll`, start the game and test every move.

Your save is not affected if she is only resting. If you cannot fix it, send `checkup.txt` and `Player.log` to whoever maintains the mod.
