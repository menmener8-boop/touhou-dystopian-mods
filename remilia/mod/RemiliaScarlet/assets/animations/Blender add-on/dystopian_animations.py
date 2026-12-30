"""Look at, change and replace the animations of the Touhou Dystopian character mods, in Blender.

    In Blender:   Edit > Preferences > Add-ons > Install from Disk, choose this file, tick it.
                  In the 3D view press N. The tab is called "Dystopian".

It opens the .anim files of a mod, on a skeleton of its own or on a model that you have imported, and saves them again for the game.
The guide lies in the animation folder of every mod: HOW TO REPLACE ANIMATIONS.txt

Without Blender this file can still be imported. Then it only reads and writes .anim files.
"""

import json
import math
import os
import struct
from collections import OrderedDict

import numpy as np

try:
    import bpy
    from mathutils import Matrix, Quaternion, Vector
except ImportError:
    bpy = None

bl_info = {
    "name": "Animations for Touhou Dystopian characters",
    "author": "the makers of the Sakuya, Reimu and Remilia mods",
    "version": (2, 0, 0),
    "blender": (4, 0, 0),
    "location": "3D view > N > Dystopian",
    "description": "Open, change and replace the animations of the character mods",
    "category": "Animation",
}

FPS = 60
TRAVEL_SMOOTHING = 0.04  # seconds
FINGERS = ("Index", "Middle", "Ring", "Little", "Thumb")

# ------------------------------------------------------------------ the skeleton that is used when nothing else is said
# name: (parent, place in the T-pose). In metres, y up, she looks along +z and has her left on +x.

BONES = OrderedDict()


def _skeleton():
    def bone(name, parent, x, y, z):
        BONES[name] = (parent, (x, y, z))

    bone("hips", None, 0, 0.92, 0)
    bone("spine", "hips", 0, 1.00, 0)
    bone("chest", "spine", 0, 1.10, 0)
    bone("upperChest", "chest", 0, 1.21, -0.005)
    bone("neck", "upperChest", 0, 1.36, -0.01)
    bone("head", "neck", 0, 1.43, 0)
    for s, k in (("left", 1), ("right", -1)):
        bone(s + "Shoulder", "upperChest", 0.03 * k, 1.325, -0.01)
        bone(s + "UpperArm", s + "Shoulder", 0.135 * k, 1.325, -0.01)
        bone(s + "LowerArm", s + "UpperArm", 0.375 * k, 1.325, -0.01)
        bone(s + "Hand", s + "LowerArm", 0.60 * k, 1.325, -0.01)
        bone(s + "UpperLeg", "hips", 0.075 * k, 0.88, 0)
        bone(s + "LowerLeg", s + "UpperLeg", 0.075 * k, 0.49, 0.005)
        bone(s + "Foot", s + "LowerLeg", 0.075 * k, 0.085, -0.015)
        bone(s + "Toes", s + "Foot", 0.075 * k, 0.02, 0.10)
        for finger, z, length in (("Index", 0.028, 0.034), ("Middle", 0.008, 0.037), ("Ring", -0.012, 0.034), ("Little", -0.030, 0.027)):
            x, parent = 0.685, s + "Hand"
            for part in ("Proximal", "Intermediate", "Distal"):
                bone(s + finger + part, parent, x * k, 1.325, z - 0.01)
                parent = s + finger + part
                x += length * (1 if part == "Proximal" else 0.7)
        bone(s + "ThumbMetacarpal", s + "Hand", 0.62 * k, 1.315, 0.012)
        bone(s + "ThumbProximal", s + "ThumbMetacarpal", 0.645 * k, 1.312, 0.036)
        bone(s + "ThumbDistal", s + "ThumbProximal", 0.668 * k, 1.310, 0.054)


_skeleton()
BONE_ORDER, MOVING, STILL, STANDING_HIPS = [], [], [], 0.0


def use_layout(bones, still):
    """Every character has proportions of her own, and some have wings. From here on everything is about this one.

    bones   name -> (parent, place in the T-pose)
    still   names of the bones that keep one pose for a whole animation
    """
    global BONES, BONE_ORDER, MOVING, STILL, STANDING_HIPS
    BONES = OrderedDict((b, (p, tuple(at))) for b, (p, at) in bones.items())
    BONE_ORDER = list(BONES)
    STILL = [i for i, b in enumerate(BONE_ORDER) if b in still]
    MOVING = [i for i in range(len(BONE_ORDER)) if i not in STILL]
    STANDING_HIPS = BONES["hips"][1][1]


def layout():
    return BONES, [BONE_ORDER[i] for i in STILL]


STANDARD = OrderedDict(BONES), [b for b in BONES if any(f in b for f in FINGERS)]
use_layout(*STANDARD)


# ------------------------------------------------------------------ the file


class Clip:
    """One move, in Unity's axes, exactly as it is in the file."""

    def __init__(self, name, loop, travel, hips, rotations, fingers):
        self.name = name
        self.loop = loop
        self.travel = travel  # n x 2, float32
        self.hips = hips  # n x 3, float32
        self.rotations = rotations  # n x moving bones x 4, int16
        self.fingers = fingers  # other bones x 4, int16

    @property
    def seconds(self):
        return (len(self.hips) - 1) / FPS


def _places():
    return [np.array([-round(x, 4), round(y, 4), round(z, 4)], "<f4") for _, (x, y, z) in BONES.values()]


def read_file(path):
    """The skeleton (see use_layout) and name -> Clip, in the order of the file."""
    with open(path, "rb") as f:
        data = f.read()
    at = 0

    def take(form):
        nonlocal at
        values = struct.unpack_from("<" + form, data, at)
        at += struct.calcsize("<" + form)
        return values

    def text():
        nonlocal at
        n = data[at]
        at += 1 + n
        return data[at - n : at].decode()

    def array(kind, *shape):
        nonlocal at
        n = int(np.prod(shape))
        values = np.frombuffer(data, kind, n, at).reshape(shape).copy()
        at += values.nbytes
        return values

    if data[:4] != b"SKY1":
        raise ValueError(os.path.basename(path) + " is not an animation file of these mods")
    at = 4
    count, moving, clips_in_it = take("iii")
    names, parents, places = [], [], []
    for _ in range(count):
        names.append(text())
        parent, x, y, z = take("b3f")
        parents.append(parent)
        places.append((-round(x, 5), round(y, 5), round(z, 5)))
    order = list(data[at : at + count])
    at += count
    if "hips" not in names or sorted(order) != list(range(count)):
        raise ValueError(os.path.basename(path) + " is damaged")
    bones = OrderedDict((n, (names[p] if p >= 0 else None, at_)) for n, p, at_ in zip(names, parents, places))
    # in the file the bones that move may stand in any order; here they stand as in the skeleton
    shuffle_moving, shuffle_still = np.argsort(order[:moving]), np.argsort(order[moving:])
    clips = OrderedDict()
    for _ in range(clips_in_it):
        name = text()
        loop, n = take("ii")
        travel, hips = array("<f4", n, 2), array("<f4", n, 3)
        rotations, still = array("<i2", n, moving, 4), array("<i2", count - moving, 4)
        clips[name] = Clip(name, bool(loop), travel, hips, rotations[:, shuffle_moving], still[shuffle_still] if len(still) else still)
    return (bones, [names[i] for i in order[moving:]]), clips


def _same_layout(a, b):
    near = lambda p, q: max(abs(x - y) for x, y in zip(p, q)) < 1e-3
    return list(a[0]) == list(b[0]) and set(a[1]) == set(b[1]) and all(a[0][n][0] == b[0][n][0] and near(a[0][n][1], b[0][n][1]) for n in a[0])


