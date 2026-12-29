// PadToSerial32 : Bluetoothコントローラ -> アタリ仕様シリアル出力 (ESP32無印)
// 必要: Arduino IDE のボードパッケージ "esp32_bluepad32" (Ricardo Quesada)
//       ボード: "ESP32 Dev Module" など。追加ライブラリは不要。
#include <Bluepad32.h>
#include <WiFi.h>
#include <WebServer.h>
#include <Preferences.h>
#include "index_html.h"

#define PIN_TX1    25
#define PIN_TX2    26
#define PIN_MODE   27
#define PIN_SETUP   0
#define PIN_LED     2
#define AP_SSID    "PadToSerial32"
#define AP_PASS    "padserial"

struct Cfg {
  uint8_t ver, bootMode, apBoot, autoSend, swap, lstick, dead;
  uint16_t period;
  uint32_t baud;
  int8_t hold[2][4], turbo[2][4];
  int8_t combo[2];
  uint8_t ps3;
};
#define SNES_ITEMS 12
struct SnesMap { uint8_t ver; int8_t hold[2][SNES_ITEMS], turbo[2][SNES_ITEMS]; };
struct Btn { uint32_t t0; bool fired; };

Cfg cfg;
SnesMap md6;    // MD/PCE/SNES: 上,下,左,右,START,MODE,A,B,C,X,Y,Z の順
Preferences pref;
WebServer web(80);
ControllerPtr pads[2];
bool padGeneric[2];
const uint16_t LED_MS[2] = {500, 1000};  // 0=3ボタン 1=MD/PCE/SNES

uint8_t mode;
bool sending, apOn;
uint32_t testMask[2], testUntil[2];

void defaults() {
  memset(&cfg, 0, sizeof(cfg));
  cfg.ver = 5; cfg.bootMode = 1; cfg.apBoot = 1; cfg.combo[0] = 8; cfg.combo[1] = 9;
   cfg.dead = 50; cfg.period = 12; cfg.baud = 115200;
  for (int p = 0; p < 2; p++) for (int b = 0; b < 4; b++) { cfg.hold[p][b] = b; cfg.turbo[p][b] = -1; }
  static const int8_t md[SNES_ITEMS] = {16, 17, 18, 19, 12, 11, 2, 0, 1, 6, 3, 7};
  md6.ver = 1;
  for (int p = 0; p < 2; p++) for (int b = 0; b < SNES_ITEMS; b++) { md6.hold[p][b] = md[b]; md6.turbo[p][b] = -1; }
}
void loadCfg() {
  defaults();
  Cfg t;
  if (pref.getBytes("cfg", &t, sizeof(t)) == sizeof(t) &&
      (t.ver >= 2 && t.ver <= 5)) {
    if (t.ver == 2) { t.ps3 = 0; t.ver = 3; }
    if (t.ver == 3) {
      t.bootMode = t.bootMode == 1 ? 0 : (t.bootMode == 2 ? 1 : (t.bootMode == 3 ? 2 : 0));
      t.ver = 4;
    }
    if (t.ver == 4) {                       // SNESモードをなくした: 1(SNES)と2(MD/PCE)は1にまとめる
      t.bootMode = t.bootMode == 0 ? 0 : 1;
      t.ver = 5;
    }
    cfg = t;
  }
  if (cfg.bootMode > 1) cfg.bootMode = 1;
  SnesMap s;
  if (pref.getBytes("md6", &s, sizeof(s)) == sizeof(s) && s.ver == 1) md6 = s;
}
void saveCfg() { pref.putBytes("cfg", &cfg, sizeof(cfg)); pref.putBytes("md6", &md6, sizeof(md6)); }

void beginSerial() {
  Serial1.end(); Serial2.end();
  Serial1.begin(cfg.baud, SERIAL_8N1, -1, PIN_TX1);
  Serial2.begin(cfg.baud, SERIAL_8N1, -1, PIN_TX2);
}

