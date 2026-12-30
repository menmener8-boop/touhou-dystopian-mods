# Sakuya: where is what

All files are in `src/`. Each has a one-line comment at the top. Search for `// ----` to jump between the main sections.

## Main sections

| What | File | Method |
|---|---|---|
| Entry point: adds everything to the database | `CharacterData.cs` | `Install` |
| The weapon and which move goes to which button | `CharacterData.cs` | `MakeWeapon` |
| What a landed hit can set off | `Director.cs` | `AfterHit` |
| What follows a charge attack | `Director.cs` | `AfterCharge` |
| Lands one hit | `Director.cs` | `Strike` |
| Daggers in an enemy twist | `Director.cs` | `Wrench` |
| Daggers tear free | `Director.cs` | `TearOut` |
| MOVE LIST: every move is set up from here | `Director.cs` | `DefineMoves` |
| Basic attack strings | `Director.cs` | `BasicAttack` |
| Dash attack | `Director.cs` | `DashAttack` |
| Jump attack | `Director.cs` | `JumpAttack` |
| Charge attacks | `Director.cs` | `ChargeAttacks` |
| Grab | `Director.cs` | `Grapple` |
| Retreat shot | `Director.cs` | `RetreatShot` |
| Powerful retreat shot | `Director.cs` | `PowerfulRetreatShot` |
| E: Luna Clock | `Director.cs` | `LunaClock` |
| E: Luna Clock V2 | `Director.cs` | `SecondLunaClock` |
| E: Lightspeed Ricochet | `Director.cs` | `LightspeedRicochet` |
| T: time stop and slow | `Director.cs` | `TheWorld` |
| Hit everyone in reach | `GameWorld.cs` | `Strike` |
| Hands the damage to the game | `GameWorld.cs` | `DealDamage` |
| Works out what a stored blow is worth | `GameWorld.cs` | `Weigh` |
| Time stop begins | `GameWorld.cs` | `StopTime` |
| Time stop ends | `GameWorld.cs` | `EndStop` |
| Slowed time begins | `GameWorld.cs` | `SlowTime` |
| Slowed time ends | `GameWorld.cs` | `EndSlow` |
| Damage held during stopped time lands | `GameWorld.cs` | `LandStoredBlows` |
| Sets her up on the player model | `SakuyaCharacter.cs` | `PutOn` |
| Removes her again | `SakuyaCharacter.cs` | `TakeOff` |
| Which way she faces | `SakuyaCharacter.cs` | `UpdateFacing` |
| Easing back to idle | `SakuyaCharacter.cs` | `UpdateReturnToIdle` |
| Borrows the model from the game | `SakuyaCharacter.cs` | `LoadBossModel` |
| Gets the model ready | `SakuyaCharacter.cs` | `PrepareModel` |
| When an enemy attacks her | `SakuyaCharacter.cs` | `OnReceiveAttack` |
| ADD OR EDIT TALENTS HERE | `TalentList.cs` | `AddFor` |
| Builds one talent | `TalentList.cs` | `Make` |

## Every file

| File | What it does |
|---|---|
| `Achievements.cs` | Keeps Steam achievements off while Sakuya is played, and turns them back on after |
| `Audio.cs` | Loads and plays her sound effects, including replacement files |
| `Blow.cs` | The data of one blow (damage and what it does) |
| `BossClocks.cs` | Holds back boss scenes and countdowns while time is stopped |
| `BossTheme.cs` | Plays her theme in a boss's second phase |
| `CharacterBook.cs` | The shared list of added characters, used by the F6 menu |
| `CharacterData.cs` | Adds her character, weapon and moves to the game's database |
| `CharacterFaces.cs` | Finds the portraits for the character menu |
| `CharacterMenu.cs` | The F6 menu: opening, input and choosing |
| `CharacterMenuView.cs` | Draws the F6 menu |
| `Checkup.cs` | Checks after a game update what she can still do |
| `Clip.cs` | One animation in memory |
| `ClockSwitch.cs` | The on-screen STOP / SLOW indicator |
| `ComboClicks.cs` | Keeps basic attack clicks from being lost between strings |
| `CompanionLog.cs` | Writes link attack events to the log |
| `Cue.cs` | Something that runs at a set moment of a move |
| `Director.cs` | THE MOVES: what each attack and skill does, and when it hits |
| `ExtraAttribute.cs` | Marks code she can live without if a game update breaks it |
| `ExtraNames.cs` | The names of those optional parts, as written in checkup.txt |
| `Fx.cs` | Draws her visual effects |
| `GameNames.cs` | Names of the game's objects that are looked up as text (check after updates) |
| `GameSounds.cs` | Borrows sounds from the game |
| `GameWorld.cs` | What moves do to the game: hits, damage and enemy effects |
| `Ghosts.cs` | Afterimages |
| `GreyWorld.cs` | Grey screen while time is stopped |
| `Guard.cs` | Runs the optional parts and rests any that keep failing |
| `Haste.cs` | Speed multipliers |
| `HeldEnemy.cs` | Freezes one enemy and releases it again |
| `HerSong.cs` | Loads her music and adds it to the music player |
| `Hit.cs` | One hit inside a move: time, reach, damage and sound |
| `ImportedModel.cs` | Fixes up cloth and materials of an imported VRM model |
| `KeptShots.cs` | Keeps track of spawners of shots for slowed time |
| `Knife.cs` | The data of one knife |
| `Knives.cs` | Her knives: spawning, flying, lodging and tearing out |
| `MirrorButton.cs` | The model button at the lobby mirror |
| `ModBehaviour.cs` | START HERE: where the game loads the mod |
| `Move.cs` | One move: its animation, hits and cues |
| `OldFiles.cs` | Unpacks bundled assets and sets old files aside |
| `Overlay.cs` | Plays our animations over the game's, and blends between them |
| `Pace.cs` | Decides her animation speed, allowing for hit stop |
| `Pack.cs` | Reads the .anim files, including your replacements |
| `PausedEnemies.cs` | Stops single enemies after a parry |
| `ReferenceReader.cs` | Helper for the check-up: finds game members that are gone |
| `RestingNotice.cs` | The on-screen note when she cannot be played |
| `Rewind.cs` | Winning back lost health |
| `Rig.cs` | Carries our animations over to the model's skeleton |
| `RuneCircle.cs` | The barrage rune circle, set up as a servant of the game |
| `SakuyaCharacter.cs` | SAKUYA ON THE PLAYER: model, input, facing and timing |
| `ScreenEffects.cs` | Screen shake and ripples |
| `SlowWorld.cs` | Slowed time |
| `SoundFiles.cs` | Reads sound files from disk |
| `StillWorld.cs` | Stopped time |
| `SwitchKey.cs` | The key setting for switching stop / slow |
| `SwitchKeyButton.cs` | The button that changes that key in the settings |
| `TalentList.cs` | HER TALENTS: names, descriptions, rarity and values |
| `TalentNames.cs` | Remembers which talent names are hers |
| `Trick.cs` | The game's kinds of attack |
| `Ultimate.cs` | The kinds of ultimate |
| `UnfinishedRuns.cs` | Keeps her talents safe in unfinished runs |
| `Voices.cs` | Voice line slots and playback |
| `World.cs` | The list of things a move may ask of the game (GameWorld does them) |