def read_moves(path):
    """name -> Clip. Only out of a file that was made for the skeleton in use."""
    theirs, clips = read_file(path)
    if not _same_layout(theirs, layout()):
        raise ValueError(os.path.basename(path) + " was made for another skeleton")
    return clips


def write_moves(path, clips):
    def text(s):
        s = s.encode()
        if len(s) > 127:
            raise ValueError("the name of a move is too long: " + s.decode())
        return struct.pack("<B", len(s)) + s

    out = [b"SKY1" + struct.pack("<iii", len(BONE_ORDER), len(MOVING), len(clips))]
    for (name, (parent, _)), place in zip(BONES.items(), _places()):
        out.append(text(name) + struct.pack("<b", BONE_ORDER.index(parent) if parent else -1) + place.tobytes())
    out.append(bytes(MOVING) + bytes(STILL))
    for clip in clips.values():
        out.append(text(clip.name) + struct.pack("<ii", int(clip.loop), len(clip.hips)))
        for part, kind in ((clip.travel, "<f4"), (clip.hips, "<f4"), (clip.rotations, "<i2"), (clip.fingers, "<i2")):
            out.append(np.asarray(part).astype(kind).tobytes())

    # all or nothing: a file that is half written would take every move with it
    half = path + ".part"
    with open(half, "wb") as f:
        f.write(b"".join(out))
    os.replace(half, path)


def add_moves(path, new):
    """Puts moves into a file. One of the same name is replaced, everything else stays as it is."""
    new = list(new)
    clips = OrderedDict()
    if os.path.exists(path):
        theirs, old = read_file(path)
        if not _same_layout(theirs, layout()):
            kept = set(old) - {c.name for c in new}
            if kept:
                raise ValueError(f"{os.path.basename(path)} was made for another skeleton and also holds {', '.join(sorted(kept))}. Choose another name")
        else:
            clips = old
    for clip in new:
        clips[clip.name] = clip
    write_moves(path, clips)
    return clips


def smooth(x):
    """Gaussian, with the ends continued by their own mirror image so that they stay where they are."""
    n = 20
    k = np.arange(-n, n + 1)
    kernel = np.exp(-k * k / (2 * (TRAVEL_SMOOTHING * FPS) ** 2))
    kernel /= kernel.sum()
    if len(x) > n + 2:
        padded = np.concatenate([2 * x[0] - x[n:0:-1], x, 2 * x[-1] - x[-2 : -n - 2 : -1]])
    else:
        padded = np.pad(x, (n, n), mode="edge")
    return np.convolve(padded, kernel, "valid")


def make_clip(name, loop, hips, rotations, fingers, way=None):
    """From positions and quaternions (x, y, z, w) in Unity's axes. way: how she gets along, if it is known, already taken off the hips."""
    # the way over the ground is kept apart, so that the game can stretch it to reach an enemy
    hips = np.array(hips, float)
    travel = np.zeros_like(hips)
    if way is not None:
        travel[:, 0], travel[:, 2] = np.array(way, float).T
        hips = hips + travel
    elif not loop:
        for axis in (0, 2):
            path = smooth(hips[:, axis])
            travel[:, axis] = path - path[0]

    def short(q):
        q = np.array(q, float).reshape(np.shape(q) if np.size(q) else (0, 4))
        return np.round(q / np.linalg.norm(q, axis=-1, keepdims=True) * 32767).astype("<i2")

    return Clip(name, loop, travel[:, [0, 2]].astype("<f4"), (hips - travel).astype("<f4"), short(rotations), short(fingers))


# ------------------------------------------------------------------ which bone is which on a skeleton of somebody else

NEEDED = ["hips", "spine", "head"] + [
    s + b for s in ("left", "right") for b in ("UpperArm", "LowerArm", "Hand", "UpperLeg", "LowerLeg", "Foot")
]

_BODY = {
    "hips": ("hips", "pelvis"),
    "spine": ("spine",),
    "chest": ("chest", "spine1"),
    "upperChest": ("upperchest", "spine2"),
    "neck": ("neck",),
    "head": ("head",),
}
_LIMB = {
    "Shoulder": ("shoulder", "clavicle"),
    "UpperArm": ("upperarm", "arm"),
    "LowerArm": ("lowerarm", "forearm"),
    "Hand": ("hand", "wrist"),
    "UpperLeg": ("upperleg", "upleg", "thigh"),
    "LowerLeg": ("lowerleg", "leg", "shin", "calf"),
    "Foot": ("foot", "ankle"),
    "Toes": ("toes", "toebase", "toe"),
}
for _finger in FINGERS:
    _parts = ("Metacarpal", "Proximal", "Distal") if _finger == "Thumb" else ("Proximal", "Intermediate", "Distal")
    for _n, _part in enumerate(_parts, 1):
        _LIMB[_finger + _part] = tuple(
            word.lower()
            for f in ((_finger, "Pinky") if _finger == "Little" else (_finger,))
            for word in (f + _part, f"{f}{_n}", f"hand{f}{_n}")
        )


def _side_and_word(name):
    """'mixamorig:LeftForeArm', 'J_Bip_L_LowerArm', 'forearm.L', 'leftLowerArm'  ->  'left', 'forearm' or 'lowerarm'"""
    word = name.split(":")[-1]
    for start in ("J_Bip_", "J_Sec_", "Bip01_", "Bip001_"):
        if word.startswith(start):
            word = word[len(start) :]
    low = word.lower()
    if low.startswith("c_"):
        return "", low[2:].replace("_", "")
    for side, letter in (("left", "l"), ("right", "r")):
        for mark in (side, letter + "_", letter + "."):
            if low.startswith(mark):
                return side, low[len(mark) :].strip("_. ").replace("_", "").replace(".", "")
        for mark in ("_" + side, "." + side, "_" + letter, "." + letter, side):
            if low.endswith(mark):
                return side, low[: -len(mark)].strip("_. ").replace("_", "").replace(".", "")
    return "", low.replace("_", "").replace(".", "")


def match_bones(names):
    """our name -> the name on that skeleton, for as many as can be told"""
    found = {}
    known = {(_side_and_word(n)): n for n in reversed(list(names))}
    for ours, words in _BODY.items():
        for word in words:
            if ("", word) in known:
                found[ours] = known["", word]
                break
    for side in ("left", "right"):
        for ours, words in _LIMB.items():
            for word in words:
                if (side, word) in known:
                    found[side + ours] = known[side, word]
                    break
    return found


# ------------------------------------------------------------------ from here on Blender is needed

GOAL = "Goal"  # leftFootGoal: where the foot is to stand
AIM = "Aim"  # leftKneeAim: where the knee points
BLADE = (0.6392, 0.0, 0.769)  # where a dagger points in the left hand, in the axes of BONES
PALM = 0.075


def _to_blender(v):
    """From the axes of BONES. In Blender she looks along -y."""
    return Vector((v[0], -v[2], v[1]))


def _place_to_unity(v):
    return -v[0], v[2], -v[1]


def _turn_to_unity(q):
    return q.x, -q.z, q.y, q.w


def _place_from_unity(v):
    return Vector((-v[0], -v[2], v[1]))


def _turn_from_unity(q):
    return Quaternion((q[3], q[0], q[2], -q[1]))


def _is_ours(rig):
    return bool(rig and rig.type == "ARMATURE" and rig.get("dystopian"))


