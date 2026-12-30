# Remilia: where is what

All files are in `src/`. Each has a one-line comment at the top. Search for `// ----` to jump between the main sections.

## Main sections

| What | File | Method |
|---|---|---|
| Entry point: adds everything to the database | `CharacterData.cs` | `Install` |
| The weapon and which move goes to which button | `CharacterData.cs` | `MakeWeapon` |
| Charge attacks | `Director.cs` | `ChargeAttacks` |
| MOVE LIST: every move is set up from here | `Director.cs` | `DefineMoves` |
| Hit everyone in reach | `GameWorld.cs` | `Strike` |
| Hands the damage to the game | `GameWorld.cs` | `DealDamage` |
| Works out what a stored blow is worth | `GameWorld.cs` | `Weigh` |
| When she deals damage | `RemiliaCharacter.cs` | `OnDealDamage` |
| Blood meter each frame | `RemiliaCharacter.cs` | `UpdateBlood` |
| When an enemy attacks her | `RemiliaCharacter.cs` | `OnReceiveAttack` |
| Sets her up on the player model | `RemiliaCharacter.cs` | `PutOn` |
| Removes her again | `RemiliaCharacter.cs` | `TakeOff` |
| Which way she faces | `RemiliaCharacter.cs` | `UpdateFacing` |
| Easing back to idle | `RemiliaCharacter.cs` | `UpdateReturnToIdle` |
| Borrows the model from the game | `RemiliaCharacter.cs` | `LoadBossModel` |
| Gets the model ready | `RemiliaCharacter.cs` | `PrepareModel` |
| ADD OR EDIT TALENTS HERE | `TalentList.cs` | `AddFor` |
| Builds one talent | `TalentList.cs` | `Make` |
| Grab | `Director.cs` | `VampiresBite` |
| Speeding Demon rampage | `Director.cs` | `SpeedingDemon` |
| Dash attack | `Director.cs` | `RendingDash` |
| Jump attack | `Director.cs` | `BloodTetherSlam` |
| Charisma Guard | `Director.cs` | `CharismaGuard` |
| T: the ultimates | `Director.cs` | `Ultimates` |
| Basic attack: Vampire Claw | `Director.cs` | `VampireClaw` |
| Retreat shot: Heartbreak Wave | `Director.cs` | `HeartbreakWave` |
| Charged barrage 1 | `Director.cs` | `ConvergingArrows` |
| Charged barrage 2 | `Director.cs` | `NightlessCastle` |
| E: Scarlet Wings | `Director.cs` | `ScarletWings` |

## Every file

| File | What it does |
|---|---|
| `Achievements.cs` | Keeps Steam achievements off while Remilia is played, and turns them back on after |
| `Audio.cs` | Loads and plays her sound effects, including replacement files |
| `BloodBar.cs` | The Blood meter on screen |
| `BloodMeter.cs` | Blood rules: gaining, spending, losing on a hit and the damage bonus |
| `BloodWheel.cs` | The wheel for choosing how many Blood fragments to spend |
| `Blow.cs` | The data of one blow (damage and what it does) |
| `BossTheme.cs` | Plays her theme in a boss's second phase |
| `CharacterBook.cs` | The shared list of added characters, used by the F6 menu |
| `CharacterData.cs` | Adds her character, weapon and moves to the game's database |
| `CharacterFaces.cs` | Finds the portraits for the character menu |
| `CharacterMenu.cs` | The F6 menu: opening, input and choosing |
| `CharacterMenuView.cs` | Draws the F6 menu |
| `ChargedBarrage.cs` | The charged barrage, set up as a servant of the game |
| `Checkup.cs` | Checks after a game update what she can still do |
| `Clip.cs` | One animation in memory |
| `ComboClicks.cs` | Keeps basic attack clicks from being lost between strings |
| `Crown.cs` | Ring-shaped pictures used by her effects |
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
| `Guard.cs` | Runs the optional parts and rests any that keep failing |
| `HerSong.cs` | Loads her music and adds it to the music player |
| `Hit.cs` | One hit inside a move: time, reach, damage and sound |
| `ImportedModel.cs` | Fixes up cloth and materials of an imported VRM model |
| `MirrorButton.cs` | The model button at the lobby mirror |
| `ModBehaviour.cs` | START HERE: where the game loads the mod |
| `Move.cs` | One move: its animation, hits and cues |
| `OldFiles.cs` | Unpacks bundled assets and sets old files aside |
| `Overlay.cs` | Plays our animations over the game's, and blends between them |
| `OwnCamera.cs` | Camera changes during her big attacks |
| `Pace.cs` | Decides her animation speed, allowing for hit stop |
| `Pack.cs` | Reads the .anim files, including your replacements |
| `Pause.cs` | A short slow-down inside a move |
| `ReferenceReader.cs` | Helper for the check-up: finds game members that are gone |
| `RemiliaCharacter.cs` | REMILIA ON THE PLAYER: model, input, facing, Blood and defence |
| `RestingNotice.cs` | The on-screen note when she cannot be played |
| `Rig.cs` | Carries our animations over to the model's skeleton |
| `ScreenEffects.cs` | Screen shake and ripples |
| `Skirt.cs` | Keeps her skirt and dress from passing through the legs |
| `SkirtWeights.cs` | Adjusts how the skirt mesh follows the bones |
| `SoundFiles.cs` | Reads sound files from disk |
| `Streaks.cs` | Light streak effects |
| `TalentList.cs` | HER TALENTS: names, descriptions, rarity and values |
| `TalentNames.cs` | Remembers which talent names are hers |
| `Trick.cs` | The game's kinds of attack |
| `UnfinishedRuns.cs` | Keeps her talents safe in unfinished runs |
| `Voices.cs` | Voice line slots and playback |
| `WarmUp.cs` | Compiles the code in advance to avoid stutter |
| `WheelKey.cs` | The key setting for the Blood wheel |
| `WheelKeyButton.cs` | The button that changes that key in the settings |
| `With.cs` | What a hit is made with |
| `World.cs` | The list of things a move may ask of the game (GameWorld does them) |
