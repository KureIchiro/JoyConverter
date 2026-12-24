# PadToSerial32

[日本語](#日本語) | [English](#english)

---

## 日本語

Bluetoothコントローラ（最大2台）をESP32につなぎ、アタリ仕様のシリアルデータとしてUARTのTXから出力する変換器です。ボタン割り当て・連射・モード切替などは、スマホやPCのブラウザから設定できます。

STM32版「2台対応アタリ仕様コントローラー USB＆シリアル変換器」と同じシリアル形式で出力するので、受信側（ESP32のメガドライブ・PCエンジン用エミュレータなど）はそのまま使えます。

```
[BTコントローラ x2] ──Bluetooth──> [ESP32] ──GPIO25 TX──> 受信側 (1P / 2人3ボタン・SNES時は1P+2P)
                                      │    ──GPIO26 TX──> 受信側 (2P / 1人4ボタン時のみ)
              [ブラウザ] ──Wi-Fi(AP)──┘
```

### 必要なもの

- ESP32（無印）の WROOM または WROVER（PSRAMなし）
  - PS4・PS5・Switch ProなどのクラシックBluetoothコントローラを使うため、**無印ESP32が必要**です。ESP32-S3 / C3 / C6 ではBLEコントローラしか使えません。
- Bluetoothコントローラ（Bluepad32が対応している機種。PS4 / PS5 / Xbox / Switch Pro / 8BitDo など。Switch 2用のコントローラは、パッケージ4.1.0では未対応です）
- 受信側がESP32など3.3V系なら、そのまま接続できます。5V系の機器につなぐときはレベル変換を入れてください。

### 配線

| 用途 | GPIO | 説明 |
|---|---|---|
| 1P用 TX | 25 | 2人3ボタン時は 1P→2P の順に2バイト、SNES時は 1P→2P の順に2バイトずつ送ります |
| 2P用 TX | 26 | 1人4ボタン時のみ、2Pの1バイトを送ります |
| Web設定のON/OFF | 0 | 基板のBOOTボタン。1秒長押しでWi-Fiを入り切り |
| LED | 2 | 内蔵LED。点滅の速さで、いまの送り方が分かります（遅い = 2人3ボタン、中くらい = 1人4ボタン、速い = SNES） |
| GND | GND | 受信側とGNDを共通にしてください |

GPIO16/17はPSRAMつきWROVERで使われているため、使っていません。

### ビルドと書き込み

`esp32_bluepad32` は、ライブラリではなく**ボードパッケージ**です。ライブラリマネージャで検索しても出てきません（ライブラリマネージャの「Bluepad32」は、RP2040 Connectなど別のボード用なので、入れないでください）。

1. Arduino IDEの「ファイル」→「環境設定」を開き、「追加のボードマネージャのURL」に次の2行を追加します。
   ```
   https://raw.githubusercontent.com/espressif/arduino-esp32/gh-pages/package_esp32_index.json
   https://raw.githubusercontent.com/ricardoquesada/esp32-arduino-lib-builder/master/bluepad32_files/package_esp32_bluepad32_index.json
   ```
2. 「ツール」→「ボード」→「ボードマネージャ」を開き、`esp32`（Espressif Systems）と `esp32_bluepad32`（Ricardo Quesada）の両方をインストールします。`esp32_bluepad32` は 4.1.0（Arduino-ESP32 コア 2.0.17 を内蔵）で動作を想定しています。`esp32` 側のバージョンは問いません。
3. 「ツール」→「ボード」→「ESP32 + Bluepad32 Arduino」のグループの中から **「ESP32 Dev Module」** を選びます。通常の「esp32」グループのESP32 Dev Moduleでは、Bluepad32が使えません。
4. 動作確認として、「ファイル」→「スケッチ例」→「Bluepad32_ESP32」→「Controller」を書き込み、シリアルモニタ（115200bps）を開き、コントローラをペアリングモードにして、接続のメッセージが出るか確認します。
5. `PadToSerialESP32` フォルダごとArduino IDEで開き（`PadToSerialESP32.ino` と `index_html.h` は同じフォルダに置く）、書き込みます。追加ライブラリは不要です。

Bluepad32のスケッチでは、ESP32のBLEライブラリ、NimBLE-Arduino、BluetoothSerialは使わないでください。Bluepad32がBluetoothスタックを置き換えるためです。

#### 追加のボードマネージャのURLが保存されない場合

環境設定でURLを入力しても、再起動すると消えてしまうことがあります（IDEが設定ファイルを保存できていない状態です）。その場合は、設定ファイルを手で作ります。

1. Arduino IDEを完全に終了します。
2. エクスプローラのアドレス欄に `%USERPROFILE%\.arduinoIDE` と入力して開きます。フォルダがなければ、`.arduinoIDE` という名前で作ります。
3. メモ帳で次の内容を貼り付け、このフォルダに `arduino-cli.yaml` という名前で保存します。「ファイルの種類」を**「すべてのファイル」**にして、`.txt` が付かないようにしてください。インデントはスペース2つで、タブは使いません。
   ```yaml
   board_manager:
     additional_urls:
       - https://raw.githubusercontent.com/ricardoquesada/esp32-arduino-lib-builder/master/bluepad32_files/package_esp32_bluepad32_index.json
   ```
4. Arduino IDEを起動し、ボードマネージャで `bluepad32` を検索して、`esp32_bluepad32` をインストールします。

公式の `esp32` パッケージがすでにインストールされていれば、そのURLは追加しなくてかまいません。

### 使いかた

#### 1. 設定画面を開く

1. ESP32の電源を入れます。初期設定では、起動時にWi-Fiのアクセスポイントが立ち上がります。
2. スマホかPCで、次のWi-Fiにつなぎます。
   - SSID: `PadToSerial32`
   - パスワード: `padserial`
3. ブラウザで `http://192.168.4.1` を開きます。

設定画面は、ブラウザの言語に合わせて日本語か英語で表示されます。右上の **English / 日本語** のボタンで切り替えられ、選んだ言語はそのブラウザに記憶されます。

SSIDとパスワードは、`PadToSerialESP32.ino` の `AP_SSID` と `AP_PASS` で変更できます（パスワードは8文字以上）。

#### 2. コントローラをつなぐ

1. コントローラをペアリングモードにします（機種ごとの方法で）。
2. 自動で接続され、設定画面の「1P」「2P」の横に機種名が出ます。
3. 一度つないだコントローラは記憶され、次回からは電源を入れるだけで再接続します。忘れさせたいときは「ペアリングを削除」を押します。

接続した順に1P、2Pになります。順番が逆なら「1Pと2Pを入れ替える」を使ってください。3台目以降は切断されます。

#### 3. 送信を始める

設定画面の **「送る」** を押すと送信が始まり、「止める」で止まります。電源を入れた直後は止まった状態です。電源を入れたらすぐ送り始めたいときは、設定の「起動したらすぐ送る」を有効にして保存してください。

#### 4. ボタンを割り当てる

1Pと2Pそれぞれに、出力のボタン1〜4について次の2列があります。

| 列 | 動作 |
|---|---|
| 押している間 | 登録したコントローラのボタンを押している間、そのボタンを送ります |
| 連射 | 登録したコントローラのボタンを押している間、そのボタンを連射します |

- **登録のしかた**: 枠をクリック → コントローラのボタンを押す。
- **消去**: 登録待ちの枠をもう一度クリックする、または枠を右クリックします。
- **中止**: Escキーを押します。
- 方向は十字キー固定です。「左スティックでも方向を入れる」を有効にすると、左スティックでも入ります（デッドゾーンは%で設定）。
- 同じボタン番号に「押している間」と「連射」の両方が登録されていて、連射側のボタンを押している場合は、連射が優先されます。
- ボタン名（A・B・X・Y・L1…）はBluepad32の割り当てです。機種によって実物の表記とずれることがありますが、押して登録するので問題ありません。

初期値は、ボタン1〜4が コントローラの A・B・X・Y です。連射は未登録です。

送り方で **SNES** を選ぶと、表が SNES 用に替わります。割り当ては、ほかの送り方とは別に覚えます。

- 割り当てられるもの: 上・下・左・右・①・②・X・Y・SELECT・START・SL・SR（① ② は A・B、SL・SR は L・R）。連射は ①・②・X・Y・SL・SR に登録できます。
- 方向も登録できます。枠をクリックして、十字キーかボタンを押します。
- 初期値は、ボタンの位置に合わせてあります（右 = ①、下 = ②、上 = X、左 = Y、L1 = SL、R1 = SR）。

#### 5. 動作テスト

各パッドの欄にある **↑ ↓ ← → 1 2 3 4** のボタンを押している間、その入力が受信側に送られます。コントローラがなくても受信側の動作確認ができます（ボタン1〜4は、登録したコントローラのボタンの入力として送ります）。SNESでは、12個のボタンが並びます。

パッドの欄の下には、いま押している入力がリアルタイムで表示されます。

#### 6. 設定を保存する

「保存」を押すと、設定がESP32に記録され、電源を切っても残ります。ボタン割り当てや設定を変えたら必ず押してください。「送る」と「モード」の切り替えは、保存しなくてもすぐ有効になります。

### モード切替

| モード | 送るデータ | 内蔵LEDの点滅 |
|---|---|---|
| 2人3ボタン（SNES以外の全機種用） | 1Pと2Pの2バイトを、GPIO25から連続で送ります | 遅い（2秒ごとに点灯・消灯） |
| 1人4ボタン（メガドライブ・PCエンジン用） | 1Pは1バイトをGPIO25から、2Pは1バイトをGPIO26から送ります。b7がボタン4になります | 中くらい（1秒ごと） |
| SNES（SNES用、2人） | 1Pの2バイトと2Pの2バイトを、GPIO25から連続で送ります | 速い（0.5秒ごと） |

切り替え方は2通りあります。

1. **設定画面**の「送り方」を選びます。
2. **コントローラの2つのボタン**を1秒同時押しします。初期値は **L3+R3**（左右のスティック押し込み）で、設定画面の「モード切替」の枠から変更できます。片方でも空にすると、この方法は無効になります。

- 同時押しでは、2人3ボタン → 1人4ボタン → SNES → 2人3ボタン の順に切り替わります。どれになったかは、内蔵LEDの点滅の速さで分かります。
- 押し続けても切り替わるのは1回だけです。離してからもう一度1秒押すと、次の切り替えになります。
- 同時押しは、1Pでも2Pでも有効です。同時押しをしている間も、そのボタンの入力は送られるので、ゲームで使わないボタンを選んでください。
- 切り替えは電源を切るまで有効です。電源を入れ直すと、設定の「起動時のモード」に戻ります。
- 1人4ボタンモードのまま、4ボタンに対応していない機種で使うと、ボタン4を離している間は2Pの入力として扱われます。

### シリアル通信の仕様

| 項目 | 内容 |
|---|---|
| 通信設定 | 115200bps（初期値。変更可）、8N1、送信のみ、3.3V |
| 送信周期 | 12ms（初期値。変更可）。変化がなくても送り続けます |
| 連射 | 約12.5回/秒（40msごとに反転）。ボタン2・4（SNESでは②・Y・SR）は、残りと逆位相 |

各バイトは、すべて Active Low（0=ON、1=OFF）です。

| bit | 7 | 6 | 5 | 4 | 3 | 2 | 1 | 0 |
|---|---|---|---|---|---|---|---|---|
| 2人3ボタン | ID（0=1P, 1=2P） | ボタン3 | ボタン2 | ボタン1 | 右 | 左 | 下 | 上 |
| 1人4ボタン | ボタン4 | ボタン3 | ボタン2 | ボタン1 | 右 | 左 | 下 | 上 |
| SNES 組0 | ID（0=1P, 1=2P） | 0 | SELECT | START | 右 | 左 | 下 | 上 |
| SNES 組1 | ID（0=1P, 1=2P） | 1 | SR | SL | Y | X | ② | ① |

SNESは、1Pの組0・組1、2Pの組0・組1 の順に4バイトを送ります。

何も押していないときの値は、2人3ボタンの1Pが `0x7F`、2Pが `0xFF`、1人4ボタンが `0xFF`、SNESが `0x3F` `0x7F` `0xBF` `0xFF` です。

### 設定項目

| 項目 | 初期値 | 説明 |
|---|---|---|
| 起動時のモード | 2人3ボタン | 電源投入時のモード |
| 起動したらすぐ送る | オフ | オンなら、電源を入れてすぐ送信を始めます |
| 1Pと2Pを入れ替える | オフ | 接続順の1P・2Pを逆にします |
| 左スティックでも方向を入れる | オフ | |
| スティックのデッドゾーン(%) | 50 | 0〜100 |
| PS3互換パッドのボタンを並べ替える | オフ | 下の「PS3互換パッドの一部のボタンが反応しないとき」を参照 |
| 送信間隔(ms) | 12 | 4〜100 |
| ボーレート(bps) | 115200 | 300〜2000000 |
| 起動時にWi-Fiを有効にする | オン | 下の注意を参照 |
| モード切替（同時押し） | L3+R3 | 2つのボタンを1秒同時押し |

### 注意とトラブルシューティング

- **Wi-FiはBluetoothの邪魔になります。** 同時に使うと、入力の遅れや切断が起きることがあります。設定が終わったら、BOOTボタンを1秒押してWi-Fiを切ってください。もう一度1秒押すと入ります。普段は「起動時にWi-Fiを有効にする」を外しておくのがおすすめです。
- **電源を入れるときに、BOOTボタンを押したままにしないでください。** 書き込みモードに入ります。
- **何も届かないとき**: 「送る」が押されているか、受信側とGNDがつながっているか、ボーレートが合っているかを確認してください。受信側が1P用と2P用で別の入力ピンなら、1人4ボタンモードでGPIO25とGPIO26を正しくつないでいるかも確認してください。
- **コントローラが接続されないとき**: 先に「ペアリングを削除」を試してください。無印ESP32以外のチップでは、PS4などのクラシックBluetoothコントローラは接続できません。
- **コンパイルで `Bluepad32.h` が見つからないとき**: ボードに、通常の「esp32」グループのものを選んでいる可能性があります。「ツール」→「ボード」→「ESP32 + Bluepad32 Arduino」のグループから選び直してください。
- **書き込みが「Connecting…」から進まないとき**: ボードによっては、基板のBOOTボタンを押しながら書き込みを始める必要があります。
- **PS3互換パッドの一部のボタンが反応しないとき**: PS3互換パッドの中には、Bluepad32に汎用のパッドと判定されて、ボタンがずれたり一部が反応しなかったりするものがあります（設定画面のコントローラ名が「Generic」になる）。「PS3互換パッドのボタンを並べ替える」をオンにすると、汎用と判定されたパッドのボタンをPS3コントローラと同じ並びに直します。ただし →・□・L2・R2・R3・PSボタンはBluepad32の中で捨てられて届かないので使えません。→は「左スティックでも方向を入れる」をオンにして左スティックで入れてください。モード切替の初期値（L3+R3）も使えないので、SELECT+STARTなどに変えてください。
- **ファームウェアを更新したあと設定が初期化されたとき**: 保存形式が変わると、保存済みの設定が初期化されることがあります。再設定してください。

### ファイル構成

| ファイル | 内容 |
|---|---|
| `PadToSerialESP32.ino` | ファームウェア本体 |
| `index_html.h` | Web設定画面（HTMLをファームに埋め込んだもの） |

### ライセンス

このプロジェクトのソースコードは MIT ライセンスです（[LICENSE](LICENSE) を参照）。

ビルドに使う次のソフトウェアは、それぞれのライセンスに従います。

| ソフトウェア | ライセンス |
|---|---|
| [Bluepad32](https://github.com/ricardoquesada/bluepad32) | Apache License 2.0 |
| [BTstack](https://github.com/bluekitchen/btstack)（Bluepad32が使用） | 非商用は無料。商用利用には BlueKitchen 社のライセンスが必要 |
| Arduino-ESP32 / ESP-IDF | LGPL 2.1 / Apache License 2.0 |

**ビルドしたファームウェア（.binなど）には BTstack が含まれるため、個人・非商用の範囲で使ってください。** 完成品の販売など商用で使う場合は、BTstack の開発元に問い合わせてください。

---

## English

PadToSerial32 connects up to two Bluetooth controllers to an ESP32 and outputs their state as Atari-style serial data from UART TX pins. Button mapping, rapid fire, mode switching and more can be configured from a web page on your phone or PC.

It outputs the same serial format as the STM32 version ("2-Player Atari Controller to USB & Serial Converter"), so the receiving side (for example the ESP32 Mega Drive / PC Engine emulators) works without changes.

```
[BT controller x2] ──Bluetooth──> [ESP32] ──GPIO25 TX──> receiver (1P; 1P+2P in 2-player 3-button and SNES modes)
                                     │    ──GPIO26 TX──> receiver (2P; used only in 1-player 4-button mode)
              [browser] ──Wi-Fi (AP)─┘
```

### What you need

- A plain ESP32: WROOM or WROVER (without PSRAM)
  - Controllers such as the PS4, PS5 and Switch Pro use Bluetooth Classic, so **a plain ESP32 is required**. The ESP32-S3 / C3 / C6 can only use BLE controllers.
- A Bluetooth controller supported by Bluepad32 (PS4 / PS5 / Xbox / Switch Pro / 8BitDo, etc.). Switch 2 controllers are not supported by package 4.1.0.
- If the receiver is a 3.3 V device such as an ESP32, you can connect directly. For 5 V devices, add a level shifter.

### Wiring

| Purpose | GPIO | Description |
|---|---|---|
| 1P TX | 25 | In 2-player 3-button mode, sends 2 bytes (1P, then 2P); in SNES mode, 2 bytes for 1P, then 2 bytes for 2P |
| 2P TX | 26 | Sends 1 byte for 2P, in 1-player 4-button mode only |
| Web setup on/off | 0 | The BOOT button on the board. Hold for 1 second to turn Wi-Fi on or off |
| LED | 2 | Built-in LED. The blinking speed shows the current mode (slow = 2 players, 3 buttons; medium = 1 player, 4 buttons; fast = SNES) |
| GND | GND | Connect to the receiver’s GND |

GPIO16 and GPIO17 are not used because the WROVER with PSRAM uses them for the PSRAM.

### Build and upload

`esp32_bluepad32` is a **board package**, not a library. It does not appear when you search in the Library Manager. (The “Bluepad32” library in the Library Manager is for other boards such as the RP2040 Connect. Do not install it.)

1. In Arduino IDE, open File → Preferences and add these two lines to “Additional boards manager URLs”:
   ```
   https://raw.githubusercontent.com/espressif/arduino-esp32/gh-pages/package_esp32_index.json
   https://raw.githubusercontent.com/ricardoquesada/esp32-arduino-lib-builder/master/bluepad32_files/package_esp32_bluepad32_index.json
   ```
2. Open Tools → Board → Boards Manager and install both `esp32` (Espressif Systems) and `esp32_bluepad32` (Ricardo Quesada). This project is written for `esp32_bluepad32` 4.1.0, which includes Arduino-ESP32 core 2.0.17. The version of the `esp32` package does not matter.
3. Open Tools → Board → “ESP32 + Bluepad32 Arduino” and select **“ESP32 Dev Module”** in that group. The ESP32 Dev Module in the regular “esp32” group does not work with Bluepad32.
4. As a check, upload File → Examples → Bluepad32_ESP32 → Controller, open the Serial Monitor (115200 bps), put a controller in pairing mode, and confirm that a connection message appears.
5. Open the whole `PadToSerialESP32` folder in Arduino IDE (keep `PadToSerialESP32.ino` and `index_html.h` in the same folder) and upload. No extra libraries are needed.

Do not use the ESP32 BLE library, NimBLE-Arduino or BluetoothSerial in a Bluepad32 sketch, because Bluepad32 replaces the Bluetooth stack.

#### If the additional boards manager URL is not saved

Sometimes the URL you enter in Preferences disappears after a restart (the IDE is not saving its settings file). In that case, create the settings file by hand:

1. Close Arduino IDE completely.
2. Type `%USERPROFILE%\.arduinoIDE` into the Explorer address bar and open it. If the folder does not exist, create a folder named `.arduinoIDE`.
3. Paste the following into Notepad and save it in that folder as `arduino-cli.yaml`. Set “Save as type” to **“All files”** so that no `.txt` is added. Indent with 2 spaces, not tabs.
   ```yaml
   board_manager:
     additional_urls:
       - https://raw.githubusercontent.com/ricardoquesada/esp32-arduino-lib-builder/master/bluepad32_files/package_esp32_bluepad32_index.json
   ```
4. Start Arduino IDE, search for `bluepad32` in the Boards Manager, and install `esp32_bluepad32`.

If the official `esp32` package is already installed, you do not need to add its URL.

### How to use

#### 1. Open the settings page

1. Power on the ESP32. By default, it starts a Wi-Fi access point at power-on.
2. On your phone or PC, connect to this Wi-Fi network:
   - SSID: `PadToSerial32`
   - Password: `padserial`
3. Open `http://192.168.4.1` in a browser.

You can change the SSID and password with `AP_SSID` and `AP_PASS` in `PadToSerialESP32.ino` (the password must be at least 8 characters).

The page uses your browser’s language. Use the **English / 日本語** button at the top right to switch. Your choice is remembered in that browser.

#### 2. Connect controllers

1. Put the controller in pairing mode (the method depends on the controller).
2. It connects automatically, and its model name appears next to “1P” or “2P” on the page.
3. A controller you have connected once is remembered and reconnects when you power it on. To make the ESP32 forget it, press “Forget paired controllers”.

Controllers become 1P and 2P in the order they connect. If the order is wrong, use “Swap 1P and 2P”. A third controller is disconnected.

#### 3. Start sending

Press **“Start sending”** to begin sending, and “Stop sending” to stop. Right after power-on, sending is stopped. If you want it to start immediately at power-on, enable “Start sending at power-on” and save.

#### 4. Assign buttons

For each of 1P and 2P, output buttons 1 to 4 have two columns:

| Column | Behavior |
|---|---|
| While held | Sends that output button while the assigned controller button is held |
| Rapid fire | Sends that output button as rapid fire while the assigned controller button is held |

- **To assign:** click a box, then press a button on the controller.
- **To clear:** click a box that is waiting for input once more, or right-click the box.
- **To cancel:** press the Esc key.
- Directions are fixed to the D-pad. If you enable “Left stick also controls direction”, the left stick works too (set the dead zone in %).
- If the same output button has both “While held” and “Rapid fire” assigned, and you hold the rapid-fire button, rapid fire takes priority.
- Button names (A, B, X, Y, L1, …) are Bluepad32’s names. They may differ from the labels on your controller, but you assign buttons by pressing them, so this does not matter.

By default, buttons 1 to 4 are the controller’s A, B, X and Y. Rapid fire is not assigned.

When you select **SNES** as the mode, the table changes to the SNES one. Its assignments are kept apart from those of the other modes.

- You can assign Up, Down, Left, Right, ①, ②, X, Y, SELECT, START, SL and SR (① ② are A and B, SL / SR are L / R). Rapid fire is available for ①, ②, X, Y, SL and SR.
- Directions can be assigned too: click a box, then press the D-pad or a button.
- The defaults follow the position of the buttons (right = ①, bottom = ②, top = X, left = Y, L1 = SL, R1 = SR).

#### 5. Test the output

While you hold one of the **↑ ↓ ← → 1 2 3 4** buttons in a pad’s box, that input is sent to the receiver. You can check the receiver without a controller. (Buttons 1 to 4 are sent as the input of the controller button assigned to them.) In SNES mode there are 12 of these buttons.

Below each pad, the inputs currently pressed are shown in real time.

#### 6. Save the settings

Press “Save” to store the settings in the ESP32, so they are kept after power-off. Always press it after changing the button mapping or settings. “Start sending” and the mode switch take effect immediately, without saving.

### Switching modes

| Mode | Data sent | Built-in LED |
|---|---|---|
| 2 players, 3 buttons (all systems except the SNES) | Sends 2 bytes (1P, then 2P) in a row from GPIO25 | Slow blinking (2 s on, 2 s off) |
| 1 player, 4 buttons (Mega Drive / PC Engine) | Sends 1 byte for 1P from GPIO25 and 1 byte for 2P from GPIO26. Bit 7 is button 4 | Medium (1 s) |
| SNES (SNES, 2 players) | Sends 2 bytes for 1P and 2 bytes for 2P in a row from GPIO25 | Fast (0.5 s) |

There are two ways to switch:

1. Select the **Mode** on the settings page.
2. Press **two controller buttons** together for 1 second. The default is **L3 + R3** (pressing both sticks in). You can change it in the “Mode switch” boxes on the settings page. If either box is empty, this method is disabled.

- The combination steps through 2 players 3 buttons → 1 player 4 buttons → SNES → 2 players 3 buttons. The blinking speed of the built-in LED shows which one is active.
- Holding the buttons longer still switches only once. Release them and hold for 1 second again to switch to the next mode.
- The combination works on either controller (1P or 2P). The inputs are still sent while you hold the combination, so choose buttons you do not use in games.
- A switch lasts until power-off. After a power cycle, the mode returns to “Mode at power-on” in the settings.
- If you leave the mode on 1 player, 4 buttons and use it with a system that does not support 4 buttons, the input is treated as 2P while button 4 is released.

### Serial protocol

| Item | Details |
|---|---|
| Serial settings | 115200 bps (default, changeable), 8N1, transmit only, 3.3 V |
| Send interval | 12 ms (default, changeable). Data is sent continuously, even when nothing changes |
| Rapid fire | About 12.5 shots/s (toggles every 40 ms). Buttons 2 and 4 (SNES: ②, Y, SR) are in opposite phase to the others |

Every bit is Active Low (0 = ON, 1 = OFF).

| bit | 7 | 6 | 5 | 4 | 3 | 2 | 1 | 0 |
|---|---|---|---|---|---|---|---|---|
| 2 players, 3 buttons | ID (0 = 1P, 1 = 2P) | Button 3 | Button 2 | Button 1 | Right | Left | Down | Up |
| 1 player, 4 buttons | Button 4 | Button 3 | Button 2 | Button 1 | Right | Left | Down | Up |
| SNES set 0 | ID (0 = 1P, 1 = 2P) | 0 | SELECT | START | Right | Left | Down | Up |
| SNES set 1 | ID (0 = 1P, 1 = 2P) | 1 | SR | SL | Y | X | ② | ① |

In SNES mode, 4 bytes are sent: 1P set 0, 1P set 1, 2P set 0, 2P set 1.

With nothing pressed, the value is `0x7F` for 1P and `0xFF` for 2P in 2-player 3-button mode, `0xFF` in 1-player 4-button mode, and `0x3F` `0x7F` `0xBF` `0xFF` in SNES mode.

### Settings

| Setting | Default | Description |
|---|---|---|
| Mode at power-on | 2 players, 3 buttons | The mode used at power-on |
| Start sending at power-on | Off | If on, sending starts as soon as the power is on |
| Swap 1P and 2P | Off | Reverses 1P and 2P from the connection order |
| Left stick also controls direction | Off | |
| Stick dead zone (%) | 50 | 0 to 100 |
| Remap PS3-compatible pads | Off | See “If some buttons of a PS3-compatible pad do not respond” below |
| Send interval (ms) | 12 | 4 to 100 |
| Baud rate (bps) | 115200 | 300 to 2000000 |
| Enable Wi-Fi at power-on | On | See the notes below |
| Mode switch (two-button combination) | L3 + R3 | Press the two buttons together for 1 second |

### Notes and troubleshooting

- **Wi-Fi interferes with Bluetooth.** Using both at once can cause input lag or disconnects. When you have finished the setup, hold the BOOT button for 1 second to turn Wi-Fi off. Hold it for 1 second again to turn it back on. It is recommended to turn off “Enable Wi-Fi at power-on” for normal use.
- **Do not hold the BOOT button while powering on.** The board enters upload mode.
- **If nothing arrives:** check that “Start sending” has been pressed, that the receiver’s GND is connected, and that the baud rate matches. If the receiver uses separate input pins for 1P and 2P, also check that GPIO25 and GPIO26 are connected correctly in 1-player 4-button mode.
- **If a controller does not connect:** try “Forget paired controllers” first. On chips other than the plain ESP32, Bluetooth Classic controllers such as the PS4 cannot connect.
- **If `Bluepad32.h` is not found when compiling:** you may have selected a board from the regular “esp32” group. Select the board again from Tools → Board → “ESP32 + Bluepad32 Arduino”.
- **If the upload stays at “Connecting…”:** some boards require you to hold the BOOT button on the board when you start the upload.
- **If some buttons of a PS3-compatible pad do not respond:** some PS3-compatible pads are detected by Bluepad32 as a generic pad, so buttons are shifted or do not respond (the controller name on the settings page is “Generic”). Turning on “Remap PS3-compatible pads” puts the buttons of pads detected as generic back into the PS3 controller layout. Right on the D-pad, □, L2, R2, R3 and the PS button are dropped inside Bluepad32 and cannot be used. For right, turn on “Left stick also controls direction” and use the left stick. The default mode switch (L3 + R3) cannot be used either; change it to SELECT + START or similar.
- **If the settings were reset after a firmware update:** when the storage format changes, saved settings may be reset. Please set them again.

### Files

| File | Contents |
|---|---|
| `PadToSerialESP32.ino` | Main firmware |
| `index_html.h` | Web settings page (HTML embedded in the firmware) |

### License

The source code of this project is released under the MIT License (see [LICENSE](LICENSE)).

The following software used in the build follows its own license:

| Software | License |
|---|---|
| [Bluepad32](https://github.com/ricardoquesada/bluepad32) | Apache License 2.0 |
| [BTstack](https://github.com/bluekitchen/btstack) (used by Bluepad32) | Free for non-commercial use. Commercial use requires a license from BlueKitchen |
| Arduino-ESP32 / ESP-IDF | LGPL 2.1 / Apache License 2.0 |

**A built firmware (.bin, etc.) includes BTstack, so use it only for personal, non-commercial purposes.** If you plan to use it commercially, for example to sell finished devices, contact the BTstack developer.
