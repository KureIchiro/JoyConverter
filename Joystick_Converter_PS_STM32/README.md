# PSコントローラ USB HID / シリアル変換器

[日本語](#日本語) | [English](#english)

## 日本語

STM32F103C6T6（CubeIDE / HAL）で、PS1/2コントローラを読み、USBゲームパッドとシリアル（115200 bps、8N1、12 msごと）に出力します。2台まで使えます。半田付けが必要です。

**今のところアナログモード（スティック）は使えません。** エミュレータ側が対応していないためです。方向は十字キーで入力します。

![完成した状態](images/assembled.jpg)

### 配線

アダプタの作り方は [ADAPTER.md](ADAPTER.md) を参照してください。

![コネクタ側の配線](images/connector.jpg)

| PSピン | 写真の線の色 | 信号 | STM32 |
|---|---|---|---|
| 1 | 茶 | DATA | 1P = PA5、2P = PA7 |
| 2 | 赤 | COMMAND | PA1（1P・2P共通） |
| 3 | 橙 | モーター電源 | **接続しない**（端子は絶縁する） |
| 4 | 黄 | GND | GND |
| 5 | 緑 | 電源 | 3.3V |
| 6 | 青 | ATT | 1P = PA4、2P = PA6 |
| 7 | 紫 | CLOCK | PA3（1P・2P共通） |
| 8、9 | − | 未使用 / ACK | 接続しない |

- 線の色は写真の例です。コネクタやケーブルによって違うので、ピン番号で確認してください。
- 写真は1P分の配線です。
- STM32のGPIOに5Vを入れないでください。
- 認識が不安定な場合は、DATAと3.3Vの間に1k〜10kΩの抵抗を追加してください。

### TTGO VGA32との接続

![ボード側の接続](images/board.jpg)

配線は3本です。STM32の電源はTTGOの3.3Vから取ります。

| 写真の線の色 | STM32 | TTGO VGA32（ESP32） |
|---|---|---|
| 白 | 3.3V | 3.3V |
| 黒 | GND | GND |
| グレー | PA2（TX） | IO39 |

PCで使う場合はUSB（D− = PA11、D+ = PA12）をつなぎます。**TTGOの3.3VとUSBの電源を同時につながないでください。**

### モード

起動直後は MD/PCE/SNES モードです。**1PのL1+R1を1秒押し続ける**と切り替わります（押し続けても1回だけです）。

| モード | 送る内容 | LED（PC13） |
|---|---|---|
| MD/PCE/SNES | 4バイト | 1秒ごとに点灯・消灯 |
| 3ボタン | 2バイト（1P、2P） | 0.5秒ごとに点灯・消灯 |

メガドライブ・PCエンジン・SNESのエミュレータは、MD/PCE/SNESモードで使います。LEDが速く（約0.1秒ごとに）点滅する場合は、1Pのコントローラを認識していません。配線と電源を確認してください。

### ボタンの対応（MD/PCE/SNESモード、シリアル）

| PS | メガドライブ | PCエンジン | SNES |
|---|---|---|---|
| □ | A | − | Y |
| × | B | II | B |
| ○ | C | I | A |
| △ | Y | − | X |
| L2 | X | − | L |
| R2 | Z | − | R |
| SELECT | MODE | SELECT | SELECT |
| START | START | RUN | START |

エミュレータの起動メニューは、○が決定、×がキャンセルです。L1・R1はシリアルには送りません。

3ボタンモードでは、×・○・□がボタン1・2・3になります。

### シリアルの形式

0 = 押している（Active Low）。

| MD/PCE/SNES | b7 | b6 | b5 | b4 | b3 | b2 | b1 | b0 |
|---|---|---|---|---|---|---|---|---|
| 組0 | 1P/2P | 0 | SELECT | START | 右 | 左 | 下 | 上 |
| 組1 | 1P/2P | 1 | R2 | △ | L2 | ○ | × | □ |

送る順は、1P組0、1P組1、2P組0、2P組1です。3ボタンモードは1人1バイトで、b7 = 1P/2P、b6〜b4 = □・○・×、b3〜b0 = 右・左・下・上です。

### USBゲームパッド

1Pだけを出力します。方向はハットスイッチです。

| モード | ボタン番号 |
|---|---|
| MD/PCE/SNES | 1=□、2=×、3=○、4=L1、5=△、6=R1、7=START、8=SELECT、9=L2、10=R2 |
| 3ボタン | 1=×、2=○、3=□、9=L2、10=R2 |

USBの記述子は2バイトのレポート用です。CubeMXでコードを再生成すると `usbd_hid.c` が初期のマウス用に戻ることがあるので、再生成の前にコピーを残してください。

### ライセンス

プロジェクトのコードは MIT ライセンスです。STM32 HAL、CMSIS、USBミドルウェアは、それぞれの LICENSE ファイルに従います。

---

## English

An STM32F103C6T6 (CubeIDE / HAL) project that reads PS1/2 controllers and outputs a USB gamepad and serial data (115200 bps, 8N1, every 12 ms). Up to two controllers. Soldering required.

**Analog mode (the sticks) cannot be used for now**, because the emulators do not support it. Use the D-pad for directions.

![Assembled unit](images/assembled.jpg)

### Wiring

See [ADAPTER.md](ADAPTER.md) for how to make the adapter.

![Connector wiring](images/connector.jpg)

| PS pin | Wire color in the photo | Signal | STM32 |
|---|---|---|---|
| 1 | Brown | DATA | 1P = PA5, 2P = PA7 |
| 2 | Red | COMMAND | PA1 (shared) |
| 3 | Orange | Motor power | **Do not connect** (insulate the end) |
| 4 | Yellow | GND | GND |
| 5 | Green | Power | 3.3 V |
| 6 | Blue | ATT | 1P = PA4, 2P = PA6 |
| 7 | Purple | CLOCK | PA3 (shared) |
| 8, 9 | - | Unused / ACK | Do not connect |

- Wire colors are those of the photo and differ between cables. Check by pin number.
- The photos show the wiring for player 1 only.
- Do not feed 5 V into the STM32 GPIO.
- If detection is unstable, add a 1k-10k ohm resistor between DATA and 3.3 V.

### Connecting to the TTGO VGA32

![Board connections](images/board.jpg)

There are three wires. The STM32 is powered from the 3.3 V of the TTGO.

| Wire color in the photo | STM32 | TTGO VGA32 (ESP32) |
|---|---|---|
| White | 3.3V | 3.3V |
| Black | GND | GND |
| Gray | PA2 (TX) | IO39 |

Connect USB (D- = PA11, D+ = PA12) to use it with a PC. **Do not connect the TTGO 3.3 V and USB power at the same time.**

### Modes

It starts in MD/PCE/SNES mode. **Hold L1 + R1 on player 1 for 1 second** to switch (once per hold).

| Mode | Data | LED (PC13) |
|---|---|---|
| MD/PCE/SNES | 4 bytes | 1 s on, 1 s off |
| 3 buttons | 2 bytes (1P, 2P) | 0.5 s on, 0.5 s off |

Use MD/PCE/SNES mode for the Mega Drive, PC Engine and SNES emulators. Rapid flashing (about every 0.1 s) means the player 1 controller is not detected: check the wiring and power.

### Buttons (MD/PCE/SNES mode, serial)

| PS | Mega Drive | PC Engine | SNES |
|---|---|---|---|
| Square | A | - | Y |
| Cross | B | II | B |
| Circle | C | I | A |
| Triangle | Y | - | X |
| L2 | X | - | L |
| R2 | Z | - | R |
| SELECT | MODE | SELECT | SELECT |
| START | START | RUN | START |

In the emulator boot menus, Circle is OK and Cross is cancel. L1 and R1 are not sent over serial.

In 3-button mode, Cross, Circle and Square are buttons 1, 2 and 3.

### Serial format

0 = pressed (active low).

| MD/PCE/SNES | b7 | b6 | b5 | b4 | b3 | b2 | b1 | b0 |
|---|---|---|---|---|---|---|---|---|
| Set 0 | 1P/2P | 0 | SELECT | START | Right | Left | Down | Up |
| Set 1 | 1P/2P | 1 | R2 | Triangle | L2 | Circle | Cross | Square |

Order: 1P set 0, 1P set 1, 2P set 0, 2P set 1. In 3-button mode each player is one byte: b7 = 1P/2P, b6-b4 = Square, Circle, Cross, b3-b0 = Right, Left, Down, Up.

### USB gamepad

Player 1 only. Directions are reported as a hat switch.

| Mode | Button numbers |
|---|---|
| MD/PCE/SNES | 1=Square, 2=Cross, 3=Circle, 4=L1, 5=Triangle, 6=R1, 7=START, 8=SELECT, 9=L2, 10=R2 |
| 3 buttons | 1=Cross, 2=Circle, 3=Square, 9=L2, 10=R2 |

The USB descriptor expects a 2-byte report. Regenerating code with CubeMX may reset `usbd_hid.c` to the default mouse descriptor, so keep a copy first.

### License

Project code is under the MIT License. STM32 HAL, CMSIS and the USB middleware keep the licenses in their LICENSE files.