def remember_layout(rig):
    bones, still = layout()
    rig["dystopian_layout"] = json.dumps([[[b, p, list(at)] for b, (p, at) in bones.items()], still])


def use_layout_of(rig):
    text = rig.get("dystopian_layout")
    if text:
        bones, still = json.loads(text)
        use_layout(OrderedDict((b, (p, at)) for b, p, at in bones), still)
    else:
        use_layout(*STANDARD)


def leave_out_what_is_missing(found):
    """Wings, or fingers, that this skeleton does not have. The game keeps what the original does with them."""
    bones, still = layout()
    there = set(found)
    for name in reversed(list(bones)):
        if name in there and bones[name][0]:
            there.add(bones[name][0])
    use_layout(OrderedDict((b, v) for b, v in bones.items() if b in there), [b for b in still if b in there])


def _bone_map(rig):
    if _is_ours(rig):
        return {b: b for b in BONES}
    found = match_bones(b.name for b in rig.data.bones)
    # whatever cannot be told from the name can be said: a custom property on the pose bone
    for bone in rig.pose.bones:
        if bone.get("dystopian") in BONES:
            found[bone["dystopian"]] = bone.name
    return {ours: theirs for ours, theirs in found.items() if ours in BONES}


def play(rig, action):
    data = rig.animation_data or rig.animation_data_create()
    data.action = action
    # since 4.4 an action can hold movement for several objects, each in a slot of its own
    if action and getattr(data, "action_slot", 0) is None and len(data.action_suitable_slots):
        data.action_slot = data.action_suitable_slots[0]


class Problem(Exception):
    """Something the person animating can put right."""


class Reader:
    """Reads poses off a skeleton, whatever its proportions, the direction of its bones, its scale and its turn."""

    def __init__(self, rig):
        self.rig = rig
        self.map = _bone_map(rig)
        missing = [b for b in NEEDED if b not in self.map]
        if missing:
            raise Problem(
                "cannot find these bones: " + ", ".join(missing) + ". Give the right ones a custom property called 'dystopian' "
                "with that name as its value"
            )
        self.start = rig.matrix_world.copy()
        self.rest = {ours: self.start @ rig.data.bones[theirs].matrix_local for ours, theirs in self.map.items()}
        self.unturn = {ours: m.to_3x3().normalized().to_quaternion().inverted() for ours, m in self.rest.items()}
        self.check_t_pose()
        self.ground = self.start.translation.z
        self.scale = STANDING_HIPS / (self.rest["hips"].translation.z - self.ground)

    def check_t_pose(self):
        def way(a, b):
            return (self.rest[b].translation - self.rest[a].translation).normalized()

        if self.rest["hips"].translation.z - self.start.translation.z < 1e-4:
            raise Problem("the hips have to be above the origin of the skeleton, with the feet on the ground")
        for side, k in (("left", 1), ("right", -1)):
            if way(side + "UpperArm", side + "Hand").x * k < 0.96:
                raise Problem(
                    "the skeleton has to rest in a T-pose, looking along -Y, arms straight out to the sides. "
                    f"The {side} arm does not. Turn or re-pose it, and make that its rest pose (Pose > Apply > Apply Pose as Rest Pose)"
                )

    def read(self):
        """The hips, and the turn of every bone against its parent, both in Unity's axes."""
        now = self.rig.matrix_world
        world = {}
        for name, (parent, _) in BONES.items():
            if name in self.map:
                m = now @ self.rig.pose.bones[self.map[name]].matrix
                world[name] = m.to_3x3().normalized().to_quaternion() @ self.unturn[name]
            else:
                world[name] = world[parent] if parent else Quaternion()
        turns = [
            _turn_to_unity(world[b] if BONES[b][0] is None else world[BONES[b][0]].inverted() @ world[b]) for b in BONE_ORDER
        ]
        place = (now @ self.rig.pose.bones[self.map["hips"]].matrix).translation
        rest = self.rest["hips"].translation
        place = Vector((place.x - rest.x, place.y - rest.y, place.z - self.ground)) * self.scale
        return _place_to_unity(place), turns

    def way(self):
        """Where the bone called "travel" is, as the game wants it: to her right, and forwards."""
        at = self.rig.pose.bones[TRAVEL].matrix.translation
        return -at.x, -at.y


def is_loop(action):
    return action.name.endswith("_Loop") or bool(action.get("dystopian_loops")) or bool(getattr(action, "use_cyclic", False))


def record(context, rig, action):
    """Plays an action from beginning to end and returns it as a Clip."""
    use_layout_of(rig)
    if not _is_ours(rig):
        leave_out_what_is_missing(_bone_map(rig))
    scene = context.scene
    rate = scene.render.fps / scene.render.fps_base
    first, last = action.frame_range
    n = int(round((last - first) / rate * FPS)) + 1
    if n < 2:
        raise Problem(f"{action.name} is only one frame long")
    play(rig, action)

    def go_to(frame):
        whole = math.floor(frame + 1e-6)
        scene.frame_set(whole, subframe=min(max(frame - whole, 0.0), 0.999))

    go_to(first)
    reader = Reader(rig)
    hips, turns, way = [], [], []
    walks = _is_ours(rig) and TRAVEL in rig.pose.bones
    for i in range(n):
        go_to(first + i / FPS * rate)
        place, pose = reader.read()
        hips.append(place)
        turns.append(pose)
        if walks:
            way.append(reader.way())
    turns, hips, loop = np.array(turns), np.array(hips), is_loop(action)
    if walks and (action.get("dystopian_way") or np.ptp(way, 0).max() > 1e-4):
        hips[:, [0, 2]] -= way
    elif len(action.get("dystopian_way_was", ())) == 2 * n:
        # opened on a skeleton that has no bone for it
        way = np.array(action["dystopian_way_was"], float).reshape(n, 2)
        hips[:, [0, 2]] -= way
    else:
        way = None
    return make_clip(action.name, loop, hips, turns[:, MOVING], turns[0, STILL], way)


def _turned(clip):
    """By how many degrees each bone turns from one frame to the next."""
    q = clip.rotations / 32767.0
    return np.degrees(2 * np.arccos(np.clip(np.abs((q[1:] * q[:-1]).sum(-1)), 0, 1)))


def original_of(path, name):
    """The original of this animation, if it lies where it should."""
    folder = os.path.dirname(os.path.abspath(path))
    try:
        return read_file(os.path.join(folder, ORIGINAL, name + ".anim"))[1].get(name)
    except (OSError, ValueError, struct.error, IndexError):
        return None


def describe(clip, action, rate, original=None):
    """What is worth knowing about a move, for the move book and for a second look."""
    lines = [f"{clip.name}: {clip.seconds:.3f} s, travels {clip.travel[-1][1]:.2f} m" + (", loops" if clip.loop else "")]
    for marker in sorted(action.pose_markers, key=lambda m: m.frame):
        lines.append(f"    {(marker.frame - action.frame_range[0]) / rate:.3f} s  {marker.name}")
    q = clip.rotations / 32767.0
    turn = _turned(clip)
    # a blow is fast and may be. What looks wrong is a joint that is still, leaps, and is still again
    leap = turn.copy()
    leap[1:] = np.minimum(leap[1:], np.abs(turn[1:] - turn[:-1]))
    leap[:-1] = np.minimum(leap[:-1], np.abs(turn[:-1] - turn[1:]))
    if len(leap) > 2 and leap.max() > max(15, 5 + _turned(original).max() if original else 0):
        frame, bone = np.unravel_index(leap.argmax(), leap.shape)
        lines.append(f"    look again at {frame / FPS:.3f} s: {BONE_ORDER[MOVING[bone]]} leaps by {turn[frame, bone]:.0f} degrees in one frame")
    if clip.loop:
        gap = np.degrees(2 * np.arccos(np.clip(np.abs((q[0] * q[-1]).sum(-1)), 0, 1)))
        if gap.max() > 3:
            lines.append(f"    the end does not meet the beginning: {BONE_ORDER[MOVING[int(gap.argmax())]]} is {gap.max():.0f} degrees off")
    return lines


