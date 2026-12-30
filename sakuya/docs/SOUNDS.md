# Changing Sakuya's sound effects

Paths start at `mod/SakuyaIzayoi/`.

```
SAKUYA IZAYOI - HOW TO REPLACE THE SOUNDS
=========================================

All of her sounds are in the folder "original" next to this file. Leave that folder as it is: your files go NEXT to it, not into it.

1. Pick a name from the list below, for example swish1.
2. Give your sound file that name: swish1.wav (or swish1.ogg, or swish1.mp3).
3. Put it into this folder, where this guide is. From then on yours is heard instead of the original.

TO GET THE ORIGINAL BACK
Delete your file, or move it somewhere else.

TO MAKE ONE SILENT
Open sounds.ini with Notepad and set volume = 0 below its name.

Her blows land with the sound the game plays for Youmu's sword, and it runs softly under her swings (swish1, swish2, swish3, cleave) too.
A file of yours for one of these is heard alone.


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
Safer: make a mod folder of your own with its own info.ini and a folder called sakuya_sounds in it, and put your files there.

Only use sounds that you made or have permission to use, above all if you publish them.


THE LIST
name      originals   good length     when it is heard

--- Knives and blades ---
swish1    3           0.1 - 0.4 s     a light knife cut: basic attack 1, 5 and 7, some cuts of the air attack
swish2    3           0.1 - 0.4 s     a light knife cut: basic attack 2 and 4, the stabs of the dash
swish3    3           0.2 - 0.5 s     a stronger knife cut: basic attack 3 and 6, the last cut in the air
cleave    3           0.3 - 0.8 s     a heavy, wide cut: the last basic attack, all charge attacks and the end of Lightspeed Ricochet
kickair   3           0.1 - 0.3 s     her kick in the air attack
land      3           0.1 - 0.3 s     her feet touch the ground after the air attack
hit       the game's  0.1 - 0.4 s     any of her attacks lands on an enemy
throw     4           0.1 - 0.3 s     knives leave her hand: barrage and thrown knives
volley    2           0.3 - 0.9 s     many knives start at once: special skill and ultimate
glint     3           0.1 - 0.4 s     a small, bright flash: knives appear or light up
sonic     2           0.4 - 1.5 s     Lightspeed Ricochet: the knife breaks the sound barrier, and again when it falls at the end
ping      4           0.1 - 0.3 s     Lightspeed Ricochet: the knife bounces off an enemy. Up to 7 times a second: keep it short

--- Time and magic ---
tick      2           0.05 - 0.2 s    the pocket watch, first half: tick
tock      2           0.05 - 0.2 s    the pocket watch, second half: tock
halt      3           0.2 - 0.8 s     a knife or an enemy stops in the air
snap      3           0.1 - 0.5 s     special skill: she snaps her fingers and the ring of knives closes
timestop  1           1 - 3 s         ultimate: time stops
slowdown  1           1 - 3 s         ultimate: time slows down
resume    1           0.5 - 2 s       ultimate: time goes on again
vanish    3           0.2 - 0.6 s     she disappears and is somewhere else
rune      3           0.4 - 1.2 s     a magic circle appears

--- Charging and defending ---
charge    3           0.2 - 0.6 s     a charge attack reaches its next level
parry     3           0.3 - 0.8 s     she blocks an attack at the right moment

```