void onConnected(ControllerPtr c) {
  ControllerProperties pr = c->getProperties();
  Serial.printf("[BT] connected: %s  VID=0x%04x PID=0x%04x\n", c->getModelName().c_str(), pr.vendor_id, pr.product_id);
  for (int i = 0; i < 2; i++) if (!pads[i]) {
    pads[i] = c;
    padGeneric[i] = String(c->getModelName()) == "Generic";
    Serial.printf("[BT] assigned to slot %d%s\n", i + 1, padGeneric[i] ? " (generic)" : "");
    return;
  }
  Serial.println("[BT] already 2 controllers: disconnecting");
  c->disconnect();
}
void onDisconnected(ControllerPtr c) {
  Serial.println("[BT] disconnected");
  for (int i = 0; i < 2; i++) if (pads[i] == c) { pads[i] = nullptr; padGeneric[i] = false; }
}
ControllerPtr padOf(int p) { return pads[cfg.swap ? 1 - p : p]; }

uint32_t ps3Remap(uint32_t r) {
  uint32_t m = 0;
  if (r & (1UL << 9))  m |= 1UL << 0;
  if (r & (1UL << 8))  m |= 1UL << 1;
  if (r & (1UL << 10)) m |= 1UL << 3;
  if (r & (1UL << 11)) m |= 1UL << 4;
  if (r & (1UL << 12)) m |= 1UL << 5;
  if (r & (1UL << 1))  m |= 1UL << 8;
  if (r & (1UL << 0))  m |= 1UL << 11;
  if (r & (1UL << 2))  m |= 1UL << 12;
  if (r & (1UL << 3))  m |= 1UL << 16;
  if (r & (1UL << 4))  m |= 1UL << 17;
  if (r & (1UL << 5))  m |= 1UL << 18;
  return m;
}

uint32_t readMask(int p, int16_t &lx, int16_t &ly) {
  uint32_t m = 0;
  lx = ly = 0;
  ControllerPtr c = padOf(p);
  if (c && c->isConnected()) {
    m = c->buttons() | ((uint32_t)(c->miscButtons() & 0xF) << 10);
    if (cfg.ps3 && padGeneric[c == pads[0] ? 0 : 1]) m = ps3Remap(m);
    uint8_t d = c->dpad();
    if (d & 0x01) m |= 1UL << 16;
    if (d & 0x02) m |= 1UL << 17;
    if (d & 0x08) m |= 1UL << 18;
    if (d & 0x04) m |= 1UL << 19;
    lx = c->axisX(); ly = c->axisY();
  }
  if (millis() < testUntil[p]) m |= testMask[p];
  return m;
}

uint32_t readPad(int p) {
  int16_t lx, ly;
  uint32_t m = readMask(p, lx, ly);
  if (cfg.lstick) {
    int th = cfg.dead * 5;
    if (ly < -th) m |= 1UL << 16;
    if (ly >  th) m |= 1UL << 17;
    if (lx < -th) m |= 1UL << 18;
    if (lx >  th) m |= 1UL << 19;
  }
  return m;
}
uint8_t turboPhase() { return (millis() / 40) & 1; }

bool assignedOn(uint32_t m, int8_t h, int8_t t, uint8_t ph, int b) {
  if (t >= 0 && ((m >> t) & 1)) return ph == (b & 1);
  return h >= 0 && ((m >> h) & 1);
}

uint8_t encode(int p) {
  uint32_t m = readPad(p);
  uint8_t v = 0xFF, ph = turboPhase();
  for (int b = 0; b < 4; b++) if (m & (1UL << (16 + b))) v &= ~(1 << b);
  for (int b = 0; b < 4; b++) {
    if (!assignedOn(m, cfg.hold[p][b], cfg.turbo[p][b], ph, b)) continue;
    if (b < 3) v &= ~(1 << (4 + b));
  }
  if (mode == 0 && p == 0) v &= ~0x80;
  return v;
}

