# Changing things

Change **one thing**, [build](BUILDING.md), test it, then change the next. Keep a copy of the folder before you start.

## A talent's numbers or text

Open `src/TalentList.cs`. Each talent is made by a `Make(...)` line, like this one:

```csharp
Talent item = Make("ReimuBurningSeals", ItemGear.Pink, 1, 1f, 0f, "Dream Sign \"Evil-Burning Seals\"", "[Seals] burn: 40% weapon damage per second for each, at full speed against [Shields]. Up to 5 [Seals] on one enemy.");
```

The parts, in order:

| Part | Meaning |
|---|---|
| title | The talent's ID. Must be unique. Its icon is `assets/icons/<ID>.png` |
| rarity | `ItemGear.White`, `Blue`, `Gold` or `Pink` |
| levels | How many times it can be taken |
| perLevel | How much each level adds |
| basis | A starting amount added on top. The value is `basis + perLevel × level` |
| name | The name players see |
| text | The description. `[n]` shows the value |

Changing the text does **not** change what the talent does. To find what it does, search all of `src` for its ID.

## A move's timing or damage

Open `src/Director.cs` and search for `// ----` to jump between moves. A move starts with `Add(...)`:

```csharp
Move move = Add("ReimuAir", "Jump_Dropkick", "atk_5", 4.67f, 0f, 1.7f, Trick.Air, 3.2f, 3.4f);
```

Each blow is a `new Hit(...)`. Its parts are:

```csharp
public Hit(float time, With with, float damage, float radius, float forward, Trick kind, float extraLength = 0.5f, float power = 1f)
```

For more or less damage, change `damage`. For a wider or longer reach, change `radius` or `forward`. `time` is when the blow lands. Keep it matched to the animation.

## Pictures, sounds and animations

These need **no building**. See [Animations](ANIMATIONS.md), [Sounds](SOUNDS.md) and [Voice lines](VOICE_LINES.md). Icons are PNG files in `assets/icons`: keep the same name and about the same size.
