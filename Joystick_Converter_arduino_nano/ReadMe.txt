Arduino Nano版 アタリ仕様ジョイスティック - ESP32 UART変換器 (1コントローラー専用)
==============================================================================
(通信仕様と連射の細かい点は TECHNICAL.txt にあります)
(The communication protocol and rapid-fire details are in TECHNICAL.txt.)

対象
----
ATmega328P搭載の5V Arduino Nano (Classic) 用です。
コントローラー1台のみに対応します (コントローラー2は非対応)。
STM32版のUSB HID機能は含みません。

配線
----
方向、ボタン、連射SWの入力は INPUT_PULLUP で、スイッチを対応入力と
GNDの間に接続します。押す / ONにする操作でGNDに接続されます。

  上: D2      下: D3      左: D4      右: D5
  ボタン1: D6  ボタン2: D7  ボタン3: D8
  連射SW1: D9  連射SW2: D10 連射SW3: D11
  LED: オンボードLED (D13)

D0、D12、A0〜A7は未使用です。

UART:
  Nano D1 (TX) -> 抵抗分圧またはレベル変換器 -> ESP32 IO39 (RX)
  Nano GND     -> ESP32 GND

重要: 5V NanoのTX信号をESP32へ直接接続しないでください。ESP32の入力は
5V耐性がありません。抵抗分圧またはロジックレベル変換器でIO39への信号を
約3.3Vにしてください。

動作
----
3ボタン専用です。1バイトで送り、b7は常に0 (コントローラー1) です。
LEDは1秒ごとに点灯・消灯します。

4バイト形式だけを受け付ける版のメガドライブ・PCエンジン・SNESの
エミュレータでは使えません。

ライセンス
----------
MIT ライセンスです (LICENSE を見てください)。


English
-------

Arduino Nano Atari-Style Joystick to ESP32 UART Converter (1-Controller Version)
================================================================================

Target Board
------------
This sketch is for the 5V Arduino Nano Classic with an ATmega328P.
It supports a single controller only (Controller 2 is not supported).
USB HID functionality from the STM32 version is not included.

Wiring
------
Direction, button, and turbo-switch inputs use INPUT_PULLUP. Connect each
switch between its assigned input and GND. Pressing a button or enabling a
switch connects the input to GND.

  Up: D2         Down: D3    Left: D4    Right: D5
  Button 1: D6   Button 2: D7   Button 3: D8
  Turbo SW 1: D9   Turbo SW 2: D10  Turbo SW 3: D11
  LED: on-board LED (D13)

D0, D12 and A0-A7 are unused.

UART:
  Nano D1 (TX) -> ESP32 IO39 (RX), through a resistor divider or level shifter
  Nano GND     -> ESP32 GND

Important: Do not connect the 5V Nano TX signal directly to the ESP32. ESP32
inputs are not 5V-tolerant. Use a resistor divider or logic-level shifter to
provide about 3.3V at IO39.

Operation
---------
The converter is for 3 buttons only. It sends one byte with b7 always 0
(Controller 1). The LED turns on/off every 1 second.

It does not work with the versions of the Mega Drive, PC Engine and SNES
emulators that accept only the 4-byte format.

License
-------
MIT License (see LICENSE).
