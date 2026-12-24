# PadToSerial — technical notes / 技術メモ

## 送る形式 / Serial format

The same as the joystick converter of this collection (`JoyConverter`). / ジョイスティックコンバータと同じです。

- 115200 bps, 8N1, every 12 ms / 12ms ごと
- 2 players, 3 buttons: 2 bytes (player 1 with bit 7 = 0, then player 2 with bit 7 = 1)
- 1 player, 4 buttons: 1 byte (bit 7 = button 4). A second port (IO34) gets player 2 in the same 1-byte format.
- bit 0 up, 1 down, 2 left, 3 right, 4 button 1, 5 button 2, 6 button 3; 0 = pressed (active low)
- SNES: 4 bytes: player 1 set 0, player 1 set 1, player 2 set 0, player 2 set 1. Bit 7 = player (0 = 1P, 1 = 2P), bit 6 = set; 0 = pressed
  - set 0: bit 0 up, 1 down, 2 left, 3 right, 4 START, 5 SELECT
  - set 1: bit 0 ① (A), 1 ② (B), 2 X, 3 Y, 4 SL, 5 SR
- Turbo: toggles every 40 ms (about 12.5 shots/s); buttons 2 and 4 (SNES: ②, Y, SR) in the opposite phase from the others

## コントローラの読み方 / Reading the controllers

- XInput (`xinput1_4.dll`, else `xinput9_1_0.dll`): slots 1-4. Buttons A B X Y LB RB BACK START LS RS LT RT (triggers: over 64/255).
- WinMM `joyGetPosEx` (DirectInput devices, incl. Bluetooth): up to 32 buttons; POV in 1/100 degrees (diagonals: each direction covers 135°); X / Y axes over half of the range also count as directions (many cheap pads report the D-pad as axes).
- WinMM names are looked up in the registry (`MediaResources\Joystick\<key>\CurrentJoystickSettings` → `MediaProperties\PrivateProperties\Joystick\OEM\<VID_PID>\OEMName`).
- Xbox-type controllers also appear in the WinMM list; either entry works.
- Default assignment: XInput A / B / X / START = buttons 1-4, RB / LB = turbo buttons 1 / 2; others buttons 1-4 = buttons 1-4.
- Default assignment for the SNES: by the position of the buttons (right = A, bottom = B, top = X, left = Y); XInput LB / RB = SL / SR, BACK = SELECT; others in the order of the PS4 / PS5 controllers (□ × ○ △ L1 R1 L2 R2 SHARE OPTIONS).
- Inputs that can be assigned: buttons 0-31, and for the SNES also the directions (32 up, 33 down, 34 left, 35 right).

## 送るスレッド / Sender

- A background thread reads the controllers and writes every 12 ms (`timeBeginPeriod(1)`, Stopwatch schedule; resyncs if it falls more than 100 ms behind).
- If a port cannot be opened or is unplugged, it retries every second and shows the reason.

## 設定 / Settings

`%APPDATA%\PadToSerial\settings.txt` (mode, ports, chosen controllers, assignments per kind of controller: `Map.` = 3 and 4 buttons, `SnesMap.` = SNES).

## ビルド / Build

Visual Studio 2017 or later, .NET Framework 4.7.2, no extra packages. Command line:

```
MSBuild PadToSerial.sln /p:Configuration=Release
```

Checks without a window: `PadToSerial.exe --selftest out.txt` (format, turbo, controllers and ports found), `PadToSerial.exe --render out.png [3|4|S]` (draws the window off-screen in that mode).
