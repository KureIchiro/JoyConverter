# JoyConverter

[日本語](#日本語) | [English](#english)

---

## 日本語

アタリ仕様ジョイスティック、PSコントローラ、USBコントローラ、Bluetoothコントローラを、シリアル出力へ変換するプロジェクト集です。シリアル形式は次の3つで、対応する形式はプロジェクトごとに異なります。

- MD/PCE/SNES形式: 1人2バイト、2人で4バイトを連続送信（メガドライブ・PCエンジン・SNESはこの形式だけを受け付けます）
- 2人・3ボタン形式: 1Pと2Pの各1バイトを連続送信
- 1人・4ボタン形式: 1Pのボタン4をビット7にして送信（アタリ仕様のSTM32版のみ）
- 通信: 115200 bps、8N1、12 ms周期が基本

詳細な配線、ビルド手順、通信仕様は各プロジェクトのREADMEを参照してください。

### どれを使うか

#### 全機種対応

- **[PadToSerialESP32](PadToSerialESP32/README.md)**: Bluetoothコントローラを持っている人におすすめ。半田付け不要。
- **[PadToSerial](PadToSerial/README.md)**: PCに接続したコントローラを、3.3VのUSBシリアル変換機で使えます。半田付け不要。
- **[Joystick_Converter_PS_STM32](Joystick_Converter_PS_STM32/ReadMe.txt)**: PS1/2コントローラを使用できます。半田付けが必要。

#### アタリ仕様の機種向け

- **[Joystick_Converter_STM32](Joystick_Converter_STM32/AtariToUsb/ReadMe.txt)**: アタリ仕様コントローラを持っている人向け。半田付けが必要。
- **[Joystick_Converter_arduino_nano](Joystick_Converter_arduino_nano/ReadMe.txt)**: 上記の移植用ベース。1P専用。
- **[Joystick_Converter_arduino](Joystick_Converter_arduino/ReadMe.txt)**: 上記の移植用ベース。1P・2P用。

### プロジェクト一覧

| プロジェクト | 内容 |
|---|---|
| [Joystick_Converter_STM32](Joystick_Converter_STM32/AtariToUsb/ReadMe.txt) | STM32F103C6で2台のアタリジョイスティックを読み、シリアル出力へ変換 |
| [Joystick_Converter_PS_STM32](Joystick_Converter_PS_STM32/ReadMe.txt) | STM32F103C6でPS1/2コントローラをGPIOから読み、USB HIDとシリアルに出力 |
| [Joystick_Converter_arduino](Joystick_Converter_arduino/ReadMe.txt) | Arduino Mega 2560で2台を読み、ESP32へUART送信する変換器 |
| [Joystick_Converter_arduino_nano](Joystick_Converter_arduino_nano/ReadMe.txt) | Arduino Nanoで1台を読み、ESP32へUART送信する小型版 |
| [PadToSerialESP32](PadToSerialESP32/README.md) | 最大2台のBluetoothコントローラをESP32で受け、UARTへ変換。ブラウザで割り当て・連射・モードを設定。アタリ仕様コントローラ用ではない |
| [PadToSerial](PadToSerial/README.md) | WindowsのUSBコントローラまたはBluetoothコントローラをUSBシリアルTX経由で送信するアプリ。アタリ仕様コントローラ用ではない |

### 2026年の対応

- **MD/PCE/SNESモードに統合**: SNES専用モードをなくし、メガドライブ・PCエンジン・SNESで共通の12ボタン形式（4バイト）にまとめました。A〜Z、MODE、START、方向の割り当てを個別に設定できます。
- **PadToSerialとPadToSerialESP32を更新**: 同じ割り当て・連射・4バイト形式を使えるようにし、ブラウザ設定では汎用PS3互換パッドのボタン並べ替えにも対応しました。
- **STM32版PSコントローラ変換器を追加**: STM32F103C6で、PSコントローラの入力をUSB HIDと、MD/PCE/SNES形式または3ボタン形式のシリアルに変換します。

### 送り方の対応

| プロジェクト | MD/PCE/SNES | 2人・3ボタン | 1人・4ボタン |
|---|---|---|---|
| PadToSerialESP32 | ○ | ○ | − |
| PadToSerial | ○ | ○ | − |
| Joystick_Converter_PS_STM32 | ○ | ○ | − |
| Joystick_Converter_STM32 | − | ○ | ○ |
| Joystick_Converter_arduino_nano | − | 1Pのみ | − |
| Joystick_Converter_arduino | − | ○ | − |

メガドライブ・PCエンジン・SNESでは、MD/PCE/SNES形式を使います。3ボタンと4ボタンの形式は、この3機種では使えません。

各実装でモード切替方法やピン配置が異なるため、利用前に詳細READMEを確認してください。

### ライセンス

各プロジェクトのソースと関連ライブラリには、それぞれ異なるライセンスが適用される場合があります。配布物や商用利用の前に、各フォルダのライセンスと詳細READMEを確認してください。

---

## English

This collection converts Atari-style joysticks, PS controllers, USB controllers, and Bluetooth controllers into serial output. There are three serial formats, and each project supports different ones.

- MD/PCE/SNES format: 2 bytes per player, 4 bytes for two players (the Mega Drive, PC Engine and SNES accept only this format)
- 2-player, 3-button format: sends one byte for 1P and one byte for 2P
- 1-player, 4-button format: sends the fourth button through bit 7 (Atari-style STM32 version only)
- Serial communication is normally 115200 bps, 8N1, at a 12 ms interval

See each project's README for wiring, build instructions, and protocol details.

### Which one to use

#### For all machines

- **[PadToSerialESP32](PadToSerialESP32/README.md)**: Recommended if you have Bluetooth controllers. No soldering required.
- **[PadToSerial](PadToSerial/README.md)**: Use controllers connected to your PC through a 3.3 V USB-serial adapter. No soldering required.
- **[Joystick_Converter_PS_STM32](Joystick_Converter_PS_STM32/ReadMe.txt)**: Lets you use PS1/PS2 controllers. Soldering required.

#### For Atari-style machines

- **[Joystick_Converter_STM32](Joystick_Converter_STM32/AtariToUsb/ReadMe.txt)**: For people who have Atari-style controllers. Soldering required.
- **[Joystick_Converter_arduino_nano](Joystick_Converter_arduino_nano/ReadMe.txt)**: A base for porting the above. 1P only.
- **[Joystick_Converter_arduino](Joystick_Converter_arduino/ReadMe.txt)**: A base for porting the above. 1P and 2P.

### Projects

| Project | Summary |
|---|---|
| [Joystick_Converter_STM32](Joystick_Converter_STM32/AtariToUsb/ReadMe.txt) | Reads two Atari-style controllers with an STM32F103C6 and outputs serial data |
| [Joystick_Converter_PS_STM32](Joystick_Converter_PS_STM32/ReadMe.txt) | Reads PS1/PS2 controllers through GPIO with an STM32F103C6 and outputs USB HID and serial data |
| [Joystick_Converter_arduino](Joystick_Converter_arduino/ReadMe.txt) | Reads two controllers with an Arduino Mega 2560 and sends UART data to an ESP32 |
| [Joystick_Converter_arduino_nano](Joystick_Converter_arduino_nano/ReadMe.txt) | Single-controller Arduino Nano version that sends UART data to an ESP32 |
| [PadToSerialESP32](PadToSerialESP32/README.md) | Receives up to two Bluetooth controllers on an ESP32 and outputs serial data; mappings, turbo, and modes are configured in a browser. This is not for Atari-style controllers |
| [PadToSerial](PadToSerial/README.md) | Windows application that sends USB or Bluetooth controllers through a USB-serial TX port. This is not for Atari-style controllers |

### 2026 updates

- **Unified into an MD/PCE/SNES mode:** The SNES-only mode was removed, and the Mega Drive, PC Engine and SNES now share one 12-button, four-byte format, with separate assignments for directions, A-Z, MODE and START.
- **Updated PadToSerial and PadToSerialESP32:** Both now use the same mappings, rapid-fire behavior and four-byte format. Browser settings also include remapping for generic PS3-compatible pads.
- **Added the STM32 PS-controller converter:** An STM32F103C6 converts PS-controller input to USB HID and to serial data in the MD/PCE/SNES or 3-button format.

### Supported formats

| Project | MD/PCE/SNES | 2 players, 3 buttons | 1 player, 4 buttons |
|---|---|---|---|
| PadToSerialESP32 | Yes | Yes | No |
| PadToSerial | Yes | Yes | No |
| Joystick_Converter_PS_STM32 | Yes | Yes | No |
| Joystick_Converter_STM32 | No | Yes | Yes |
| Joystick_Converter_arduino_nano | No | 1P only | No |
| Joystick_Converter_arduino | No | Yes | No |

Use the MD/PCE/SNES format for the Mega Drive, PC Engine and SNES. The 3-button and 4-button formats do not work with these three.

Pin assignments and mode-switch methods differ by implementation. Check the detailed README before use.

### License

The projects and third-party components may use different licenses. Before redistributing or using them commercially, review the license files and detailed READMEs in each project folder.
