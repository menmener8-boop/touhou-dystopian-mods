# Changing Remilia's sound effects

Paths start at `mod/RemiliaScarlet/`.

```
REMILIA SCARLET - HOW TO REPLACE THE SOUNDS
===========================================

All of her sounds are in the folder "original" next to this file. Leave that folder as it is: your files go NEXT to it, not into it.

1. Pick a name from the list below, for example claw1.
2. Give your sound file that name: claw1.wav (or claw1.ogg, or claw1.mp3).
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
Safer: make a mod folder of your own with its own info.ini and a folder called remilia_sounds in it, and put your files there.

Only use sounds that you made or have permission to use, above all if you publish them.


THE LIST
name           originals   good length     when it is heard

--- Vampire Claw (basic attack) ---
claw1          4           0.1 - 0.4 s     right claw: string 1 and 4, Speeding Demon
claw2          4           0.1 - 0.4 s     left claw: string 2 and 4, Speeding Demon
reach          2           0.3 - 0.7 s     string 3: the great blood claw shoots out of her hand
haul           2           0.3 - 0.8 s     string 3: it closes and drags them to her
crash          3           0.5 - 1.2 s     string 5, the landing of Blood Tether Slam, and the end of Vampire's Bite
hit            5           0.1 - 0.4 s     any of her attacks lands on an enemy

--- Charge attacks ---
charge1        1           0.2 - 0.6 s     the first charge level is reached
charge2        1           0.2 - 0.6 s     the second charge level is reached
charge3        1           0.2 - 0.8 s     the third charge level is reached
perfect        1           0.3 - 0.8 s     the charge is let go at the perfect moment
haymaker       2           0.6 - 1.5 s     Charge 1: the punch and its shockwave
spear          2           0.4 - 1 s       Gungnir appears in her hand: Charge 2 and 3
impale         3           0.2 - 0.6 s     the spear, her claw or her hand goes through somebody
burst          2           0.5 - 1.2 s     Charge 2: the spear goes off inside them
aim            1           0.2 - 0.8 s     Charge 3 and Skyfall Gungnir: she stops in the air and the crosshair opens
aim_set        1           0.1 - 0.4 s     Charge 3 and Skyfall Gungnir: the place is chosen
throw          1           0.3 - 0.8 s     Charge 3: she dives with the spear
boom           2           0.5 - 1.5 s     a sonic boom: dives and thrown spears
slam           1           0.8 - 2 s       Charge 3: she lands

--- Dash, jump, guard and grab ---
blur           3           0.2 - 0.5 s     she moves faster than the eye
rend           1           0.2 - 0.6 s     Rending Dash: she shoots forwards
rip            2           0.3 - 0.8 s     Rending Dash: she tears them open
tether         2           0.2 - 0.6 s     Blood Tether Slam and Vampire's Bite: the blood string flies and catches
tether_pull    2           0.2 - 0.6 s     the string pulls them to her
charisma       1           0.8 - 2 s       Charisma Guard: the red wave
bite           1           0.2 - 0.5 s     Vampire's Bite: her teeth
drink          3           0.2 - 0.4 s     Vampire's Bite: every gulp
clench         1           0.3 - 0.8 s     Vampire's Bite: she clenches her fist and they burst

--- Heartbreak Wave ---
heart          1           0.3 - 0.8 s     she forms the heart with her hands
heartbeat      1           0.3 - 0.8 s     a heartbeat
heart_wave     1           0.6 - 1.5 s     the wave is sent out
heart_hits     2           0.2 - 0.6 s     the wave goes through somebody

--- Charged barrages ---
flag           1           0.2 - 0.5 s     Converging Arrows: her arm drops
arrows_called  1           0.5 - 1.2 s     Converging Arrows: the arrows appear all around
arrow          5           0.1 - 0.3 s     Converging Arrows: a wave of arrows flies. Heard very often: keep it short
arrows_meet    1           0.6 - 1.5 s     Converging Arrows: they all meet
bats           2           0.5 - 1.5 s     a swarm of bats
castle         1           1 - 3 s         Nightless Castle: the red cross stands up
castle_beat    2           0.2 - 0.4 s     Nightless Castle: every third beat of its damage
castle_out     1           0.6 - 1.5 s     Nightless Castle: the last blow

--- Scarlet Wings (special skill) and Prey ---
gather         1           0.6 - 1.5 s     blood is drawn together
wings          1           0.8 - 2 s       the wings of blood unfold
prey           3           0.3 - 0.8 s     an enemy is marked as Prey
shoulder       3           0.2 - 0.6 s     her afterimage strikes marked Prey

--- Ultimates ---
moon           1           1 - 3 s         the scarlet moon rises
great_spear    1           0.6 - 1.5 s     the great Gungnir appears, and each leap it grows by
breath         1           0.5 - 1.2 s     the held breath before the throw
hurl           1           0.4 - 1 s       the spear leaves her hand
sticks         1           0.3 - 0.8 s     the spear drives its head into the ground
ruin           1           1.5 - 4 s       Scarlet Moon Gungnir and Piercing Gungnir go off
skyfall        1           2 - 5 s         Skyfall Gungnir strikes

--- Speeding Demon ---
demon          1           0.8 - 2 s       she lets go of all her blood
rush           4           0.2 - 0.5 s     every dash
skid           1           0.3 - 0.8 s     she stops
web            1           0.8 - 2 s       all the lines she has left behind go off

--- Blood meter ---
blood          3           0.2 - 0.6 s     one more piece of the meter is full, or one is spent
blood_full     1           0.5 - 1.2 s     the meter is full, or all of it is spent

```
