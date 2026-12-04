# Writes the 07 checker's Rally settings walk scenarios (gamepad presses, real save).
import json
import os

HERE = os.path.dirname(os.path.abspath(__file__))


def press(button, count=1):
    steps = []
    for _ in range(count):
        steps.append({"do": "press", "button": button})
        steps.append({"do": "wait", "seconds": 0.4})
    return steps


def open_settings():
    return [
        {"do": "setResolution", "x": 1280, "y": 800},
        {"do": "wait", "seconds": 8},
        {"do": "press", "button": "DpadUp"},
        # The real save's menu selects Play before the first press lands; wait so it cannot move past it.
        {"do": "wait", "seconds": 1.0},
        {"do": "waitUntil", "condition": {"type": "selected", "equals": "Button_PLAY"}, "timeout": 5},
        {"do": "wait", "seconds": 0.6},
        {"do": "press", "button": "DpadDown"},
        {"do": "waitUntil", "condition": {"type": "selected", "equals": "Button_SETTINGS"}, "timeout": 3},
        {"do": "press", "button": "South"},
        {"do": "wait", "seconds": 1.5},
    ]


def shot(name):
    return [{"do": "screenshot", "name": name}]


def slow(button, seconds):
    return [{"do": "press", "button": button}, {"do": "wait", "seconds": seconds}]


# A dropdown list needs time to open and to close; 0.4 s presses landed inside a list that was still opening.
def pick_next_in_dropdown(name):
    return slow("South", 1.5) + shot(name + "_open") + slow("DpadDown", 0.8) + slow("South", 1.5) + shot(name + "_chosen")


# Gamepad presses inside an open dropdown list did not line up in two runs (the list stayed open), so the walk
# changes values with real mouse clicks. Points are screen fractions at 1280x800, y from the bottom, read off stills.
def click(x, y, seconds=1.2):
    return [{"do": "mouseClick", "x": x, "y": y}, {"do": "wait", "seconds": seconds}]


change = open_settings()
change += click(0.359, 0.4975)                                       # FOV slider at about 75%
change += click(0.375, 0.4375)                                       # brightness slider at about 90% (+1.6 EV)
change += click(0.355, 0.685, 1.5) + click(0.32, 0.6375, 1.5)        # resolution: 1680 x 1050
change += shot("display")
change += click(0.28, 0.776, 1.5)                                    # Graphics tab
change += click(0.344, 0.659, 1.5) + click(0.30, 0.6275, 1.5)        # preset: Low
change += click(0.341, 0.066)                                        # motion blur at about 60%
change += shot("graphics")
change += click(0.43, 0.78, 1.5)                                     # Audio tab
change += click(0.29, 0.695)                                         # master volume at about 25% of the track
change += shot("audio")
change += [{"do": "wait", "seconds": 3}, {"do": "assert", "condition": {"type": "noNewErrors"}}]


# Level check: brightness and motion blur by eye, Camera Shake through the Cinemachine listener (save value 1.0).
def level(path):
    return {
        "start": path,
        "timeoutSeconds": 150,
        "steps": [
            {"do": "setResolution", "x": 1280, "y": 800},
            {"do": "waitUntil", "condition": {"type": "componentValue", "component": "BombTimer", "member": "IsRunning", "equals": True}, "timeout": 40},
            {"do": "carImmune", "value": 600},
            {"do": "wait", "seconds": 3},
            {"do": "screenshot", "name": "level"},
            {"do": "assert", "condition": {"type": "componentValue", "component": "CinemachineImpulseListener", "member": "Gain", "equals": 1.0}},
            {"do": "assert", "condition": {"type": "noNewErrors"}},
        ],
    }


LEVELS = "Assets/[1]Project/GameplaySystems/GameCore/Stages/"

reenter = open_settings() + shot("display")
reenter += press("RightShoulder") + shot("graphics")
reenter += press("RightShoulder") + shot("audio")
reenter += [{"do": "assert", "condition": {"type": "noNewErrors"}}]

scenarios = {
    "c07_walk_change": {"start": "mainMenu", "timeoutSeconds": 200, "steps": change},
    "c07_walk_reenter": {"start": "mainMenu", "timeoutSeconds": 120, "steps": reenter},
    "c07_walk_l2": level(LEVELS + "Stage1/Levels/Level 2/level 2.unity"),
    "c07_walk_l9": level(LEVELS + "Stage3/Levels/Level 9/level 9.unity"),
}
for name, body in scenarios.items():
    body = dict({"name": name, "notProven": "audio by ear; values read from the save file and stills"}, **body)
    with open(os.path.join(HERE, name + ".json"), "w") as handle:
        json.dump(body, handle, indent=1)
print("written", list(scenarios))
