# Reimu: where is what

All files are in `src/`. Each has a one-line comment at the top. Search for `// ----` to jump between the main sections.

## Main sections

| What | File | Method |
|---|---|---|
| Entry point: adds everything to the database | `CharacterData.cs` | `Install` |
| The weapon and which move goes to which button | `CharacterData.cs` | `MakeWeapon` |
| MOVE LIST: every move is set up from here | `Director.cs` | `DefineMoves` |
| Lands one hit | `Director.cs` | `Strike` |
| Basic attack strings | `Director.cs` | `BasicAttack` |
| Dash attack | `Director.cs` | `DashAttack` |
| Jump attack | `Director.cs` | `JumpAttack` |
| Grab | `Director.cs` | `Grapple` |
| Hit everyone in reach | `GameWorld.cs` | `Strike` |
| Hands the damage to the game | `GameWorld.cs` | `DealDamage` |
| Works out what a stored blow is worth | `GameWorld.cs` | `Weigh` |
| Sets her up on the player model | `ReimuCharacter.cs` | `PutOn` |
| Removes her again | `ReimuCharacter.cs` | `TakeOff` |
| Which way she faces | `ReimuCharacter.cs` | `UpdateFacing` |
| Floating state | `ReimuCharacter.cs` | `UpdateFloating` |
| When an enemy attacks her | `ReimuCharacter.cs` | `OnReceiveAttack` |
| Parry | `ReimuCharacter.cs` | `Parry` |
| When she deals damage | `ReimuCharacter.cs` | `OnDealDamage` |
| Easing back to idle | `ReimuCharacter.cs` | `UpdateReturnToIdle` |
| Gets the model ready | `ReimuCharacter.cs` | `PrepareModel` |
| ADD OR EDIT TALENTS HERE | `TalentList.cs` | `AddFor` |
| Builds one talent | `TalentList.cs` | `Make` |
| Charge attacks | `Director.cs` | `Charges` |
| Retreat shots | `Director.cs` | `Retreats` |
| Special: Barrier Flight | `Director.cs` | `Float` |
| T: the ultimates | `Director.cs` | `Ultimates` |
| Ultimate: Fantasy Heaven | `Director.cs` | `Heaven` |

## Every file

| File | What it does |
|---|---|
| `Achievements.cs` | Keeps Steam achievements off while Reimu is played, and turns them back on after |
| `Amulets.cs` | Her thrown amulets: throwing, flight and drawing |
| `Audio.cs` | Loads and plays her sound effects, including replacement files |
| `Blow.cs` | The data of one blow (damage and what it does) |
| `BossBar.cs` | Seal stacks shown on the boss status bar |
| `BossTheme.cs` | Plays her theme in a boss's second phase |
| `CharacterBook.cs` | The shared list of added characters, used by the F6 menu |
| `CharacterData.cs` | Adds her character, weapon and moves to the game's database |
| `CharacterFaces.cs` | Finds the portraits for the character menu |
| `CharacterMenu.cs` | The F6 menu: opening, input and choosing |
| `CharacterMenuView.cs` | Draws the F6 menu |
| `Checkup.cs` | Checks after a game update what she can still do |
| `Clip.cs` | One animation in memory |
| `ComboClicks.cs` | Keeps basic attack clicks from being lost between strings |
| `CompanionOrb.cs` | The great yin-yang orb of the ultimate |
| `CountdownBars.cs` | Bars showing the time left on her Special and Ultimate |
| `CritStacks.cs` | Stacking critical rate from close combat |
| `Cue.cs` | Something that runs at a set moment of a move |
| `CutOuts.cs` | Impact frames of the ultimates |
| `Director.cs` | THE MOVES: what each attack and skill does, and when it hits |
| `ExtraAttribute.cs` | Marks code she can live without if a game update breaks it |
| `ExtraNames.cs` | The names of those optional parts, as written in checkup.txt |
| `FrameCost.cs` | Measures how long the mod takes per frame |
| `Fx.cs` | Draws her visual effects |
| `GameNames.cs` | Names of the game's objects that are looked up as text (check after updates) |
| `GameWorld.cs` | What moves do to the game: hits, damage and enemy effects |
| `Ghosts.cs` | Afterimages |
| `Gohei.cs` | Her gohei: showing, placing and swinging it |
| `Guard.cs` | Runs the optional parts and rests any that keep failing |
| `HerSong.cs` | Loads her music and adds it to the music player |
| `Hit.cs` | One hit inside a move: time, reach, damage and sound |
| `ImportedModel.cs` | Fixes up cloth and materials of an imported VRM model |
| `MirrorButton.cs` | The model button at the lobby mirror |
| `ModBehaviour.cs` | START HERE: where the game loads the mod |
| `Move.cs` | One move: its animation, hits and cues |
| `OldFiles.cs` | Unpacks bundled assets and sets old files aside |
| `Overlay.cs` | Plays our animations over the game's, and blends between them |
| `Pace.cs` | Decides her animation speed, allowing for hit stop |
| `Pack.cs` | Reads the .anim files, including your replacements |
| `Paper.cs` | The data of one paper amulet |
| `Papers.cs` | Draws the paper amulets |
| `QuickStacks.cs` | Stacking barrage speed from evasions |
| `ReferenceReader.cs` | Helper for the check-up: finds game members that are gone |
| `ReimuCharacter.cs` | REIMU ON THE PLAYER: model, input, facing, floating and defence |
| `RestingNotice.cs` | The on-screen note when she cannot be played |
| `Rig.cs` | Carries our animations over to the model's skeleton |
| `ScreenEffects.cs` | Screen shake and ripples |
| `SealCircle.cs` | The barrage circle, set up as a servant of the game |
| `Seals.cs` | Seal stacks: adding, burning, spending and healing |
| `Shot.cs` | The data of one flying shot |
| `SoundFiles.cs` | Reads sound files from disk |
| `Stacks.cs` | Base class for timed stacking buffs |
| `Streaks.cs` | Light streak effects |
| `TalentList.cs` | HER TALENTS: names, descriptions, rarity and values |
| `TalentNames.cs` | Remembers which talent names are hers |
| `Trick.cs` | The game's kinds of attack |
| `UnfinishedRuns.cs` | Keeps her talents safe in unfinished runs |
| `Voices.cs` | Voice line slots and playback |
| `WarmUp.cs` | Compiles the code in advance to avoid stutter |
| `With.cs` | What a hit is made with |
| `World.cs` | The list of things a move may ask of the game (GameWorld does them) |
