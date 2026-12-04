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


change = open_settings()
change += press("South") + press("DpadDown") + press("South")          # resolution: next entry
change += press("DpadDown", 3) + press("DpadRight", 4)                 # FOV up
change += press("DpadDown") + press("DpadRight", 4)                    # brightness up
change += shot("display")
change += press("RightShoulder") + press("South") + press("DpadDown") + press("South")  # preset: next entry
change += press("DpadDown", 9) + press("DpadRight", 4)                 # motion blur up
change += shot("graphics")
change += press("RightShoulder") + press("DpadLeft", 3)                # master volume down
change += shot("audio")
change += [{"do": "wait", "seconds": 3}, {"do": "assert", "condition": {"type": "noNewErrors"}}]

reenter = open_settings() + shot("display")
reenter += press("RightShoulder") + shot("graphics")
reenter += press("RightShoulder") + shot("audio")
reenter += [{"do": "assert", "condition": {"type": "noNewErrors"}}]

scenarios = {
    "c07_walk_change": {"start": "mainMenu", "timeoutSeconds": 200, "steps": change},
    "c07_walk_reenter": {"start": "mainMenu", "timeoutSeconds": 120, "steps": reenter},
}
for name, body in scenarios.items():
    body = dict({"name": name, "notProven": "audio by ear; values read from the save file and stills"}, **body)
    with open(os.path.join(HERE, name + ".json"), "w") as handle:
        json.dump(body, handle, indent=1)
print("written", list(scenarios))
