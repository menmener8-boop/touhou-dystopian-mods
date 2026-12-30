# Changing Reimu's sound effects

Paths start at `mod/ReimuHakurei/`.

```
REIMU HAKUREI - HOW TO REPLACE THE SOUNDS
=========================================

All of her sounds are in the folder "original" next to this file. Leave that folder as it is: your files go NEXT to it, not into it.

1. Pick a name from the list below, for example punch.
2. Give your sound file that name: punch.wav (or punch.ogg, or punch.mp3).
3. Put it into this folder, where this guide is. From then on yours is heard instead of the original.

TO GET THE ORIGINAL BACK
Delete your file, or move it somewhere else.

TO MAKE ONE SILENT
Open sounds.ini with Notepad and set volume = 0 below its name.



SEVERAL SOUNDS FOR ONE MOMENT
Add a number, and one of them is picked at random, never the same twice in a row:
    hit_1.wav      hit_2.wav      hit_3.wav
Yours replace all the originals of that moment, however many there are.

WITHOUT LEAVING THE GAME
In the lobby press F6, change to somebody else and back again. New, changed and removed files are noticed then.

FILES
WAV, OGG or MP3, mono or stereo. WAV is best for short sounds, because an MP3 begins with a tiny silence.
Cut the silence at the beginning, or the sound comes too late. Capital letters do not matter. Folders inside this one are fine,
as long as they are not called "original".

LOUDER, QUIETER, HIGHER, LOWER
Open sounds.ini with Notepad and change volume or pitch below the name. This works for the originals as well.

IT IS NOT HEARD?
Open Player.log, in C:\Users\(you)\AppData\LocalLow\DefaultCompany\Touhou Dystopian, and search for "sounds:". It says how many
recordings were found, and which files are not called like anything in the list or cannot be read.

BEFORE AN UPDATE OF THE MOD
Keep a copy of your files. An update from the Workshop can replace this folder.
Safer: make a mod folder of your own with its own info.ini and a folder called reimu_sounds in it, and put your files there.

Only use sounds that you made or have permission to use, above all if you publish them.


THE LIST
name     originals   good length     when it is heard

--- Blows ---
punch    3           0.1 - 0.4 s     her open palm strikes: basic attack 1 and the dash attack
swish1   3           0.2 - 0.4 s     the purification rod swings: basic attack 2
swish2   3           0.2 - 0.5 s     the purification rod swings harder: basic attack 3
shove    2           0.3 - 1 s       both palms push everybody away: last basic attack, retreat shot, special skill
kickair  2           0.2 - 0.4 s     she turns over in the air before the kick of the air attack
slam     2           0.5 - 1.2 s     a heavy landing or a very heavy blow
slap     4           0.1 - 0.3 s     an amulet is slapped onto an enemy, and every further seal on them
hit      4           0.1 - 0.4 s     any of her attacks lands on an enemy
tap      5           0.05 - 0.15 s   an amulet or a needle of the barrage lands on an enemy. Heard very often: keep it short and soft

--- Amulets, needles and orbs ---
paper    5           0.05 - 0.2 s    amulets fly off: barrage. Heard very often: keep it short and soft
needle   4           0.05 - 0.2 s    needles fly off: barrage
seal     4           0.3 - 0.8 s     the seals on an enemy go off
burn     4           0.5 - 1 s       a sealed enemy burns. It is repeated for as long as they burn
orb      2           0.4 - 1.2 s     a yin-yang orb appears or is thrown
blast    3           0.5 - 1.5 s     an explosion: orbs, charged barrage and Fantasy Heaven
spin     2           0.4 - 1 s       the purification rod is thrown and spins
catch    2           0.1 - 0.3 s     the rod is back in her hand

--- Magic ---
bell     2           0.4 - 1.5 s     a shrine bell: a charge level is reached, or a talent answers
rune     3           0.4 - 1.2 s     a seal or magic circle appears
barrier  1           0.5 - 1.5 s     a barrier unfolds
block    3           0.2 - 0.6 s     her guard or barrier takes a blow
gather   1           0.8 - 2 s       ultimates: power is drawn together
sun      1           1.5 - 4 s       ultimates: the great explosion

--- Moving ---
vanish   2           0.2 - 0.6 s     she disappears and is somewhere else
evade    3           0.2 - 0.5 s     she slips aside while floating, or after a perfect dodge
float    1           0.4 - 1 s       she rises into the air to float
land     2           0.1 - 0.3 s     her feet touch the ground after floating

```
