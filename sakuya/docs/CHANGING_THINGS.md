# Changing things

Change **one thing**, [build](BUILDING.md), test it, then change the next. Keep a copy of the folder before you start.

## A talent's numbers or text

Open `src/TalentList.cs`. Each talent is made by a `Make(...)` line, like this one:

```csharp
Make("SakuyaRedSoul", ItemGear.White, 5, 0.08f, 0.04f, "Scar Sign \"Deeper Wrench\"", "Daggers left in an enemy by Wrenching Stab ([Dash Attack]) or a [Charge Attack] wrench three times, each time dealing [n]% more damage than the last.");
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
Add("SakuyaCombo1", "Combo", "WandCombo1", 1.07f, 0f, 0.34f, Trick.Combo, 0.3f, 0.55f).hits.Add(new Hit(0.18f, 1, "cut", 1.02f, 1.9f, 1.15f, Trick.Combo, 0.75f)
```

Each blow is a `new Hit(...)`. Its parts are:

```csharp
public Hit(float time, int hands, string drawnAs, float damage, float radius, float forward, Trick kind, float extraLength = 0.8f, float power = 1f)
```

For more or less damage, change `damage`. For a wider or longer reach, change `radius` or `forward`. `time` is when the blow lands. Keep it matched to the animation.

## Pictures, sounds and animations

These need **no building**. See [Animations](ANIMATIONS.md), [Sounds](SOUNDS.md) and [Voice lines](VOICE_LINES.md). Icons are PNG files in `assets/icons`: keep the same name and about the same size.