# ---- a skeleton to animate

TRAVEL = "travel"  # where she goes: the hips hang on it
ORIGINAL = "original"  # the folder with what the mod brings along
MOMENTS = "moments.ini"
GRIP = dict(Index=(62, 78, 45), Middle=(72, 82, 45), Ring=(76, 82, 45), Little=(80, 82, 45))
_THICK = {
    "hips": 0.105, "spine": 0.09, "chest": 0.10, "upperChest": 0.105, "neck": 0.035, "head": 0.09, "Shoulder": 0.035,
    "UpperArm": 0.034, "LowerArm": 0.029, "Hand": 0.026, "UpperLeg": 0.058, "LowerLeg": 0.042, "Foot": 0.034, "Toes": 0.03,
}  # fmt: skip


def _tail_of(name):
    place = Vector(BONES[name][1])
    side = "left" if name.startswith("left") else "right"
    to = {
        "hips": "spine", "spine": "chest", "chest": "upperChest", "upperChest": "neck", "neck": "head",
        side + "Shoulder": side + "UpperArm", side + "UpperArm": side + "LowerArm", side + "LowerArm": side + "Hand",
        side + "Hand": side + "MiddleProximal", side + "UpperLeg": side + "LowerLeg", side + "LowerLeg": side + "Foot",
        side + "Foot": side + "Toes",
    }.get(name)  # fmt: skip
    if to:
        return Vector(BONES[to][1])
    if name == "head":
        return place + Vector((0, 0.17, 0))
    if name.endswith("Toes"):
        return place + Vector((0, 0, 0.06))
    child = next((c for c, (p, _) in BONES.items() if p == name), None)
    if child:
        return Vector(BONES[child][1])
    return place + (place - Vector(BONES[BONES[name][0]][1])).normalized() * 0.02


def _link(context, thing):
    context.collection.objects.link(thing)
    return thing


def _colour(name, rgb):
    material = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    material.diffuse_color = (*rgb, 1)
    return material


def make_skeleton(context, name="Skeleton"):
    if context.object and context.object.mode != "OBJECT":
        bpy.ops.object.mode_set(mode="OBJECT")
    data = bpy.data.armatures.new(name)
    rig = _link(context, bpy.data.objects.new(name, data))
    rig["dystopian"] = 1
    remember_layout(rig)
    rig.show_in_front = True
    data.display_type = "STICK"
    context.view_layer.objects.active = rig
    bpy.ops.object.mode_set(mode="EDIT")
    for bone, (parent, place) in BONES.items():
        b = data.edit_bones.new(bone)
        b.head, b.tail = _to_blender(place), _to_blender(_tail_of(bone))
        b.parent = data.edit_bones[parent] if parent else None
    way = data.edit_bones.new(TRAVEL)
    way.head, way.tail = Vector((0, 0, 0)), Vector((0, -0.35, 0))
    way.use_deform = False
    data.edit_bones["hips"].parent = way
    for side in ("left", "right"):
        # knees bend about the bones' x axis, or the solver would not know which way
        for part in ("UpperLeg", "LowerLeg"):
            data.edit_bones[side + part].align_roll(Vector((0, -1, 0)))
        foot = data.edit_bones.new(side + "Foot" + GOAL)
        foot.head, foot.tail = data.edit_bones[side + "Foot"].head, data.edit_bones[side + "Foot"].tail
        foot.roll = data.edit_bones[side + "Foot"].roll
        knee = data.edit_bones.new(side + "Knee" + AIM)
        knee.head = data.edit_bones[side + "LowerLeg"].head + Vector((0, -0.6, 0))
        knee.tail = knee.head + Vector((0, -0.08, 0))
        for b in (foot, knee):
            b.use_deform = False
    bpy.ops.object.mode_set(mode="OBJECT")
    for bone in rig.pose.bones:
        bone.rotation_mode = "QUATERNION"
    for side in ("left", "right"):
        solver = rig.pose.bones[side + "LowerLeg"].constraints.new("IK")
        solver.name = "stand"
        solver.target = solver.pole_target = rig
        solver.subtarget, solver.pole_subtarget = side + "Foot" + GOAL, side + "Knee" + AIM
        solver.chain_count = 2
        solver.use_stretch = False
        _find_pole_angle(context, rig, side, solver)
        turn = rig.pose.bones[side + "Foot"].constraints.new("COPY_ROTATION")
        turn.name = "stand"
        turn.target, turn.subtarget = rig, side + "Foot" + GOAL
    _body(context, rig)
    if STILL:
        # hands that are closed for a whole animation hold something
        for side in ("left", "right"):
            _dagger(context, rig, side)
    hold_grip(rig)
    for thing in context.selected_objects:
        thing.select_set(False)
    rig.select_set(True)
    context.view_layer.update()
    return rig


def _find_pole_angle(context, rig, side, solver):
    """What the angle has to be depends on how the bones are turned. The right one leaves the resting leg where it is."""
    bone = rig.pose.bones[side + "UpperLeg"]
    rest = rig.data.bones[bone.name].matrix_local.to_quaternion()
    best = None
    for degrees in (0, 90, 180, -90):
        solver.pole_angle = math.radians(degrees)
        context.view_layer.update()
        off = bone.matrix.to_quaternion().rotation_difference(rest).angle
        off = min(off, 2 * math.pi - off)
        if best is None or off < best[0]:
            best = off, solver.pole_angle
    solver.pole_angle = best[1]


def _body(context, rig):
    """A mannequin of plain blocks. Enough to see whether an arm goes through the chest."""
    points, faces, groups = [], [], {}
    for name in BONE_ORDER:
        thick = _THICK.get(name) or _THICK.get(name.replace("left", "").replace("right", "")) or 0.009
        a, b = _to_blender(BONES[name][1]), _to_blender(_tail_of(name))
        along = (b - a).normalized()
        wide = Vector((1, 0, 0)) if abs(along.x) < 0.9 else Vector((0, 1, 0))
        wide = (wide - along * wide.dot(along)).normalized()
        deep = along.cross(wide)
        flat = 0.68 if name in ("hips", "spine", "chest", "upperChest") else 1
        first = len(points)
        for where, k in ((a, 0.8), (a.lerp(b, 0.3), 1), (b, 0.72)):
            for i in range(8):
                turn = math.tau * (i + 0.5) / 8
                points.append(where + (wide * math.cos(turn) + deep * math.sin(turn) * flat) * thick * k)
        for ring in (0, 8):
            for i in range(8):
                j = (i + 1) % 8
                faces.append((first + ring + i, first + ring + j, first + ring + 8 + j, first + ring + 8 + i))
        faces.append(tuple(first + 7 - i for i in range(8)))
        faces.append(tuple(first + 16 + i for i in range(8)))
        groups[name] = list(range(first, first + 24))
    mesh = bpy.data.meshes.new("Mannequin")
    mesh.from_pydata(points, [], faces)
    mesh.materials.append(_colour("Mannequin", (0.35, 0.42, 0.6)))
    body = _link(context, bpy.data.objects.new("Mannequin", mesh))
    for name, members in groups.items():
        body.vertex_groups.new(name=name).add(members, 1, "REPLACE")
    body.parent = rig
    body.modifiers.new("Skeleton", "ARMATURE").object = rig
    body.hide_select = True


