# Building the mod

Building turns the code in `src/` into `RemiliaScarlet.dll`, the file the game loads.

## You need

- The game, Touhou Dystopian, installed.
- The [.NET SDK](https://dotnet.microsoft.com/download), version 10 or newer. Get the **SDK**, not only the Runtime.
- Internet for the first build.

## Steps

1. Unzip this package.
2. Open the folder that has `RemiliaScarlet.csproj` in it.
3. Click the address bar, type `cmd` and press Enter.
4. Run:

```
dotnet build RemiliaScarlet.csproj -c Release
```

5. Wait for **Build succeeded**. Your file is `bin\Release\net48\RemiliaScarlet.dll`.

## Game installed somewhere else?

```
dotnet build RemiliaScarlet.csproj -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\Touhou Dystopian"
```

## Try your build

1. Close the game.
2. Copy `mod/RemiliaScarlet` into the game's `Touhou Dystopian_Data\mods` folder.
3. Replace the `.dll` there with the one you built.
4. Enable only **one** copy of her (not the Workshop one as well), start the game and press **F6** in the lobby.

## If it fails

| Message | What to do |
|---|---|
| Game not found at ... | Add `-p:GameDir="..."` as shown above |
| `dotnet` is not recognised | Install the .NET SDK, then open a new window |
| Hundreds of "could not be found" errors | Check that you did not edit the `.csproj`, and that the game folder is right |
| An error naming one file and line | Open that line. It is usually your last change |

Warnings are usually fine. To save the messages to a file, add `> build.txt` to the end of the command.
