# Real Windows mouse and keyboard input for testing Unity windows while the owner is away.
# Only for Unity Editor and Unity player windows. Never use it on any other app, and never on
# Windows Security, sign-in, UAC or browser windows (owner rule, 2026-12-04).
#
# Usage (PowerShell):
#   ./os_input.ps1 focus  -Title "ProjectRallyShift"          # bring a Unity window to the front
#   ./os_input.ps1 click  -X 800 -Y 400                         # left click at screen pixels
#   ./os_input.ps1 drag   -X 800 -Y 400 -ToX 800 -ToY 520       # press, move in steps, release
#   ./os_input.ps1 wheel  -X 800 -Y 400 -Amount -3              # mouse wheel (negative = down)
#   ./os_input.ps1 key    -Key 0x28                             # virtual-key code (0x28 = Down arrow)
#   ./os_input.ps1 where  -Title "ProjectRallyShift"            # print the window's screen rectangle
#   ./os_input.ps1 minimize -Title "ProjectRallyShift"          # minimize a Unity window that covers the one you test
# Coordinates are screen pixels. Use 'where' plus a Unity still to find a control's position.
param(
    [Parameter(Mandatory = $true)][string]$Action,
    [string]$Title = "",
    [int]$X = 0, [int]$Y = 0, [int]$ToX = 0, [int]$ToY = 0,
    [int]$Amount = 0, [int]$Key = 0
)

Add-Type @'
using System;
using System.Runtime.InteropServices;
public static class OsInput
{
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] public static extern void mouse_event(uint flags, int dx, int dy, int data, IntPtr extra);
    [DllImport("user32.dll")] public static extern void keybd_event(byte key, byte scan, uint flags, IntPtr extra);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr window);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr window, int command);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr window, out Rect rect);
    public struct Rect { public int Left; public int Top; public int Right; public int Bottom; }
}
'@

$LEFT_DOWN = 0x0002
$LEFT_UP = 0x0004
$WHEEL = 0x0800
$KEY_UP = 0x0002
$ALT = 0x12

function Find-UnityWindow([string]$titlePart) {
    $process = Get-Process -Name Unity, *Rally*, *GmStranger* -ErrorAction SilentlyContinue |
        Where-Object { $_.MainWindowTitle -like "*$titlePart*" } | Select-Object -First 1
    if ($null -eq $process) {
        throw "No Unity window has '$titlePart' in its title. Run Get-Process to see the open windows."
    }
    return $process.MainWindowHandle
}

function Pause-Briefly { Start-Sleep -Milliseconds 60 }

switch ($Action) {
    "focus" {
        $window = Find-UnityWindow $Title
        # Windows refuses SetForegroundWindow from a background process unless a key was just pressed;
        # a lone Alt tap is the usual way to be allowed.
        [OsInput]::keybd_event($ALT, 0, 0, [IntPtr]::Zero)
        [OsInput]::keybd_event($ALT, 0, $KEY_UP, [IntPtr]::Zero)
        [OsInput]::ShowWindow($window, 9) | Out-Null
        [OsInput]::SetForegroundWindow($window) | Out-Null
    }
    "minimize" {
        $window = Find-UnityWindow $Title
        [OsInput]::ShowWindow($window, 6) | Out-Null
    }
    "where" {
        $window = Find-UnityWindow $Title
        $rect = New-Object OsInput+Rect
        [OsInput]::GetWindowRect($window, [ref]$rect) | Out-Null
        "left $($rect.Left) top $($rect.Top) right $($rect.Right) bottom $($rect.Bottom)"
    }
    "click" {
        [OsInput]::SetCursorPos($X, $Y) | Out-Null; Pause-Briefly
        [OsInput]::mouse_event($LEFT_DOWN, 0, 0, 0, [IntPtr]::Zero); Pause-Briefly
        [OsInput]::mouse_event($LEFT_UP, 0, 0, 0, [IntPtr]::Zero)
    }
    "drag" {
        [OsInput]::SetCursorPos($X, $Y) | Out-Null; Pause-Briefly
        [OsInput]::mouse_event($LEFT_DOWN, 0, 0, 0, [IntPtr]::Zero); Pause-Briefly
        $steps = 20
        for ($step = 1; $step -le $steps; $step++) {
            $currentX = [int]($X + ($ToX - $X) * $step / $steps)
            $currentY = [int]($Y + ($ToY - $Y) * $step / $steps)
            [OsInput]::SetCursorPos($currentX, $currentY) | Out-Null
            Start-Sleep -Milliseconds 25
        }
        Pause-Briefly
        [OsInput]::mouse_event($LEFT_UP, 0, 0, 0, [IntPtr]::Zero)
    }
    "wheel" {
        [OsInput]::SetCursorPos($X, $Y) | Out-Null; Pause-Briefly
        [OsInput]::mouse_event($WHEEL, 0, 0, $Amount * 120, [IntPtr]::Zero)
    }
    "key" {
        [OsInput]::keybd_event([byte]$Key, 0, 0, [IntPtr]::Zero); Pause-Briefly
        [OsInput]::keybd_event([byte]$Key, 0, $KEY_UP, [IntPtr]::Zero)
    }
    default { throw "Unknown action '$Action'. Use focus, minimize, where, click, drag, wheel or key." }
}