def _dagger(context, rig, side):
    k = 1 if side == "left" else -1
    grip = _to_blender(BONES[side + "Hand"][1]) + _to_blender((PALM * k, -0.01, 0))
    along = _to_blender((BLADE[0] * k, BLADE[1], BLADE[2])).normalized()
    up = Vector((0, 0, 1))
    wide = along.cross(up).normalized()
    points = [
        grip - along * 0.05 - up * 0.008, grip - along * 0.05 + up * 0.008, grip + along * 0.03 - up * 0.02, grip + along * 0.03 + up * 0.02,
        grip + along * 0.21 - up * 0.012, grip + along * 0.21 + up * 0.012, grip + along * 0.27,
        grip + along * 0.03 + wide * 0.005, grip + along * 0.03 - wide * 0.005,
    ]  # fmt: skip
    mesh = bpy.data.meshes.new(side + " dagger")
    mesh.from_pydata(
        points, [], [(0, 2, 7, 3, 1), (1, 3, 8, 2, 0), (2, 4, 6, 5, 3, 7), (3, 5, 6, 4, 2, 8)]
    )  # fmt: skip
    mesh.materials.append(_colour("Dagger", (0.85, 0.9, 1)))
    dagger = _link(context, bpy.data.objects.new(side + " dagger", mesh))
    dagger.vertex_groups.new(name=side + "Hand").add(range(len(points)), 1, "REPLACE")
    dagger.parent = rig
    dagger.modifiers.new("Skeleton", "ARMATURE").object = rig
    dagger.hide_select = True


# ---- posing, as the example and the opening of files do it


def _turn_bone(rig, name, turn):
    """turn: against the parent, measured in the upright axes of the T-pose, just as the file has it."""
    rest = rig.data.bones[name].matrix_local.to_quaternion()
    rig.pose.bones[name].rotation_quaternion = rest.inverted() @ turn @ rest


def _move_bone(rig, name, by):
    rig.pose.bones[name].location = rig.data.bones[name].matrix_local.to_quaternion().inverted() @ Vector(by)


def _about(axis, degrees):
    return Quaternion(axis, math.radians(degrees))


def hold_grip(rig):
    """Fingers round a handle. The file keeps one pose of the fingers for a whole move: that of its first frame."""
    for side, k in (("left", 1), ("right", -1)):
        for finger, angles in GRIP.items():
            for part, angle in zip(("Proximal", "Intermediate", "Distal"), angles):
                _turn_bone(rig, side + finger + part, _about((0, 1, 0), angle * k))
        _turn_bone(rig, side + "ThumbMetacarpal", _about((0, 1, 0), 28 * k) @ _about((0, 0, 1), -18 * k))
        _turn_bone(rig, side + "ThumbProximal", _about((0, 0, 1), -28 * k))
        _turn_bone(rig, side + "ThumbDistal", _about((0, 0, 1), -38 * k))


def _feet_are_held(rig, held):
    for side in ("left", "right"):
        for bone in (side + "LowerLeg", side + "Foot"):
            rig.pose.bones[bone].constraints["stand"].influence = 1.0 if held else 0.0


def _key(rig, frame, bones=None):
    for bone in rig.pose.bones:
        if bones and bone.name not in bones:
            continue
        bone.keyframe_insert("rotation_quaternion", frame=frame)
        if bone.name in ("hips", TRAVEL) or bone.name.endswith((GOAL, AIM)):
            bone.keyframe_insert("location", frame=frame)


def _key_feet_held(rig, held, frame):
    # said in every move, or a move would inherit it from the one that was looked at before
    _feet_are_held(rig, held)
    for side in ("left", "right"):
        for bone in (side + "LowerLeg", side + "Foot"):
            rig.pose.bones[bone].constraints["stand"].keyframe_insert("influence", frame=frame)


def _new_action(rig, name):
    action = bpy.data.actions.new(name)
    action.use_fake_user = True
    play(rig, action)
    return action


def pose(rig, hips=(0, 0, 0), turn=0, lean=0, chest=(0, 0), look=0, right=None, left=None, feet=None):
    """One pose of the example. Directions are as she sees them: (to her left, forwards, up). Angles are in degrees.

    right, left     where the upper arm, the forearm and the blade point
    feet            left and right: (to her left, forwards, up, turned to her left)
    """

    def seen(v):
        return Vector((v[0], -v[1], v[2])).normalized()

    up, side = (0, 0, 1), (1, 0, 0)
    world = {"hips": _about(up, turn) @ _about(side, lean)}
    _move_bone(rig, "hips", (hips[0], -hips[1], hips[2]))
    _turn_bone(rig, "hips", world["hips"])
    before = "hips"
    for name, share in (("spine", 0.3), ("chest", 0.35), ("upperChest", 0.35)):
        world[name] = world[before] @ _about(up, chest[0] * share) @ _about(side, chest[1] * share)
        _turn_bone(rig, name, world[before].inverted() @ world[name])
        before = name
    for name, share in (("neck", 0.4), ("head", 1.0)):
        world[name] = world["upperChest"].slerp(_about(up, look), share)
        _turn_bone(rig, name, world[before].inverted() @ world[name])
        before = name
    for arm, k, way in (("left", 1, left), ("right", -1, right)):
        before = "upperChest"
        _turn_bone(rig, arm + "Shoulder", Quaternion())
        for part, to in zip(("UpperArm", "LowerArm"), way):
            # the shortest way there from wherever the bone before it has already taken it
            already = world[before] @ Vector((k, 0, 0))
            world[arm] = already.rotation_difference(seen(to)) @ world[before]
            _turn_bone(rig, arm + part, world[before].inverted() @ world[arm])
            before = arm
            world[arm + part] = world[arm]
            before = arm + part
        blade = world[before] @ _to_blender((BLADE[0] * k, 0, BLADE[2]))
        bend = blade.rotation_difference(seen(way[2]))
        if bend.angle > math.radians(65):
            bend = Quaternion(bend.axis, math.radians(65))
        _turn_bone(rig, arm + "Hand", world[before].inverted() @ bend @ world[before])
    for foot, k, (x, forward, height, turned) in zip(("left", "right"), (1, -1), feet):
        rest = _to_blender(BONES[foot + "Foot"][1])
        there = Vector((x, -forward, rest.z + height))
        _move_bone(rig, foot + "Foot" + GOAL, there - rest)
        _turn_bone(rig, foot + "Foot" + GOAL, _about(up, turned))
        knee = _to_blender(BONES[foot + "LowerLeg"][1]) + Vector((0, -0.6, 0))
        aim = Vector((x, -forward, 0.5)) + _about(up, turned) @ Vector((0, -0.8, 0))
        _move_bone(rig, foot + "Knee" + AIM, aim - knee)


def stand(rig):
    """At rest, arms down. Every move begins somewhere, and most begin here."""
    pose(
        rig, hips=(0, 0, -0.012), look=0,
        left=((0.30, -0.02, -1), (0.16, 0.22, -1), (0.1, 1, -0.6)), right=((-0.30, -0.02, -1), (-0.16, 0.22, -1), (-0.1, 1, -0.6)),
        feet=((0.10, 0.02, 0, 12), (-0.10, -0.03, 0, -14)),
    )  # fmt: skip