// MD/PCE/SNES の4バイト形式 (bit7=1P/2P, bit6=組)
void encode12(const SnesMap &map, int p, uint8_t *out) {
  uint32_t m = readPad(p);
  uint8_t ph = turboPhase();
  for (int s = 0; s < 2; s++) {
    uint8_t v = 0x3F | (s << 6) | (p << 7);
    for (int i = 0; i < 6; i++) {
      int b = s * 6 + i;
      if (assignedOn(m, map.hold[p][b], map.turbo[p][b], ph, b)) v &= ~(1 << i);
    }
    out[s] = v;
  }
}

void apStart() {
  WiFi.mode(WIFI_AP);
  bool ok = WiFi.softAP(AP_SSID, AP_PASS);
  web.begin();
  apOn = true;
  Serial.printf("[WiFi] AP %s  SSID=%s  PASS=%s  IP=%s\n", ok ? "started" : "FAILED", AP_SSID, AP_PASS,
                WiFi.softAPIP().toString().c_str());
}
void apStop()  { web.stop(); WiFi.softAPdisconnect(true); WiFi.mode(WIFI_OFF); apOn = false; Serial.println("[WiFi] AP stopped"); }

void sendJson(const String &s) { web.send(200, "application/json", s); }

void hState() {
  String s = "{\"mode\":" + String(mode) + ",\"send\":" + (sending ? 1 : 0) + ",\"pads\":[";
  for (int p = 0; p < 2; p++) {
    int16_t lx, ly;
    uint32_t m = readMask(p, lx, ly);
    ControllerPtr c = padOf(p);
    bool ok = c && c->isConnected();
    if (p) s += ",";
    s += "{\"c\":" + String(ok ? 1 : 0) + ",\"n\":\"" + (ok ? String(c->getModelName().c_str()) : String("")) + "\",\"m\":" + String(m) + "}";
  }
  sendJson(s + "]}");
}
String list(const int8_t *a, int n) {
  String s = "[";
  for (int i = 0; i < n; i++) s += String(a[i]) + (i < n - 1 ? "," : "");
  return s + "]";
}
void hCfgGet() {
  sendJson("{\"boot\":" + String(cfg.bootMode) + ",\"ap\":" + cfg.apBoot + ",\"auto\":" + cfg.autoSend +
           ",\"swap\":" + cfg.swap + ",\"ls\":" + cfg.lstick + ",\"dead\":" + cfg.dead + ",\"ps3\":" + cfg.ps3 +
           ",\"per\":" + cfg.period + ",\"baud\":" + cfg.baud +
           ",\"h\":" + list(cfg.hold[0], 8) + ",\"t\":" + list(cfg.turbo[0], 8) +
           ",\"mh\":" + list(md6.hold[0], 2 * SNES_ITEMS) + ",\"mt\":" + list(md6.turbo[0], 2 * SNES_ITEMS) +
           ",\"cb\":[" + String(cfg.combo[0]) + "," + String(cfg.combo[1]) + "]}");
}
void parseList(const String &s, int8_t *out, int n) {
  if (!s.length()) return;
  int pos = 0;
  for (int i = 0; i < n; i++) {
    int c = s.indexOf(',', pos);
    int v = (c < 0 ? s.substring(pos) : s.substring(pos, c)).toInt();
    out[i] = (v >= 0 && v <= 19) ? v : -1;
    if (c < 0) break;
    pos = c + 1;
  }
}
void hCfgPost() {
  cfg.bootMode = constrain(web.arg("boot").toInt(), 0, 1);
  cfg.apBoot   = web.arg("ap").toInt() ? 1 : 0;
  cfg.autoSend = web.arg("auto").toInt() ? 1 : 0;
  cfg.swap     = web.arg("swap").toInt() ? 1 : 0;
  cfg.lstick   = web.arg("ls").toInt() ? 1 : 0;
  cfg.ps3      = web.arg("ps3").toInt() ? 1 : 0;
  cfg.dead     = constrain(web.arg("dead").toInt(), 0, 100);
  cfg.period   = constrain(web.arg("per").toInt(), 4, 100);
  cfg.baud     = constrain((long)web.arg("baud").toInt(), 300L, 2000000L);
  parseList(web.arg("h"), cfg.hold[0], 8);
  parseList(web.arg("t"), cfg.turbo[0], 8);
  parseList(web.arg("mh"), md6.hold[0], 2 * SNES_ITEMS);
  parseList(web.arg("mt"), md6.turbo[0], 2 * SNES_ITEMS);
  String cb = web.arg("cb");
  int ci = cb.indexOf(',');
  int ca = ci < 0 ? -1 : cb.substring(0, ci).toInt(), cc = ci < 0 ? -1 : cb.substring(ci + 1).toInt();
  if (ca < 0 || ca > 19 || cc < 0 || cc > 19 || ca == cc) ca = cc = -1;
  cfg.combo[0] = ca; cfg.combo[1] = cc;
  saveCfg();
  beginSerial();
  sendJson("{\"ok\":1}");
}

