# Changing Sakuya's animations

Paths start at `mod/SakuyaIzayoi/`.

```
SAKUYA IZAYOI - HOW TO REPLACE THE ANIMATIONS WITH BLENDER
==========================================================

All of her animations are in the folder "original" next to this file, one file for each. Leave that folder as it is.
A file with the same name NEXT to that folder takes the place of the original. You need Blender (free, blender.org), version 4.0 or newer.


ONCE: GET THE ADD-ON INTO BLENDER
1. Open Blender. Menu Edit > Preferences > Add-ons.
2. Click the small arrow at the top right > Install from Disk (in Blender 4.0 and 4.1: the button Install).
3. Choose "dystopian_animations.py" in the folder "Blender add-on" next to this file, and tick its box if it is not ticked.
4. Close the preferences. Move the mouse over the 3D view and press N. There is a tab called "Dystopian".


CHANGE AN ANIMATION
1. In that tab click "Open an animation" and choose a file in the folder "original", for example Charge_1.anim.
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
- What your skeleton does not have goes on as in the original.

IT DOES NOT WORK?
Open Player.log, in C:\Users\(you)\AppData\LocalLow\DefaultCompany\Touhou Dystopian, and search for "animations:". It names every file
of yours that is used, and says what is wrong with the others. She keeps the original then.

BEFORE AN UPDATE OF THE MOD
Keep a copy of your files. An update from the Workshop can replace this folder.

The animations that come with this mod are handmade. Only publish animations that you made yourself or have
permission to use.

THE LIST
Frames at 60 per second. In brackets: where one string of the basic attack begins and ends.

Combo   (172 frames)
    Silver Waltz, the basic attack: all 6 strings in one animation
    strings: 1 [0-20], 2 [19-37], 3 [36-52], 4 [51-71], 5 [73-113], 6 [113-172]
    string 1 hits: 11; string 2 hits: 28; string 3 hits: 44; string 4 hits: 58, 68; string 5 hits: 90, 107;
    string 6 hits: 134

Dash_Stab   (59 frames)
    Wrenching Stab, the dash attack
    a blow lands: 10, 17; her daggers stay in them: 21

Jump_Spin   (89 frames)
    Spinning Crescent, the jump attack
    a blow lands: 9, 16, 23, 27, 36

Charge_Hold_Loop   (84 frames, loops)
    While a charge attack is held

Charge_1   (56 frames)
    Answering Cleave, charge attack 1. The barrage answers when it hits
    a blow lands: 15

Charge_2   (71 frames)
    Lunging Cleave, charge attack 2. Three daggers stay in them when it hits
    a blow lands: 23

Charge_3   (87 frames)
    Night Mist Rush, charge attack 3. Five daggers stay in them when it hits
    the trail of knives begins: 8; a blow lands: 17, 23; the knives fly: 41

Grapple   (128 frames)
    Seven Slices, the grab skill
    a blow lands: 38, 44, 50, 56, 61, 68, 83; she stands before them: 87

Retreat_Parry   (156 frames)
    Fan of Knives, the retreat shot, and the parry after it (Parrying Maid)
    five knives fly: 18; the parry opens: 38

Parry_Counter   (42 frames)
    The cut after a parry
    a blow lands: 14

Command_Loop   (72 frames, loops)
    Barrage attack: her arms while she runs about. Only the upper body counts

Retreat_Volley   (112 frames)
    Twelve-Knife Circle, the power retreat shot
    the first of the twelve knives appear: 36; they fly: 60; with "Parrying Maid" she goes on into the parry
    of Retreat_Parry here: 71

E_Snap   (97 frames)
    Special skill, Luna Clock
    the ring of knives begins: 6; she snaps her fingers, and it closes: 50

E_Vanish   (8 frames)
    Special skill, Luna Clock V2: she vanishes

E_Release   (134 frames)
    Special skill, Luna Clock V2: she appears again and lets the knives go
    the knives fly: 50

E_Throw   (97 frames)
    Special skill, Lightspeed Ricochet
    the knife leaves her right hand: 28

T_Time_Stop   (93 frames)
    The World and the other ultimates
    time stops, or slows down: 36

Idle_Loop   (120 frames, loops)
    Standing for a moment after an attack. All other standing, walking and sitting is the game's own

```