def new_move(context, rig, name):
    action = _new_action(rig, name)
    stand(rig)
    hold_grip(rig)
    _key(rig, 0)
    _key_feet_held(rig, True, 0)
    context.scene.frame_set(0)
    return action


def example_move(context, rig, name="Example_Cut"):
    """A step and a diagonal cut from her right shoulder, out of nine poses. Nothing in it comes from anywhere else."""
    context.scene.render.fps, context.scene.render.fps_base = FPS, 1
    action = new_move(context, rig, name)
    at_rest = ((0.30, -0.02, -1), (0.16, 0.22, -1), (0.1, 1, -0.6))

    # wind up: weight on the back foot, chest turned away, blade over the shoulder. Slow
    pose(
        rig, hips=(-0.03, -0.05, -0.07), turn=-22, chest=(-34, -4), look=0,
        right=((-0.75, -0.5, 0.38), (-0.05, -0.35, 1), (0.15, -0.8, 0.7)), left=((0.55, 0.62, -0.5), (-0.35, 0.85, 0.2), (-0.5, 0.8, 0.3)),
        feet=((0.09, 0.05, 0.05, 6), (-0.12, -0.12, 0, -34)),
    )  # fmt: skip
    _key(rig, 11)

    # the hips go first, the arm is still behind them
    pose(
        rig, hips=(0.0, 0.14, -0.09), turn=4, chest=(-20, 6), look=0,
        right=((-0.56, 0.6, 0.09), (-0.25, 0.69, 1.32), (0.1, 0.29, 0.59)), left=((0.7, 0.3, -0.6), (0.1, 0.95, -0.2), (-0.3, 0.9, 0.1)),
        feet=((0.08, 0.38, 0.02, 4), (-0.12, -0.12, 0, -30)),
    )  # fmt: skip
    _key(rig, 14)

    # the elbow has passed, the blade is still up. Without this pose the forearm would take the short way, across her chin
    pose(
        rig, hips=(0.01, 0.23, -0.12), turn=15, chest=(4, 11), look=0,
        right=((-0.5, 1.04, 0.17), (-0.21, 1.79, 0.4), (0.19, 0.73, -0.04)), left=((0.82, -0.05, -0.55), (0.45, 0.4, -0.65), (0.3, 0.8, -0.3)),
        feet=((0.08, 0.45, 0, 4), (-0.13, -0.115, 0, -29)),
    )  # fmt: skip
    _key(rig, 16)

    # the blow. It is fastest here, not before
    pose(
        rig, hips=(0.02, 0.27, -0.13), turn=20, chest=(18, 14), look=0,
        right=((-0.28, 0.95, -0.02), (0.12, 1, -0.22), (0.62, 0.8, -0.25)), left=((0.85, -0.25, -0.5), (0.6, 0.1, -0.8), (0.6, 0.6, -0.5)),
        feet=((0.08, 0.46, 0, 4), (-0.13, -0.11, 0, -28)),
    )  # fmt: skip
    _key(rig, 17)

    # through, and out on her left
    pose(
        rig, hips=(0.03, 0.31, -0.15), turn=30, chest=(38, 20), look=4,
        right=((0.42, 0.75, -0.55), (0.85, 0.35, -0.65), (1, -0.35, -0.4)), left=((0.7, -0.6, -0.5), (0.5, -0.45, -0.8), (0.5, 0.2, -0.8)),
        feet=((0.08, 0.46, 0, 4), (-0.13, -0.09, 0, -24)),
    )  # fmt: skip
    _key(rig, 22)

    # it runs out. Nothing ever stops dead
    pose(
        rig, hips=(0.03, 0.32, -0.155), turn=32, chest=(42, 22), look=4,
        right=((0.45, 0.68, -0.62), (0.88, 0.22, -0.7), (0.95, -0.5, -0.4)), left=((0.68, -0.62, -0.52), (0.5, -0.45, -0.85), (0.5, 0.1, -0.85)),
        feet=((0.08, 0.46, 0, 4), (-0.13, -0.09, 0, -24)),
    )  # fmt: skip
    _key(rig, 34)

    # the back foot is brought up, off the ground on the way
    pose(
        rig, hips=(0.0, 0.40, -0.06), turn=10, chest=(12, 8), look=0,
        right=((-0.05, 0.4, -1), (0.35, 0.6, -0.8), (0.5, 0.8, -0.5)), left=((0.42, -0.2, -1), (0.25, 0.1, -1), (0.2, 0.9, -0.7)),
        feet=((0.10, 0.46, 0, 8), (-0.11, 0.22, 0.05, -16)),
    )  # fmt: skip
    _key(rig, 47)
    pose(
        rig, hips=(0, 0.435, -0.012), look=0,
        right=tuple((-x, y, z) for x, y, z in at_rest), left=at_rest, feet=((0.10, 0.46, 0, 12), (-0.10, 0.41, 0, -14)),
    )  # fmt: skip
    _key(rig, 60)
    marker = action.pose_markers.new("blow")
    marker.frame = 17
    context.scene.frame_start, context.scene.frame_end = 0, 60
    context.scene.frame_set(0)
    return action


def moments_of(path, name):
    """What the list next to the animations says about one of them: its length in seconds, and [(second, what happens)]."""
    folder = os.path.dirname(os.path.abspath(path))
    for file in (os.path.join(folder, MOMENTS), os.path.join(os.path.dirname(folder), MOMENTS)):
        if not os.path.exists(file):
            continue
        length, moments, here = None, [], False
        with open(file, encoding="utf-8-sig") as f:
            for line in f:
                line = line.strip()
                if line.startswith("["):
                    here = line[1:-1].lower() == name.lower()
                elif here and "=" in line and line[0] not in ";#":
                    key, value = (x.strip() for x in line.split("=", 1))
                    if key == "length":
                        length = float(value)
                    elif key[:1].isdigit():
                        moments.append((float(key), value))
        return length, moments
    return None, []


def _continuous(q):
    """The same turns, but never leaping from q to -q, between which a curve would go all the way round."""
    q = q / np.linalg.norm(q, axis=-1, keepdims=True)
    for i in range(1, len(q)):
        q[i][(q[i] * q[i - 1]).sum(-1) < 0] *= -1
    return q


def needed_frames(turns, places, always=(), degrees=2.0):
    """As few frames as it takes: straight lines between them stay this close to the whole movement."""
    metres = degrees * 0.0025
    keep = {0, len(turns) - 1} | {f for f in always if 0 <= f < len(turns)}

    def between(a, b):
        if b - a < 2:
            return
        u = (np.arange(a + 1, b) - a) / (b - a)
        q = turns[a] * (1 - u)[:, None, None] + turns[b] * u[:, None, None]
        q /= np.maximum(np.linalg.norm(q, axis=-1, keepdims=True), 1e-9)
        off = np.degrees(2 * np.arccos(np.clip(np.abs((q * turns[a + 1 : b]).sum(-1)), 0, 1))).max(1) / degrees
        p = places[a] * (1 - u)[:, None] + places[b] * u[:, None]
        off = np.maximum(off, np.abs(p - places[a + 1 : b]).max(1) / metres)
        if off.max() > 1:
            middle = a + 1 + int(off.argmax())
            keep.add(middle)
            between(a, middle)
            between(middle, b)

    fixed = sorted(keep)
    for a, b in zip(fixed, fixed[1:]):
        between(a, b)
    return sorted(keep)


