# How to make a PS controller to STM32 adapter

[English](#english) | [日本語](#日本語) | [README](README.md)

## English

Take the controller socket out of a cheap "PS2 controller to USB adapter" and solder DuPont cables cut in half to it.

![Finished adapter](images/connector.jpg)

### What you need

| Part | Qty (per player) | Notes |
|---|---|---|
| PS2 controller to USB adapter | 1 | [Example of the product used](https://www.amazon.co.jp/dp/B0DT483WY2) |
| DuPont cable (female-female, ideally 7 colors) | 4 | Cut in half to get 8 wires; 7 are used |
| Heat-shrink tube (about 2 mm inner diameter) | A little | Insulates the terminals |
| Tape for labels | A little | Write the destination |
| Hot glue or similar | A little | Holds the wires |

Tools: soldering iron, solder, nippers, wire stripper, cutter, multimeter (continuity check)

For two players, make a second one, and join the shared lines as described in "Adding player 2" below.

### Steps

#### 1. Take the adapter apart

1. Work with the USB plug disconnected.
2. Open the case along its seam with a cutter or similar. It may be glued tightly; be careful not to cut yourself.
3. Take out the controller socket (the black part with the row of terminals).
4. If a circuit board or the original cable is attached, desolder or cut it off the terminals. Do not force the terminals, as they break easily at the base.

The inside differs between products and production runs. In the photo, half of the case is kept as a cover for the terminals.

#### 2. Check the pin numbers

Pins 1 to 7 of the 9 are used. The rear terminals come straight out of the socket, so they match the hole positions seen from outside. In the orientation of the photo (socket to the left, solder side facing you), **pin 1 is at the top**.

| Pin | Wire color in the photo | Signal | STM32 (1P) | STM32 (2P) |
|---|---|---|---|---|
| 1 | Brown | DATA | PA5 | PA7 |
| 2 | Red | COMMAND | PA1 | PA1 (shared) |
| 3 | Orange | Motor power | Do not connect | Do not connect |
| 4 | Yellow | GND | GND | GND |
| 5 | Green | Power | 3.3 V | 3.3 V |
| 6 | Blue | ATT | PA4 | PA6 |
| 7 | Purple | CLOCK | PA3 | PA3 (shared) |
| 8 | - | ACK | Not used | Not used |
| 9 | - | Spare / power | Not used | Not used |

#### 3. Prepare the cables

1. Cut the female-female DuPont cables in half.
2. Strip about 3 mm from the cut ends and tin them.
3. Cut the heat-shrink tube into pieces of about 1 cm and slide them onto the wires **before soldering**.

#### 4. Solder

1. Put a little solder on the terminals too.
2. Solder from pin 1 in order, following the colors in the table. Keep it short, because a long heat melts the plastic.
3. Slide the tubes up to the terminals and shrink them. Neighboring terminals must not touch.
4. Fix the wire exit with glue so that pulling a wire does not strain the solder joints.

#### 5. Label

Label each wire with its destination (PA1, PA3, PA4, PA5, 3.3, GND). Pin 3 (orange) is not used, so cover its end with tape or similar.

#### 6. Check before powering on

With the multimeter, check that:

- each terminal is connected to the end of its wire
- neighboring wires are not connected to each other
- **3.3 V and GND are not connected**

### Connecting to the STM32

Connect with the power off.

After connecting, reinforce the connectors plugged into the STM32 with masking tape or similar. This makes them harder to pull out.

![Connected to the STM32](images/assembled.jpg)

Connect USB and check the LED on PC13.

| LED | State |
|---|---|
| 1 s on, 1 s off | The player 1 controller is detected (MD/PCE/SNES mode) |
| Rapid flashing (about every 0.1 s) | Not detected |

If it is not detected, check the DATA and ATT wiring, 3.3 V and GND. If it is unstable, add a 1k-10k ohm resistor between DATA and 3.3 V.

### Adding player 2

CLOCK, COMMAND, 3.3 V and GND are shared by both players. DATA and ATT are separate. An STM32 pin takes only one DuPont connector, so the shared wires have to be branched.

| Signal | STM32 | How to connect |
|---|---|---|
| CLOCK | PA3 | Join the 1P and 2P wires |
| COMMAND | PA1 | Join the 1P and 2P wires |
| 3.3V, GND | 3.3V, GND | Join, or use other 3.3V / GND pins on the board |
| DATA | 1P = PA5, 2P = PA7 | Separate |
| ATT | 1P = PA4, 2P = PA6 | Separate |

To join wires, solder the ends of the 1P and 2P wires together onto one cut DuPont cable (one connector), and cover the joint with heat-shrink tube. Slide the tube on before soldering. A small breadboard or a Y-branch cable also works.

### Cautions

- Use 3.3 V power. Do not feed 5 V into the STM32 GPIO.
- Do not connect a supply of 7.5 V or more to pin 9.
- The modified adapter can no longer be used as a USB adapter.

---

## 日本語

安価な「PS2コントローラ → USB変換アダプタ」からコントローラの差し込み口を取り出し、半分に切ったデュポンケーブルを半田付けします。

![完成したアダプタ](images/connector.jpg)

### 用意するもの

| 部品 | 数（1P分） | 備考 |
|---|---|---|
| PS2コントローラ → USB変換アダプタ | 1 | [使用した商品の例](https://www.amazon.co.jp/dp/B0DT483WY2) |
| デュポンケーブル（メス-メス、できれば7色） | 4本 | 半分に切ると8本。7本使います |
| 熱収縮チューブ（内径2mm前後） | 少量 | 端子の絶縁 |
| ラベル用のテープ | 少量 | 行き先を書く |
| グルー（ホットボンドなど） | 少量 | 線の固定 |

工具: 半田ごて、はんだ、ニッパー、ワイヤストリッパー、カッター、テスター（導通チェック）

2人で遊ぶ場合は、同じものをもう1組作り、下の「2Pを追加する場合」のように共通の線をまとめます。

### 作り方

#### 1. アダプタを分解する

1. USBプラグを抜いた状態で作業します。
2. ケースの合わせ目にカッターなどを入れて開けます。接着されていて固い場合があります。手を切らないように注意してください。
3. コントローラの差し込み口（端子が並んだ黒い部品）を取り出します。
4. 基板や元のケーブルが付いている場合は、端子との半田を外すか、切り離します。端子は根元から折れやすいので、力をかけないでください。

中の構造は、商品や製造時期によって違います。写真の例では、ケースの半分を端子のカバーとして残しています。

#### 2. 端子の番号を確認する

使うのは9本のうち1〜7番です。後ろの端子は差し込み口の並びがそのまま出ているので、外から見た穴の位置と一致します。写真の向き（差し込み口が左、半田付けする側が手前）では、**上から1番**です。

| ピン | 写真の線の色 | 信号 | STM32（1P） | STM32（2P） |
|---|---|---|---|---|
| 1 | 茶 | DATA | PA5 | PA7 |
| 2 | 赤 | COMMAND | PA1 | PA1（共通） |
| 3 | 橙 | モーター電源 | 接続しない | 接続しない |
| 4 | 黄 | GND | GND | GND |
| 5 | 緑 | 電源 | 3.3V | 3.3V |
| 6 | 青 | ATT | PA4 | PA6 |
| 7 | 紫 | CLOCK | PA3 | PA3（共通） |
| 8 | − | ACK | 使わない | 使わない |
| 9 | − | 予備 / 電源 | 使わない | 使わない |

#### 3. ケーブルを準備する

1. メス-メスのデュポンケーブルを半分に切ります。
2. 切った側の被覆を3mmほどむき、予備はんだをします。
3. 熱収縮チューブを1cmほどに切り、**半田付けの前に**線へ通しておきます。

#### 4. 半田付けする

1. 端子にも少量のはんだを付けます。
2. 表の色に合わせて、1番から順に半田付けします。こてを長く当てると樹脂が溶けるので、短時間で済ませます。
3. チューブを端子までずらし、熱で縮めます。隣の端子と触れないようにしてください。
4. 線の出口をグルーで固定し、引っ張っても半田部分に力がかからないようにします。

#### 5. ラベルを付ける

コネクタ側に、行き先（PA1、PA3、PA4、PA5、3.3、GND）を書いて貼ります。3番（橙）は使わないので、端子をテープなどでふさぎます。

#### 6. 通電前に確認する

テスターで次を確認します。

- 各端子と、対応する線の先がつながっている
- 隣り合う線どうしがつながっていない
- **3.3VとGNDがつながっていない**

### STM32につなぐ

電源を切った状態でつなぎます。

接続できたら、STM32に差し込んだ部分をマスキングテープなどで補強すると、抜けにくくなります。

![STM32に接続した状態](images/assembled.jpg)

USBをつないでPC13のLEDを確認します。

| LED | 状態 |
|---|---|
| 1秒ごとに点灯・消灯 | 1Pのコントローラを認識している（MD/PCE/SNESモード） |
| 速く点滅（約0.1秒ごと） | 認識していない |

認識しない場合は、DATAとATTの配線、3.3V、GNDを確認してください。不安定な場合は、DATAと3.3Vの間に1k〜10kΩの抵抗を追加します。

### 2Pを追加する場合

CLOCK、COMMAND、3.3V、GNDは1Pと2Pで共通、DATAとATTは別々です。STM32の1つのピンにはデュポンのコネクタを1個しか挿せないので、共通の線は分岐が必要です。

| 信号 | STM32 | つなぎ方 |
|---|---|---|
| CLOCK | PA3 | 1Pと2Pの線をまとめる |
| COMMAND | PA1 | 1Pと2Pの線をまとめる |
| 3.3V、GND | 3.3V、GND | まとめるか、ボードのほかの3.3V・GNDピンを使う |
| DATA | 1P = PA5、2P = PA7 | 別々 |
| ATT | 1P = PA4、2P = PA6 | 別々 |

まとめる場合は、1Pと2Pの線の先を、半分に切ったデュポンケーブル1本（コネクタ1個）にまとめて半田付けし、熱収縮チューブでおおいます。チューブは半田付けの前に通しておきます。小さなブレッドボードや二股の分岐ケーブルを使う方法もあります。

### 注意

- 電源は3.3Vを使います。STM32のGPIOに5Vを入れないでください。
- 9番の端子に7.5V以上の電源をつながないでください。
- 改造したアダプタは、元のUSB変換アダプタとしては使えなくなります。
