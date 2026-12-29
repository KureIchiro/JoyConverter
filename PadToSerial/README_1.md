# PadToSerial

[English](#english) | [日本語](#日本語)

---

# 日本語

PC につないだコントローラ（USB・Bluetooth）を、USB シリアル変換の TX から TTGO VGA32 のエミュレータ（このシリーズ）に送る Windows のアプリです。アタリ仕様のジョイスティックとジョイスティックコンバータの代わりに使えます。

## 必要なもの

- Windows 10 / 11 の PC
- **3.3V** の USB シリアル変換（CH340・CP2102・FT232 など。5V / 3.3V の切り替えがあるものは 3.3V にします）
- ジャンパワイヤ 2 本（2P を 4 ボタンで使うときは USB シリアル変換がもう 1 つ）

## つなぎ方

| USB シリアル変換 | TTGO VGA32 |
|---|---|
| TX | IO39（2 人・3 ボタン、SNES、MD 6 ボタンは 2 人分、1 人・4 ボタンは 1P） |
| GND | GND |
| 2 つ目の TX（1 人・4 ボタンの 2P。メガドライブ・PC エンジン） | IO34 |

VCC（5V / 3.3V）はつなぎません。TTGO は今までどおり自分の USB から電源を取ります。

## 使い方

1. コントローラを PC につなぎます。Bluetooth のもの（PS4・PS5・Switch Pro など）は、先に Windows の設定でペアリングします。
2. `PadToSerial.exe` を起動します。
3. 「送り方」を選びます。
   - **2 人・3 ボタン**: SNES 以外の全機種。1P と 2P を IO39 に送ります。
   - **1 人・4 ボタン**: メガドライブ・PC エンジン。1P を IO39 に送ります。2P は「IO34 へ」で選んだポートに送ります。
   - **SNES（2 人）**: SNES。1P と 2P を IO39 に送ります。
   - **MD 6 ボタン（2 人）**: メガドライブ。1P と 2P を IO39 に送ります。エミュレータの起動メニューの Pad は 6 BUTTONS にします。
4. 「TTGO の IO39 へ」で USB シリアル変換のポートを選びます。
5. 1P・2P のコントローラを選び、「送る」を押します。

- **ボタンの割り当て**: 枠をクリックしてから、コントローラのボタンを押します（右クリック = 消す、Esc = やめる）。「連射」の列に割り当てたボタンは、押している間連射になります。割り当てはコントローラの種類ごとに覚えます。
- **SNES の割り当て**: 上・下・左・右・①・②・X・Y・SELECT・START・SL・SR を割り当てられます（① ② は A・B、SL・SR は L・R）。方向には十字キーもボタンも割り当てられます。ほかの送り方の割り当てとは別に覚えます。
- **MD 6 ボタンの割り当て**: 上・下・左・右・A・B・C・X・Y・Z・MODE・START を割り当てられます。ほかの送り方の割り当てとは別に覚えます。
- 方向は十字キーです（SNES と MD 6 ボタンでは割り当てたもの）。「左スティックでも方向を入れる」で、スティックも使えます。
- 「起動したらすぐ送る」にすると、次から起動するだけで送ります。
- 窓を最小化しても送り続けます。

## 使えるコントローラ

- Xbox 型のコントローラ（XInput。4 台まで）
- Windows の「ゲーム コントローラーの設定」（joy.cpl）に出るもの（PS4・PS5・Switch Pro・汎用の USB パッドなど）

## ライセンス

MIT License（`LICENSE`）。Copyright (c) 2026 Kure Ichiro

---

# English

A Windows app that sends the controllers connected to your PC (USB or Bluetooth) to the TTGO VGA32 emulators of this collection, through the TX of a USB-serial adapter. It replaces the Atari-type joystick and the joystick converter.

## What you need

- A Windows 10 / 11 PC
- A **3.3 V** USB-serial adapter (CH340, CP2102, FT232, etc.; if it has a 5 V / 3.3 V switch, set it to 3.3 V)
- 2 jumper wires (and a second adapter to use player 2 with 4 buttons)

## Wiring

| USB-serial adapter | TTGO VGA32 |
|---|---|
| TX | IO39 (both players in the 3-button, SNES and MD 6-button modes, player 1 in the 4-button mode) |
| GND | GND |
| TX of a second adapter (player 2 with 4 buttons: Mega Drive, PC Engine) | IO34 |

Do not connect VCC (5 V / 3.3 V). The TTGO keeps its power from its own USB.

## How to use

1. Connect the controllers to the PC. Pair Bluetooth controllers (PS4, PS5, Switch Pro, etc.) in the Windows settings first.
2. Start `PadToSerial.exe`.
3. Choose the mode.
   - **2 players, 3 buttons**: all machines except the SNES. Players 1 and 2 are sent to IO39.
   - **1 player, 4 buttons**: Mega Drive, PC Engine. Player 1 is sent to IO39, player 2 to the port chosen in "To IO34".
   - **SNES (2 players)**: SNES. Players 1 and 2 are sent to IO39.
   - **MD 6 buttons (2 players)**: Mega Drive. Players 1 and 2 are sent to IO39. Set Pad to 6 BUTTONS in the emulator's boot menu.
4. In "To TTGO IO39", choose the port of the USB-serial adapter.
5. Choose the controllers for 1P and 2P, then press Start.

- **Assigning buttons**: click a box, then press a button on the controller (right-click = clear, Esc = cancel). A button in the Turbo column fires repeatedly while held. Assignments are kept for each kind of controller.
- **SNES assignments**: Up, Down, Left, Right, ①, ②, X, Y, SELECT, START, SL and SR can be assigned (① ② are A and B, SL / SR are L / R). Directions accept the D-pad as well as buttons. They are kept apart from the assignments of the other modes.
- **MD 6-button assignments**: Up, Down, Left, Right, A, B, C, X, Y, Z, MODE and START can be assigned. They are kept apart from the assignments of the other modes.
- The D-pad moves (in the SNES and MD 6-button modes, whatever is assigned). With "Left stick also moves", the stick works too.
- With "Start sending when launched", the app starts sending as soon as it is launched.
- It keeps sending while the window is minimized.

## Controllers

- Xbox-type controllers (XInput, up to 4)
- Anything listed in the Windows "Game Controllers" settings (joy.cpl): PS4, PS5, Switch Pro, generic USB pads, etc.

## License

MIT License (`LICENSE`). Copyright (c) 2026 Kure Ichiro