class Theirs:
    """Puts poses onto a skeleton that somebody has imported: the way back from Reader."""

    def __init__(self, rig):
        self.rig = rig
        for bone in rig.pose.bones:
            bone.matrix_basis = Matrix()
        bpy.context.view_layer.update()
        self.reader = Reader(rig)
        self.ours = {theirs: ours for ours, theirs in self.reader.map.items()}
        self.start = self.reader.start.to_3x3().normalized().to_quaternion()
        self.rest = {b.name: b.matrix_local.to_3x3().normalized().to_quaternion() for b in rig.data.bones}
        self.order = sorted(rig.data.bones, key=lambda b: len(b.parent_recursive))
        for name in self.ours:
            rig.pose.bones[name].rotation_mode = "QUATERNION"

    def pose(self, hips, turns):
        """hips: a place in Unity's axes. turns: name -> turn against the parent, in Blender's axes."""
        world = {}
        for name, (parent, _) in BONES.items():
            world[name] = world[parent] @ turns[name] if parent else turns[name]
        now = {}
        for bone in self.order:
            above = bone.parent
            at_rest = now[above.name] @ (self.rest[above.name].inverted() @ self.rest[bone.name]) if above else self.rest[bone.name]
            ours = self.ours.get(bone.name)
            if ours is None:
                now[bone.name] = at_rest
                continue
            now[bone.name] = self.start.inverted() @ (world[ours] @ self.reader.unturn[ours].inverted())
            self.rig.pose.bones[bone.name].rotation_quaternion = at_rest.inverted() @ now[bone.name]
        r = self.reader
        place, rest = _place_from_unity(hips) / r.scale, r.rest["hips"].translation
        there = r.start.inverted() @ Vector((place.x + rest.x, place.y + rest.y, place.z + r.ground))
        bone = self.rig.data.bones[r.map["hips"]]
        self.rig.pose.bones[bone.name].location = self.rest[bone.name].inverted() @ (there - bone.matrix_local.translation)

    def key(self, frame):
        for theirs, ours in self.ours.items():
            self.rig.pose.bones[theirs].keyframe_insert("rotation_quaternion", frame=frame)
            if ours == "hips":
                self.rig.pose.bones[theirs].keyframe_insert("location", frame=frame)


def open_clip(context, rig, clip, moments=(), degrees=2.0):
    """Lays an animation onto a skeleton, with a marker for everything that happens at a certain moment."""
    scene = context.scene
    scene.render.fps, scene.render.fps_base = FPS, 1
    if clip.name in bpy.data.actions:
        bpy.data.actions[clip.name].name = clip.name + ".old"
    n = len(clip.hips)
    q = np.zeros((n, len(BONE_ORDER), 4))
    q[:, MOVING] = clip.rotations / 32767.0
    if STILL:
        q[:, STILL] = clip.fingers[None] / 32767.0
    q = _continuous(q)
    way = np.stack([clip.travel[:, 0], 0 * clip.travel[:, 0], clip.travel[:, 1]], 1)
    blows = [int(round(t * FPS)) for t, _ in moments]
    frames = needed_frames(q, np.concatenate([clip.hips, way], 1), blows, degrees) if degrees else range(n)
    action = _new_action(rig, clip.name)
    body = [BONE_ORDER[i] for i in MOVING]
    if _is_ours(rig):
        action["dystopian_way"] = 1
        _key_feet_held(rig, False, 0)
        standing = _to_blender(BONES["hips"][1])
        for i in STILL:
            _turn_bone(rig, BONE_ORDER[i], _turn_from_unity(q[0, i]))
            rig.pose.bones[BONE_ORDER[i]].keyframe_insert("rotation_quaternion", frame=0)
        for frame in frames:
            for i in MOVING:
                _turn_bone(rig, BONE_ORDER[i], _turn_from_unity(q[frame, i]))
            _move_bone(rig, TRAVEL, _place_from_unity(way[frame]))
            _move_bone(rig, "hips", _place_from_unity(clip.hips[frame]) - standing)
            _key(rig, frame, body + [TRAVEL])
    else:
        action["dystopian_way_was"] = [float(x) for x in clip.travel.ravel()]
        theirs = Theirs(rig)
        for frame in frames:
            theirs.pose(clip.hips[frame] + way[frame], {b: _turn_from_unity(q[frame, i]) for i, b in enumerate(BONE_ORDER)})
            theirs.key(frame)
    if clip.loop:
        action["dystopian_loops"] = 1
    for curve in _curves(action):
        for key in curve.keyframe_points:
            key.interpolation = "LINEAR"
    for second, what in moments:
        action.pose_markers.new(what).frame = int(round(second * FPS))
    scene.frame_start, scene.frame_end = 0, n - 1
    scene.frame_set(0)
    return action


def save_moves(context, rig, actions, path):
    """Records actions and puts them into a file. Returns what there is to say about them."""
    scene = context.scene
    data = rig.animation_data or rig.animation_data_create()
    before = data.action, scene.frame_current, data.use_nla
    data.use_nla = False
    rate = scene.render.fps / scene.render.fps_base
    clips, lines = [], []
    try:
        for action in actions:
            if len(actions) > 1:
                # what the last move left behind and this one does not mention is not part of it
                for bone in rig.pose.bones:
                    bone.matrix_basis = Matrix()
            clip = record(context, rig, action)
            clips.append(clip)
            lines += describe(clip, action, rate, original_of(path, clip.name))
            length = moments_of(path, clip.name)[0]
            if length and abs(length - clip.seconds) > 0.02:
                lines.append(f"    the original is {length:.2f} s long, this one {clip.seconds:.2f} s. In the game its blows still land at the old moments")
    finally:
        play(rig, before[0])
        data.use_nla = before[2]
        scene.frame_set(before[1])
    try:
        everything = add_moves(path, clips)
    finally:
        use_layout_of(rig)
    lines.append(f"{os.path.basename(path)} now holds {len(everything)}: " + ", ".join(everything))
    note = bpy.data.texts.get("Moves") or bpy.data.texts.new("Moves")
    note.clear()
    note.write("\n".join(lines) + "\n")
    return lines


def _curves(action):
    if hasattr(action, "layers") and len(action.layers):
        return [c for l in action.layers for s in l.strips for bag in s.channelbags for c in bag.fcurves]
    return list(getattr(action, "fcurves", []))


def moves_of(rig):
    """The actions that move this skeleton, without those put aside with a leading underscore and those only just begun."""
    bones = {f'pose.bones["{b.name}"]' for b in rig.pose.bones}

    def moves_it(action):
        return any(c.data_path.rsplit(".", 1)[0] in bones for c in _curves(action))

    def has_length(action):
        times = [k.co.x for c in _curves(action) for k in c.keyframe_points]
        return bool(times) and max(times) > min(times)

    return [a for a in bpy.data.actions if not a.name.startswith("_") and moves_it(a) and has_length(a)]


# ------------------------------------------------------------------ the panel

