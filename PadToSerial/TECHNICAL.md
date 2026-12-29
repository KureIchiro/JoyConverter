# PadToSerial — technical notes / 技術メモ

## 送る形式 / Serial format

The same as the joystick converter of this collection (`JoyConverter`). / ジョイスティックコンバータと同じです。

- 115200 bps, 8N1, every 12 ms / 12ms ごと
- 2 players, 3 buttons: 2 bytes (player 1 with bit 7 = 0, then player 2 with bit 7 = 1). bit 0 up, 1 down, 2 left, 3 right, 4-6 buttons 1-3; 0 = pressed (active low)
- MD/PCE/SNES: 4 bytes: player 1 set 0, player 1 set 1, player 2 set 0, player 2 set 1. Bit 7 = player (0 = 1P, 1 = 2P), bit 6 = set; 0 = pressed
  - set 0: bit 0 up, 1 down, 2 left, 3 right, 4 START, 5 MODE
  - set 1: bit 0 A, 1 B, 2 C, 3 X, 4 Y, 5 Z
- Turbo: toggles every 40 ms (about 12.5 shots/s); 3 buttons: button 2, MD/PCE/SNES: B, X, Z in the opposite phase from the others

## コントローラの読み方 / Reading the controllers

- XInput (`xinput1_4.dll`, else `xinput9_1_0.dll`): slots 1-4. Buttons A B X Y LB RB BACK START LS RS LT RT (triggers: over 64/255).
- WinMM `joyGetPosEx` (DirectInput devices, incl. Bluetooth): up to 32 buttons; POV in 1/100 degrees (diagonals: each direction covers 135°); X / Y axes over half of the range also count as directions (many cheap pads report the D-pad as axes).
- WinMM names are looked up in the registry (`MediaResources\Joystick\<key>\CurrentJoystickSettings` → `MediaProperties\PrivateProperties\Joystick\OEM\<VID_PID>\OEMName`).
- Xbox-type controllers also appear in the WinMM list; either entry works.
- Default assignment (3 buttons): XInput A / B / X = buttons 1-3, RB / LB = turbo buttons 1 / 2; others buttons 1-3 = buttons 1-3.
- Default assignment (MD/PCE/SNES): XInput X / A / B = A / B / C, LT / Y / RT = X / Y / Z, BACK = MODE; others in the order of the PS4 / PS5 controllers (□ × ○ = A B C, L2 △ R2 = X Y Z, SHARE = MODE).
- Inputs that can be assigned: buttons 0-31, and for MD/PCE/SNES also the directions (32 up, 33 down, 34 left, 35 right).

## 送るスレッド / Sender

- A background thread reads the controllers and writes every 12 ms (`timeBeginPeriod(1)`, Stopwatch schedule; resyncs if it falls more than 100 ms behind).
- If a port cannot be opened or is unplugged, it retries every second and shows the reason.

## 設定 / Settings

`%APPDATA%\PadToSerial\settings.txt` (mode, ports, chosen controllers, assignments per kind of controller: `Map.` = 3 buttons, `MdMap.` = MD/PCE/SNES).

## ビルド / Build

Visual Studio 2017 or later, .NET Framework 4.7.2, no extra packages. Command line:

```
MSBuild PadToSerial.sln /p:Configuration=Release
```

Checks without a window: `PadToSerial.exe --selftest out.txt` (format, turbo, controllers and ports found), `PadToSerial.exe --render out.png [3|M]` (draws the window off-screen in that mode).
