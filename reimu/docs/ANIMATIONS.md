# Changing Reimu's animations

Paths start at `mod/ReimuHakurei/`.

```
REIMU HAKUREI - HOW TO REPLACE THE ANIMATIONS WITH BLENDER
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

Only publish animations that you made yourself or have permission to use.


THE LIST
Frames at 60 per second. In brackets: where one string of the basic attack begins and ends.

Combo   (306 frames)
    Fist and Rod, the basic attack: all 5 strings in one animation. The 5th is Twin Palms
    strings: 1 [0-32], 2 [40-70], 3 [72-103], 4 [106-170], 5 [173-303]
    string 1 hits: 24; string 2 hits: 59; string 3 hits: 91; she throws the rod: 126; string 5 hits: 204

Combo_Air   (306 frames)
    The same while floating
    strings: 1 [0-32], 2 [40-70], 3 [72-103], 4 [106-170], 5 [173-303]
    string 1 hits: 24; string 2 hits: 59; string 3 hits: 91; she throws the rod: 126; string 5 hits: 204

Dash_Palm   (108 frames)
    Yin-Yang Palm, the dash attack
    a blow lands: 17

Dash_Air   (108 frames)
    Yin-Yang Palm while floating
    a blow lands: 17

Jump_Dropkick   (105 frames)
    Descending Kick, the jump attack
    a blow lands: 30

Charge_Hold_Loop   (96 frames, loops)
    While a charge attack is held

Float_Hold_Loop   (96 frames, loops)
    The same while floating

Charge_1   (87 frames)
    Charge attack level 1, begins Row Volley
    the volley begins: 20

Charge_2   (108 frames)
    Charge attack level 2, begins Fan Volley
    the volley begins: 35

Float_Charge   (72 frames)
    Both charge attacks while floating
    the volley begins: 19

Retreat_Barrier   (117 frames)
    Guarding Barrier, the retreat shot
    she leaps back: 3; the barrier stands: 46

Retreat_Orbs   (126 frames)
    Twin Yin-Yang Orbs, the powerful retreat shot
    she leaps back: 3; the orbs fly: 49

Grapple   (118 frames)
    Extermination Tag, the grab
    a blow lands: 32, 60

Grapple_Air   (118 frames)
    Grab skill while floating
    a blow lands: 32, 60

Float_Rise   (90 frames)
    Barrier Flight, the special skill: five barriers, and up she goes
    from here on she floats: 20

Float_Shove   (78 frames)
    Special skill again while floating
    the barriers fly: 17

Float_Loop   (192 frames, loops)
    Floating on the spot

Float_Move_Loop   (96 frames, loops)
    Floating forwards

Float_Sprint_Loop   (72 frames, loops)
    Floating forwards, fast

Float_Dash   (78 frames)
    Dodging while floating

Float_Land   (57 frames)
    She comes down

Float_Needles   (75 frames)
    Persuasion Needles
    the first needles fly: 15; the second needles fly: 27

Dodge_Left_1   (42 frames, loops)
    Evading a shot to her left. Added on top of whatever she is doing

Dodge_Left_2   (42 frames, loops)
    Evading to her left, the other way of doing it

Dodge_Right_1   (42 frames, loops)
    Evading a shot to her right. Added on top of whatever she is doing

Dodge_Right_2   (42 frames, loops)
    Evading to her right, the other way of doing it

Barrage_Point   (144 frames, loops)
    Barrage attack: her arms while she runs about. Only the upper body counts

T_Orb   (234 frames)
    Ultimate, Great Yin-Yang Orb
    the orb begins to grow: 43; she throws it: 136

T_Orb_Air   (234 frames)
    The same while floating
    the orb begins to grow: 43; she throws it: 136

T_Orbs   (129 frames)
    Ultimate: eight orbs
    the orbs appear: 50

T_Orbs_Air   (129 frames)
    The same while floating
    the orbs appear: 50

T_Heaven   (240 frames)
    Ultimate: Fantasy Heaven

Idle_Loop   (168 frames, loops)
    How she holds the rod. Standing, walking and sitting is the game's own

```
