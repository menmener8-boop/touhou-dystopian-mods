# Make your own character

The easiest way is to copy Sakuya and change her a little at a time. You need basic C#.

**First:** [build](BUILDING.md) Sakuya unchanged and check that she plays. Then you know any later problem comes from your change.

## 1. Copy and rename

Say your character is called `Hero`.

1. Copy the whole folder.
2. Rename `SakuyaIzayoi.csproj` to `Hero.csproj`, and change `<AssemblyName>` inside to `Hero`.
3. Rename the folder `mod/SakuyaIzayoi` to `mod/Hero`.
4. In `mod/Hero/info.ini`, change `name`, `displayName`, `title` and `description`. The `name` must match your `.dll` and folder.
5. In a code editor, replace `namespace SakuyaIzayoi` with `namespace Hero` in every file.
6. Replace the text IDs that start with `"Sakuya` (for example `"SakuyaCombo1"`) with `"Hero`, and rename the matching icon files.

Do **not** blindly replace every `Sakuya`: some names are the **game's own** things, listed in `src/GameNames.cs` and used to borrow from the game.

Build. Fix errors until it succeeds.

## 2. Change who she is

| What | Where |
|---|---|
| Name shown, weapon name | `AddText(...)` lines in `src/CharacterData.cs` |
| Which game model, weapon and sounds are borrowed | `src/GameNames.cs` and `src/SakuyaCharacter.cs` |
| Menu entry | `src/CharacterMenu.cs` |

The game model is borrowed from the player's own copy. Using your own model takes more work: start at `src/ImportedModel.cs`, and only use models you are allowed to share.

## 3. Change her moves, then talents

See [Changing things](CHANGING_THINGS.md). Change one move, build, test. Do not delete a move or talent until you have searched for its ID: other code may use it.

## 4. Before you share it

- Use only art, sound and music you made or have permission to use.
- Keep the Touhou fan-work notice and the licence.
- Ask the game's developers if you are unsure whether you may publish.

Renaming is the fiddliest part. These steps are a route, not a promise that nothing will need fixing.
