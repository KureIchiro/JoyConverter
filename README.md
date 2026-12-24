# JoyConverter

[日本語](#日本語) | [English](#english)

---

## 日本語

アタリ仕様ジョイスティック、USBコントローラ、Bluetoothコントローラを、シリアル出力へ変換するプロジェクト集です。基本的な各プロジェクトは、以下のシリアル形式を共通で使用しています。

- 2人・3ボタンモード: 1Pと2Pの各1バイトを連続送信
- 1人・4ボタンモード: 1Pのボタン4をビット7にして送信
- 通信: 115200 bps、8N1、12 ms周期が基本

詳細な配線、ビルド手順、通信仕様は各プロジェクトのREADMEを参照してください。

### プロジェクト一覧

| プロジェクト | 内容 |
|---|---|
| [Joystick_Converter_STM32](Joystick_Converter_STM32/AtariToUsb/ReadMe.txt) | STM32F103C6で2台のアタリジョイスティックを読み、シリアル出力へ変換 |
| [Joystick_Converter_arduino](Joystick_Converter_arduino/ReadMe.txt) | Arduino Mega 2560で2台を読み、ESP32へUART送信する変換器 |
| [Joystick_Converter_arduino_nano](Joystick_Converter_arduino_nano/ReadMe.txt) | Arduino Nanoで1台を読み、ESP32へUART送信する小型版 |
| [PadToSerialESP32](PadToSerialESP32/README.md) | 最大2台のBluetoothコントローラをESP32で受け、UARTへ変換。ブラウザで割り当て・連射・モードを設定。アタリ仕様コントローラ用ではない |
| [PadToSerial](PadToSerial/README.md) | WindowsのUSBコントローラまたはBluetoothコントローラをUSBシリアルTX経由で送信するアプリ。アタリ仕様コントローラ用ではない |

### 共通モード

- **2人・3ボタン（全機種）**: 1Pと2Pを送信
- **1人・4ボタン（メガドライブ・PCエンジン）**: 1PをGPIO/ポートに送信し、ボタン4を使用

各実装でモード切替方法やピン配置が異なるため、利用前に詳細READMEを確認してください。

### ライセンス

各プロジェクトのソースと関連ライブラリには、それぞれ異なるライセンスが適用される場合があります。配布物や商用利用の前に、各フォルダのライセンスと詳細READMEを確認してください。

---

## English

This collection converts Atari-style joysticks, USB controllers, and Bluetooth controllers into serial output.

- 2-player, 3-button mode: sends one byte for 1P and one byte for 2P
- 1-player, 4-button mode: sends the fourth button through bit 7
- Serial communication is normally 115200 bps, 8N1, at a 12 ms interval

See each project's README for wiring, build instructions, and protocol details.

### Projects

| Project | Summary |
|---|---|
| [Joystick_Converter_STM32](Joystick_Converter_STM32/AtariToUsb/ReadMe.txt) | Reads two Atari-style controllers with an STM32F103C6 and outputs serial data |
| [Joystick_Converter_arduino](Joystick_Converter_arduino/ReadMe.txt) | Reads two controllers with an Arduino Mega 2560 and sends UART data to an ESP32 |
| [Joystick_Converter_arduino_nano](Joystick_Converter_arduino_nano/ReadMe.txt) | Single-controller Arduino Nano version that sends UART data to an ESP32 |
| [PadToSerialESP32](PadToSerialESP32/README.md) | Receives up to two Bluetooth controllers on an ESP32 and outputs serial data; mappings, turbo, and modes are configured in a browser. This is not for Atari-style controllers |
| [PadToSerial](PadToSerial/README.md) | Windows application that sends USB or Bluetooth controllers through a USB-serial TX port. This is not for Atari-style controllers |

### Shared modes

- **2 players, 3 buttons (all machines)**: sends 1P and 2P
- **1 player, 4 buttons (Mega Drive / PC Engine)**: sends 1P and uses button 4

Pin assignments and mode-switch methods differ by implementation. Check the detailed README before use.

### License

The projects and third-party components may use different licenses. Before redistributing or using them commercially, review the license files and detailed READMEs in each project folder.
