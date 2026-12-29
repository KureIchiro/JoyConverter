# PadToSerial

[English](#english) | [日本語](#日本語)

---

# 日本語

PC につないだコントローラ（USB・Bluetooth）を、USB シリアル変換の TX から TTGO VGA32 のエミュレータ（このシリーズ）に送る Windows のアプリです。アタリ仕様のジョイスティックとジョイスティックコンバータの代わりに使えます。

## 必要なもの

- Windows 10 / 11 の PC
- **3.3V** の USB シリアル変換（CH340・CP2102・FT232 など。5V / 3.3V の切り替えがあるものは 3.3V にします）
- ジャンパワイヤ 2 本

## つなぎ方

| USB シリアル変換 | TTGO VGA32 |
|---|---|
| TX | IO39（1P・2P の 2 人分） |
| GND | GND |

VCC（5V / 3.3V）はつなぎません。TTGO は今までどおり自分の USB から電源を取ります。

## 使い方

1. コントローラを PC につなぎます。Bluetooth のもの（PS4・PS5・Switch Pro など）は、先に Windows の設定でペアリングします。
2. `PadToSerial.exe` を起動します。
3. 「送り方」を選びます。
   - **MD/PCE/SNES（2 人）**（初期値）: メガドライブ・PC エンジン・SNES。1 人 2 バイトで送ります。
   - **2 人・3 ボタン**: 1 バイトの形式を受け付ける、そのほかの機種。
4. 「TTGO の IO39 へ」で USB シリアル変換のポートを選びます。
5. 1P・2P のコントローラを選び、「送る」を押します。

- **ボタンの割り当て**: 枠をクリックしてから、コントローラのボタンを押します（右クリック = 消す、Esc = やめる）。「連射」の列に割り当てたボタンは、押している間連射になります。割り当てはコントローラの種類ごとに覚えます。
| 割り当ての項目（MD） | A | B | C | X | Y | Z | MODE | START |
|---|---|---|---|---|---|---|---|---|
| PC エンジン | − | II | I | − | − | − | SELECT | RUN |
| SNES | Y | B | A | L | X | R | SELECT | START |

- **MD/PCE/SNES の割り当て**: 上・下・左・右・A・B・C・X・Y・Z・MODE・START を割り当てられます。3 ボタンの割り当てとは別に覚えます。初期値は PS の配置で □=A、×=B、○=C、L2=X、△=Y、R2=Z、SELECT=MODE です。割り当てたボタンだけが効きます。
- SNES では A=Y、B=B、C=A、X=L、Y=X、Z=R、MODE=SELECT になります。起動メニューは ○ が決定、× が戻るです。
- 方向は十字キーです（MD/PCE/SNES では割り当てたもの）。「左スティックでも方向を入れる」で、スティックも使えます。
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
- 2 jumper wires

## Wiring

| USB-serial adapter | TTGO VGA32 |
|---|---|
| TX | IO39 (both players) |
| GND | GND |

Do not connect VCC (5 V / 3.3 V). The TTGO keeps its power from its own USB.

## How to use

1. Connect the controllers to the PC. Pair Bluetooth controllers (PS4, PS5, Switch Pro, etc.) in the Windows settings first.
2. Start `PadToSerial.exe`.
3. Choose the mode.
   - **MD/PCE/SNES (2 players)** (default): Mega Drive, PC Engine, SNES. 2 bytes per player.
   - **2 players, 3 buttons**: other machines that read the 1-byte format.
4. In "To TTGO IO39", choose the port of the USB-serial adapter.
5. Choose the controllers for 1P and 2P, then press Start.

- **Assigning buttons**: click a box, then press a button on the controller (right-click = clear, Esc = cancel). A button in the Turbo column fires repeatedly while held. Assignments are kept for each kind of controller.
| Item (MD) | A | B | C | X | Y | Z | MODE | START |
|---|---|---|---|---|---|---|---|---|
| PC Engine | − | II | I | − | − | − | SELECT | RUN |
| SNES | Y | B | A | L | X | R | SELECT | START |

- **MD/PCE/SNES assignments**: Up, Down, Left, Right, A, B, C, X, Y, Z, MODE and START can be assigned, apart from the 3-button ones. Defaults in PS terms: Square = A, Cross = B, Circle = C, L2 = X, Triangle = Y, R2 = Z, SELECT = MODE. Only assigned buttons have an effect.
- On the SNES these are A = Y, B = B, C = A, X = L, Y = X, Z = R, MODE = SELECT. In the boot menus Circle is OK and Cross is back.
- The D-pad moves (in the MD/PCE/SNES mode, whatever is assigned). With "Left stick also moves", the stick works too.
- With "Start sending when launched", the app starts sending as soon as it is launched.
- It keeps sending while the window is minimized.

## Controllers

- Xbox-type controllers (XInput, up to 4)
- Anything listed in the Windows "Game Controllers" settings (joy.cpl): PS4, PS5, Switch Pro, generic USB pads, etc.

## License

MIT License (`LICENSE`). Copyright (c) 2026 Kure Ichiro