if bpy:
    from bpy.props import BoolProperty, EnumProperty, StringProperty
    from bpy_extras.io_utils import ExportHelper, ImportHelper

    def _rig(context):
        thing = context.object
        if thing and thing.type == "MESH":
            thing = thing.find_armature()
        return thing if thing and thing.type == "ARMATURE" else None

    class DYSTOPIAN_OT_open(bpy.types.Operator, ImportHelper):
        """Opens an animation of a mod. If a model that you have imported is selected, it is laid onto that one, otherwise onto a skeleton of its own"""

        bl_idname = "dystopian.open"
        bl_label = "Open an animation"
        bl_options = {"REGISTER", "UNDO"}
        filename_ext = ".anim"
        filter_glob: StringProperty(default="*.anim", options={"HIDDEN"})
        keys: EnumProperty(
            name="Keys",
            items=(
                ("FEW", "Few: easy to change", "Only the main poses. Fast details are a little rounder than in the file"),
                ("CLOSE", "As many as it needs", "Looks like the original"),
                ("ALL", "Every frame", "Exactly as it is in the file, but hard to change"),
            ),
            default="CLOSE",
        )
        only: StringProperty(name="Only", description="If the file holds several: the name of one of them. Leave it empty for all")

        def execute(self, context):
            try:
                theirs, clips = read_file(self.filepath)
            except (OSError, ValueError, struct.error, IndexError) as e:
                self.report({"ERROR"}, str(e))
                return {"CANCELLED"}
            wanted = [c for c in clips.values() if self.only in ("", c.name)]
            if not wanted:
                self.report({"ERROR"}, f"no {self.only} in there, only " + ", ".join(clips))
                return {"CANCELLED"}
            use_layout(*theirs)
            rig = _rig(context)
            if rig and context.object.mode != "OBJECT":
                bpy.ops.object.mode_set(mode="OBJECT")
            if _is_ours(rig):
                use_layout_of(rig)
                if not _same_layout(theirs, layout()):
                    use_layout(*theirs)
                    rig = None
            if not rig:
                rig = make_skeleton(context, os.path.splitext(os.path.basename(self.filepath))[0])
            remember_layout(rig)
            folder = os.path.dirname(os.path.abspath(self.filepath))
            rig["dystopian_folder"] = os.path.dirname(folder) if os.path.basename(folder).lower() == ORIGINAL else folder
            try:
                for clip in wanted:
                    action = open_clip(context, rig, clip, moments_of(self.filepath, clip.name)[1], {"FEW": 7.0, "CLOSE": 2.0, "ALL": 0.0}[self.keys])
            except Problem as e:
                self.report({"ERROR"}, str(e))
                return {"CANCELLED"}
            self.report({"INFO"}, f"{action.name}: {wanted[-1].seconds:.2f} s. Change it, then Save this animation")
            return {"FINISHED"}

    class DYSTOPIAN_OT_skeleton(bpy.types.Operator):
        """A skeleton for an animation from nothing, with a mannequin, two daggers and feet that stay where you put them"""

        bl_idname = "dystopian.skeleton"
        bl_label = "Make a skeleton"
        bl_options = {"REGISTER", "UNDO"}

        def execute(self, context):
            context.scene.render.fps, context.scene.render.fps_base = FPS, 1
            use_layout(*STANDARD)
            rig = make_skeleton(context)
            new_move(context, rig, "My_Animation")
            return {"FINISHED"}

    class DYSTOPIAN_OT_new(bpy.types.Operator):
        """Begins an animation from nothing. Give it the name of the one it is to replace"""

        bl_idname = "dystopian.new"
        bl_label = "New animation"
        bl_options = {"REGISTER", "UNDO"}
        name: StringProperty(name="Name", default="My_Animation")

        @classmethod
        def poll(cls, context):
            return _is_ours(_rig(context))

        def invoke(self, context, event):
            return context.window_manager.invoke_props_dialog(self)

        def execute(self, context):
            use_layout_of(_rig(context))
            new_move(context, _rig(context), self.name)
            return {"FINISHED"}

    class DYSTOPIAN_OT_example(bpy.types.Operator):
        """A step and a cut out of nine poses, to take apart"""

        bl_idname = "dystopian.example"
        bl_label = "Example"
        bl_options = {"REGISTER", "UNDO"}

        @classmethod
        def poll(cls, context):
            return _is_ours(_rig(context))

        def execute(self, context):
            use_layout_of(_rig(context))
            example_move(context, _rig(context))
            return {"FINISHED"}

    class DYSTOPIAN_OT_save(bpy.types.Operator, ExportHelper):
        """Saves this animation for the game. Put it next to the folder "original", not into it"""

        bl_idname = "dystopian.save"
        bl_label = "Save into .anim"
        filename_ext = ".anim"
        filter_glob: StringProperty(default="*.anim", options={"HIDDEN"})
        every: BoolProperty(name="Every move", description="All actions of this skeleton whose names do not begin with an underscore")

        # the file is added to, not overwritten, so there is nothing to warn about
        check_existing: BoolProperty(default=False, options={"HIDDEN"})

        @classmethod
        def poll(cls, context):
            rig = _rig(context)
            return bool(rig and rig.animation_data and rig.animation_data.action)

        def invoke(self, context, event):
            rig = _rig(context)
            name = "animations" if self.every else rig.animation_data.action.name
            self.filepath = os.path.join(rig.get("dystopian_folder", ""), name + self.filename_ext)
            context.window_manager.fileselect_add(self)
            return {"RUNNING_MODAL"}

        def execute(self, context):
            rig = _rig(context)
            if os.path.basename(os.path.dirname(os.path.abspath(self.filepath))).lower() == ORIGINAL:
                self.report({"ERROR"}, 'the folder "original" stays as it is. Go up one folder and save it there')
                return {"CANCELLED"}
            try:
                actions = moves_of(rig) if self.every else [rig.animation_data.action]
                if not actions:
                    raise Problem("there is no move with more than one key yet")
                lines = save_moves(context, rig, actions, self.filepath)
            except (Problem, OSError, ValueError) as e:
                self.report({"ERROR"}, str(e))
                return {"CANCELLED"}
            for line in lines:
                self.report({"WARNING"} if any(w in line for w in ("look again", "does not meet", "the original")) else {"INFO"}, line.strip())
            return {"FINISHED"}

    class DYSTOPIAN_PT_panel(bpy.types.Panel):
        bl_label = "Touhou Dystopian"
        bl_idname = "DYSTOPIAN_PT_panel"
        bl_space_type = "VIEW_3D"
        bl_region_type = "UI"
        bl_category = "Dystopian"

        def draw(self, context):
            rig = _rig(context)
            self.layout.operator("dystopian.open", icon="FILE_FOLDER")
            self._now(context, rig)
            self.layout.label(text="From nothing:")
            column = self.layout.column(align=True)
            column.operator("dystopian.skeleton", icon="ARMATURE_DATA")
            column.operator("dystopian.new", icon="ADD")
            column.operator("dystopian.example", icon="POSE_HLT")

        def _now(self, context, rig):
            if not rig:
                self.layout.label(text="Select a skeleton to save from")
                return
            action = rig.animation_data.action if rig.animation_data else None
            box = self.layout.box().column()
            if action:
                rate = context.scene.render.fps / context.scene.render.fps_base
                box.label(text=action.name + ("  (loops)" if is_loop(action) else ""), icon="ACTION")
                box.label(text=f"{(action.frame_range[1] - action.frame_range[0]) / rate:.2f} s")
            else:
                box.label(text="No animation yet")
            box.operator("dystopian.save", text="Save this animation", icon="FILE_TICK").every = False
            box.operator("dystopian.save", text="Save all of them into one file").every = True
            if "Moves" in bpy.data.texts:
                box.label(text="Lengths and markers: text 'Moves'")

    CLASSES = (
        DYSTOPIAN_OT_open,
        DYSTOPIAN_OT_skeleton,
        DYSTOPIAN_OT_new,
        DYSTOPIAN_OT_example,
        DYSTOPIAN_OT_save,
        DYSTOPIAN_PT_panel,
    )

    def register():
        for c in CLASSES:
            bpy.utils.register_class(c)

    def unregister():
        for c in reversed(CLASSES):
            bpy.utils.unregister_class(c)

    if __name__ == "__main__":
        register()
