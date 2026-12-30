# Changing Remilia's animations

Paths start at `mod/RemiliaScarlet/`.

```
REMILIA SCARLET - HOW TO REPLACE THE ANIMATIONS WITH BLENDER
============================================================

All of her animations are in the folder "original" next to this file, one file for each. Leave that folder as it is.
A file with the same name NEXT to that folder takes the place of the original. You need Blender (free, blender.org), version 4.0 or newer.


ONCE: GET THE ADD-ON INTO BLENDER
1. Open Blender. Menu Edit > Preferences > Add-ons.
2. Click the small arrow at the top right > Install from Disk (in Blender 4.0 and 4.1: the button Install).
3. Choose "dystopian_animations.py" in the folder "Blender add-on" next to this file, and tick its box if it is not ticked.
4. Close the preferences. Move the mouse over the 3D view and press N. There is a tab called "Dystopian".


CHANGE AN ANIMATION
1. In that tab click "Open an animation" and choose a file in the folder "original", for example Gale.anim.
   A skeleton appears in her proportions. Press the space bar to watch it.
   At the right of the file window you can choose how many keys you want. "Few" is the easiest to change.
2. Change it (see below).
3. Click "Save this animation". The right name and folder are filled in already: this folder, next to "original".
4. In the lobby of the game press F6, change to somebody else and back again. She moves your way. No restart is needed.

TO GET THE ORIGINAL BACK: delete your file.


HOW TO CHANGE IT
- Click the skeleton, then press Ctrl+Tab for Pose Mode.
- Open the Dope Sheet (Shift+F12) and switch its mode to "Action Editor". The diamonds are the keys, the labels below are the moments
  at which something happens in the game. (No labels? Marker > Show Pose Markers.)
- Go to a key with the up and down arrow keys. Click a bone, press R to turn it. Then press I, or it is lost when you move on.
- Only "hips" is moved with G: the weight of her body, up, down and a little to the sides.
- "travel" is the flat bone on the ground: how far she gets. The game stretches this way so that she reaches the enemy.
- Too many keys to change a longer part? Select the ones between two good poses in the Dope Sheet and press X.
- She looks along -Y. 60 frames are one second.

AN ANIMATION FROM NOTHING
"Make a skeleton", then "New animation" with the name of the one it is to replace. This skeleton has feet that stay where you put them:
move leftFootGoal and rightFootGoal with G, and the legs follow. "Example" makes a finished cut out of nine poses, to take apart.

ON YOUR OWN MODEL
Import a model (VRM with the VRM add-on, or FBX), click its skeleton, then "Open an animation": it plays on that model. "Save this
animation" works from there too, whatever its size. It has to rest in a T-pose, and its bones need names that Unity, VRM, VRoid or Mixamo use.


WHAT TO KEEP IN MIND
- KEEP THE LENGTH, and keep each blow on its marker. The damage, the effects and the sounds come at those moments, whatever the picture
  shows. If the length is different, the add-on tells you when you save.
- Begin and end close to the way the original does, or she jumps when the next one follows.
- The basic attack is one long animation with all strings in it. Change it as a whole, and keep the borders of the strings.
- Names that end in _Loop go round and round: their last frame has to be the same as the first.
- What your skeleton does not have (wings, for example) goes on as in the original.

IT DOES NOT WORK?
Open Player.log, in C:\Users\(you)\AppData\LocalLow\DefaultCompany\Touhou Dystopian, and search for "animations:". It names every file
of yours that is used, and says what is wrong with the others. She keeps the original then.

BEFORE AN UPDATE OF THE MOD
Keep a copy of your files. An update from the Workshop can replace this folder.

Only publish animations that you made yourself or have permission to use.


THE LIST
Frames at 60 per second. In brackets: where one string of the basic attack begins and ends.

Combo   (300 frames)
    Basic attack, all 5 strings in one animation
    strings: 1 [0-25], 2 [24-46], 3 [46-85], 4 [85-135], 5 [136-243]
    string 1 hits: 16; string 2 hits: 38; string 3 hits: 66, 75; string 4 hits: 93, 98, 103, 109, 114, 119,
    125, 130; string 5 hits: 166

Charge   (96 frames)
    While a charge attack is held

Gale   (144 frames)
    Charge attack 1
    a blow lands: 21, 22, 24, 25, 26

Impale   (162 frames)
    Charge attack 2, Gungnir Impale
    she blinks to the enemy: 6; a blow lands: 18, 52

Slam   (240 frames)
    Charge attack 3, Gungnir Slam
    she takes off: 14; the spear appears: 33; time waits here while the player aims: 57; she dives: 63; the
    spear lands: 72; a blow lands: 76, 84

Aim   (144 frames, loops)
    What she does in the air while the player aims (charge attack 3 and Skyfall Gungnir)

Rend   (198 frames)
    Dash attack
    a blow lands: 19, 42

Tether   (198 frames)
    Jump attack
    the string flies: 15; it pulls them up: 25; she brings them down: 60; a blow lands: 68

Guard   (174 frames)
    Power retreat shot, Charisma Guard
    a blow lands: 51

Heart   (168 frames)
    Retreat shot, Heartbreak Wave
    her hands meet: 28; the wave flies: 52

Bite   (228 frames)
    Grab skill, Vampire's Bite
    the string flies: 10; it pulls them to her: 18; a blow lands: 28, 48, 60, 73, 85, 125; she lets go with
    her teeth: 94; her fist closes: 119

Arrows   (138 frames)
    Charged barrage 1, Converging Arrows
    the arrows appear: 13; her arm drops, they fly: 54

Castle   (270 frames)
    Charged barrage 2, Nightless Castle
    she is in the sky: 14; the cross opens: 63; a blow lands: 64, 70, 78, 86, 93, 100, 108, 116, 123, 130,
    138, 146, 154; she is down again: 168

Wings   (186 frames)
    Special skill, Scarlet Wings
    a blow lands: 79

Demon   (216 frames)
    Special skill with full Blood, Speeding Demon
    the running begins. This part up to 1.30 is repeated: 42; the running ends: 78; she stops: 94; the web
    tears: 114

Moon   (222 frames)
    Ultimate, and Piercing Gungnir
    the moon rises: 10; the spear appears: 36; she throws it: 73

Skyfall   (216 frames)
    Ultimate, Skyfall Gungnir
    she takes off: 14; the spear appears: 33; time waits here while the player aims: 57; she throws it: 63;
    she is down again: 144

Idle_Loop   (180 frames, loops)
    Not used at the moment: standing, walking and sitting is the game's own

```