void setupWeb() {
  web.on("/", []() { web.send_P(200, "text/html; charset=utf-8", INDEX_HTML); });
  web.on("/api/state", hState);
  web.on("/api/cfg", HTTP_GET, hCfgGet);
  web.on("/api/cfg", HTTP_POST, hCfgPost);
  web.on("/api/send", []() { sending = web.arg("on").toInt(); sendJson("{}"); });
  web.on("/api/mode", []() { mode = constrain(web.arg("m").toInt(), 0, 1); sendJson("{}"); });
  web.on("/api/test", []() {
    int p = web.arg("p").toInt() ? 1 : 0;
    testMask[p] = strtoul(web.arg("v").c_str(), nullptr, 10);
    testUntil[p] = millis() + 300;
    sendJson("{}");
  });
  web.on("/api/forget", []() { BP32.forgetBluetoothKeys(); sendJson("{}"); });
}

bool longPress(Btn &b, bool down) {
  if (down) {
    if (!b.t0) b.t0 = millis() | 1;
    if (!b.fired && millis() - b.t0 >= 1000) { b.fired = true; return true; }
  } else { b.t0 = 0; b.fired = false; }
  return false;
}
Btn btnMode, btnCombo, btnSetup;

bool comboHeld() {
  if (cfg.combo[0] < 0 || cfg.combo[1] < 0) return false;
  for (int p = 0; p < 2; p++) {
    int16_t lx, ly;
    uint32_t m = readMask(p, lx, ly);
    if (((m >> cfg.combo[0]) & 1) && ((m >> cfg.combo[1]) & 1)) return true;
  }
  return false;
}

void setup() {
  Serial.begin(115200);
  Serial.println("PadToSerial32 start");
  pinMode(PIN_MODE, INPUT_PULLUP);
  pinMode(PIN_SETUP, INPUT_PULLUP);
  pinMode(PIN_LED, OUTPUT);
  pref.begin("pad32", false);
  loadCfg();
  mode = cfg.bootMode <= 1 ? cfg.bootMode : 1;
  sending = cfg.autoSend;
  beginSerial();
  BP32.setup(&onConnected, &onDisconnected);
  setupWeb();
  if (cfg.apBoot) apStart();
}

void loop() {
  BP32.update();
  if (apOn) web.handleClient();

  if (longPress(btnMode, digitalRead(PIN_MODE) == LOW) | longPress(btnCombo, comboHeld())) mode = (mode + 1) % 2;
  if (longPress(btnSetup, digitalRead(PIN_SETUP) == LOW)) { if (apOn) apStop(); else apStart(); }

  static uint32_t last;
  uint32_t now = millis();
  if (sending && now - last >= cfg.period) {
    last += cfg.period;
    if (now - last >= cfg.period) last = now;
    if (mode >= 1) {
      uint8_t buf[4]; encode12(md6, 0, buf); encode12(md6, 1, buf + 2); Serial1.write(buf, 4);
    }
    else {
      uint8_t a = encode(0), b = encode(1);
      uint8_t buf[2] = {a, b}; Serial1.write(buf, 2);
    }
  }
  digitalWrite(PIN_LED, (now / LED_MS[mode]) & 1);
  delay(1);
}
