// PadToSerial: 窓
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Management;
using System.Windows.Forms;

namespace PadToSerial
{
    sealed class MainForm : Form
    {
        readonly bool renderOnly;
        readonly Settings settings;
        readonly Sender output = new Sender();
        readonly Dictionary<string, Mapping> maps = new Dictionary<string, Mapping>();
        readonly Dictionary<string, Mapping> snesMaps = new Dictionary<string, Mapping>();
        readonly Stopwatch clock = Stopwatch.StartNew();
        readonly Timer timer = new Timer();
        readonly PlayerPanel[] players = new PlayerPanel[2];
        List<PadDevice> pads = new List<PadDevice>();

        RadioButton rb3, rb4, rbSnes;
        ComboBox cbPort1, cbPort2;
        Button btnStart;
        Label lblStatus, lblPort2, lblHint;
        CheckBox chkAuto, chkStick;
        bool loading;

        int learnPlayer = -1, learnRow, learnCol;
        ulong learnBase;
        long learnUntil;

        SendMode Mode { get { return rbSnes.Checked ? SendMode.Snes : rb4.Checked ? SendMode.One4 : SendMode.Two3; } }

        public MainForm(string renderMode)
        {
            renderOnly = renderMode != null;
            settings = renderOnly ? new Settings { Mode = renderMode } : Settings.Load();
            Text = "PadToSerial";
            Font = SystemFonts.MessageBoxFont;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            KeyPreview = true;
            int u = Font.Height;

            var root = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Location = new Point(u / 2, u / 2), Margin = new Padding(0, 0, u / 2, u / 2) };
            var gOut = BuildOutput(u);
            root.Controls.Add(gOut, 0, 0);
            root.SetColumnSpan(gOut, 2);
            for (int i = 0; i < 2; i++)
            {
                players[i] = new PlayerPanel(this, i, u);
                root.Controls.Add(players[i].Box, i, 1);
            }
            var bottom = BuildBottom(u);
            root.Controls.Add(bottom, 0, 2);
            root.SetColumnSpan(bottom, 2);
            Controls.Add(root);

            loading = true;
            rb4.Checked = settings.Mode == "4";
            rbSnes.Checked = settings.Mode == "S";
            rb3.Checked = !rb4.Checked && !rbSnes.Checked;
            chkAuto.Checked = settings.AutoStart;
            chkStick.Checked = settings.UseStick;
            players[0].Key = settings.Pad1;
            players[1].Key = settings.Pad2;
            FillPorts();
            FillPads();
            loading = false;
            UpdateModeUi();
            output.UseStick = chkStick.Checked;
            lblStatus.Text = Tx.T("止まっています", "Stopped");

            timer.Interval = 30;
            timer.Tick += (s, e) => Tick();
            if (!renderOnly)
            {
                timer.Start();
                if (settings.AutoStart && cbPort1.SelectedItem is PortItem) StartSending();
            }
        }

        protected override bool ShowWithoutActivation { get { return renderOnly; } }

        static GroupBox NewGroup(string text)
        {
            return new GroupBox { Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill };
        }

        static TableLayoutPanel NewTable(int columns)
        {
            return new TableLayoutPanel { ColumnCount = columns, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill };
        }

        static Label NewLabel(string text)
        {
            return new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 6, 3, 3) };
        }

        static FlowLayoutPanel NewFlow()
        {
            return new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        }

        Control BuildOutput(int u)
        {
            var g = NewGroup(Tx.T("出力(USB シリアル変換の TX から送る)", "Output (sent from the TX of a USB-serial adapter)"));
            var t = NewTable(3);
            g.Controls.Add(t);

            rb3 = new RadioButton { Text = Tx.T("2 人・3 ボタン(SNES 以外)", "2 players, 3 buttons (all but SNES)"), AutoSize = true };
            rb4 = new RadioButton { Text = Tx.T("1 人・4 ボタン(メガドライブ・PC エンジン)", "1 player, 4 buttons (Mega Drive, PC Engine)"), AutoSize = true };
            var modes = NewFlow();
            modes.Controls.Add(rb3);
            modes.Controls.Add(rb4);
            rbSnes = new RadioButton { Text = Tx.T("SNES(2 人)", "SNES (2 players)"), AutoSize = true };
            modes.Controls.Add(rbSnes);
            t.Controls.Add(NewLabel(Tx.T("送り方", "Mode")), 0, 0);
            t.Controls.Add(modes, 1, 0);
            t.SetColumnSpan(modes, 2);

            cbPort1 = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = u * 24 };
            cbPort2 = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = u * 24 };
            var btnPorts = new Button { Text = Tx.T("ポートを探し直す", "Find ports again"), AutoSize = true };
            lblPort2 = NewLabel(Tx.T("IO34 へ(2P。4 ボタンのとき)", "To IO34 (2P, 4 buttons)"));
            t.Controls.Add(NewLabel(Tx.T("TTGO の IO39 へ", "To TTGO IO39")), 0, 1);
            t.Controls.Add(cbPort1, 1, 1);
            t.Controls.Add(btnPorts, 2, 1);
            t.Controls.Add(lblPort2, 0, 2);
            t.Controls.Add(cbPort2, 1, 2);

            btnStart = new Button { Text = Tx.T("送る", "Start"), AutoSize = true, MinimumSize = new Size(u * 7, (int)(u * 1.9)) };
            lblStatus = new Label { AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(8, 3, 3, 3), MaximumSize = new Size(u * 30, 0) };
            var row = NewFlow();
            row.Controls.Add(btnStart);
            row.Controls.Add(lblStatus);
            t.Controls.Add(row, 0, 3);
            t.SetColumnSpan(row, 3);
            chkAuto = new CheckBox { Text = Tx.T("起動したらすぐ送る", "Start sending when launched"), AutoSize = true };
            t.Controls.Add(chkAuto, 0, 4);
            t.SetColumnSpan(chkAuto, 3);

            foreach (var rb in new[] { rb3, rb4, rbSnes })
                rb.CheckedChanged += (s, e) => { if (!loading && ((RadioButton)s).Checked) ModeChanged(); };
            cbPort1.SelectedIndexChanged += (s, e) => { if (!loading) RestartIfRunning(); };
            cbPort2.SelectedIndexChanged += (s, e) => { if (!loading) { UpdateModeUi(); RestartIfRunning(); } };
            btnPorts.Click += (s, e) => { FillPorts(); RestartIfRunning(); };
            btnStart.Click += (s, e) => { if (output.Running) StopSending(); else StartSending(); };
            return g;
        }

        Control BuildBottom(int u)
        {
            var t = NewTable(1);
            var row = NewFlow();
            chkStick = new CheckBox { Text = Tx.T("左スティックでも方向を入れる", "Left stick also moves"), AutoSize = true, Margin = new Padding(3, 6, 12, 3) };
            var btnPads = new Button { Text = Tx.T("コントローラを探し直す", "Find controllers again"), AutoSize = true };
            row.Controls.Add(chkStick);
            row.Controls.Add(btnPads);
            t.Controls.Add(row, 0, 0);
            lblHint = new Label { AutoSize = true, MaximumSize = new Size(u * 46, 0), ForeColor = SystemColors.GrayText };
            t.Controls.Add(lblHint, 0, 1);
            chkStick.CheckedChanged += (s, e) => { output.UseStick = chkStick.Checked; };
            btnPads.Click += (s, e) => FillPads();
            return t;
        }

        static string SelectedPort(ComboBox cb)
        {
            var p = cb.SelectedItem as PortItem;
            return p == null ? null : p.Port;
        }

        void FillPorts()
        {
            string p1 = SelectedPort(cbPort1) ?? settings.Port1;
            string p2 = cbPort2.Items.Count > 0 ? (SelectedPort(cbPort2) ?? "") : settings.Port2;
            bool was = loading;
            loading = true;
            var list = PortItem.Find();
            cbPort1.Items.Clear();
            cbPort2.Items.Clear();
            cbPort2.Items.Add(Tx.T("(使わない)", "(not used)"));
            foreach (var p in list) { cbPort1.Items.Add(p); cbPort2.Items.Add(p); }
            int i1 = IndexOfPort(cbPort1, p1);
            cbPort1.SelectedIndex = i1 >= 0 ? i1 : (cbPort1.Items.Count > 0 ? 0 : -1);
            int i2 = IndexOfPort(cbPort2, p2);
            cbPort2.SelectedIndex = i2 >= 0 ? i2 : 0;
            loading = was;
        }

        static int IndexOfPort(ComboBox cb, string port)
        {
            if (string.IsNullOrEmpty(port)) return -1;
            for (int i = 0; i < cb.Items.Count; i++)
            {
                var p = cb.Items[i] as PortItem;
                if (p != null && string.Equals(p.Port, port, StringComparison.OrdinalIgnoreCase)) return i;
            }
            return -1;
        }

        void ModeChanged()
        {
            learnPlayer = -1;
            bool was = output.Running;
            if (was) StopSending();
            UpdateModeUi();
            ApplyPads();
            if (was) StartSending();
        }

        void UpdateModeUi()
        {
            var mode = Mode;
            bool four = mode == SendMode.One4;
            cbPort2.Enabled = four;
            lblPort2.Enabled = four;
            bool p2 = !four || SelectedPort(cbPort2) != null;
            players[1].Box.Text = "2P" + (p2 ? "" : Tx.T("(送らない: IO34 のポートを選ぶと送る)", " (not sent: choose the IO34 port)"));
            foreach (var pl in players) pl.SetMode(mode);
            lblHint.Text = mode == SendMode.Snes
                ? Tx.T("割り当て: 枠をクリックしてから、コントローラのボタンか十字キーを押します(右クリック = 消す、Esc = やめる)。"
                     + "① ② X Y は SNES の A B X Y、SL・SR は L・R です。割り当ては 3・4 ボタンの送り方とは別に覚えます。",
                       "Assigning: click a box, then press a button or the D-pad on the controller (right-click = clear, Esc = cancel). "
                     + "① ② X Y are A B X Y of the SNES, SL / SR are L / R. These assignments are kept apart from those of the other two modes.")
                : Tx.T("ボタンの割り当て: 枠をクリックしてから、コントローラのボタンを押します(右クリック = 消す、Esc = やめる)。"
                     + "方向は十字キーです。ボタン 4 は 4 ボタンのときだけ送ります(メガドライブの START、PC エンジンの RUN)。",
                       "Assigning: click a box, then press a button on the controller (right-click = clear, Esc = cancel). "
                     + "The D-pad moves. Button 4 is sent only in the 4-button mode (Mega Drive START, PC Engine RUN).");
        }

        void StartSending()
        {
            string p1 = SelectedPort(cbPort1);
            if (p1 == null) { lblStatus.Text = Tx.T("TTGO の IO39 へつなぐポートを選んでください", "Choose the port for TTGO IO39"); return; }
            string p2 = Mode == SendMode.One4 ? SelectedPort(cbPort2) : null;
            if (p2 != null && string.Equals(p1, p2, StringComparison.OrdinalIgnoreCase))
            {
                lblStatus.Text = Tx.T("IO39 と IO34 には別のポートを選んでください", "Choose different ports for IO39 and IO34");
                return;
            }
            ApplyPads();
            output.UseStick = chkStick.Checked;
            output.Start(p1, p2, Mode);
            btnStart.Text = Tx.T("止める", "Stop");
        }

        void StopSending()
        {
            output.Stop();
            btnStart.Text = Tx.T("送る", "Start");
            lblStatus.Text = Tx.T("止まっています", "Stopped");
        }

        void RestartIfRunning()
        {
            if (!output.Running) return;
            StopSending();
            StartSending();
        }

        string KeyOf(PadDevice d)
        {
            if (d == null) return "";
            int ord = 0;
            foreach (var p in pads) { if (p == d) break; if (p.MapKey == d.MapKey) ord++; }
            return d.MapKey + "#" + ord;
        }

        void FillPads()
        {
            CancelLearn();
            bool was = loading;
            loading = true;
            pads = renderOnly ? new List<PadDevice> { new XInputPad(0), new XInputPad(1) } : PadList.Find();
            for (int i = 0; i < 2; i++)
            {
                var pl = players[i];
                pl.Devices.Items.Clear();
                pl.Devices.Items.Add(Tx.T("(なし)", "(none)"));
                foreach (var d in pads) pl.Devices.Items.Add(d);
                int sel = 0;
                if (pl.Key == null) sel = i < pads.Count ? i + 1 : 0;
                else if (pl.Key != "")
                    for (int k = 0; k < pads.Count; k++) if (KeyOf(pads[k]) == pl.Key) { sel = k + 1; break; }
                pl.Devices.SelectedIndex = sel;
                if (pl.Key == null) pl.Key = KeyOf(pl.Device);
            }
            loading = was;
            ApplyPads();
        }

        internal void DeviceChanged(int player)
        {
            if (loading) return;
            CancelLearn();
            players[player].Key = KeyOf(players[player].Device);
            ApplyPads();
        }

        Mapping MapFor(PadDevice d)
        {
            if (d == null) return null;
            bool snes = Mode == SendMode.Snes;
            var known = snes ? snesMaps : maps;
            Mapping m;
            if (known.TryGetValue(d.MapKey, out m)) return m;
            string saved;
            if ((snes ? settings.SnesMaps : settings.Maps).TryGetValue(d.MapKey, out saved)) m = Mapping.Load(saved, snes ? Mapping.Snes : Mapping.Buttons);
            if (m == null) m = snes ? d.DefaultSnes() : d.DefaultMapping();
            known[d.MapKey] = m;
            return m;
        }

        void ApplyPads()
        {
            output.Pad1 = players[0].Device;
            output.Map1 = MapFor(players[0].Device);
            output.Pad2 = players[1].Device;
            output.Map2 = MapFor(players[1].Device);
            for (int i = 0; i < 2; i++) RefreshCells(i);
        }

        internal void RefreshCells(int player)
        {
            var pl = players[player];
            var d = pl.Device;
            var m = MapFor(d);
            var cells = pl.Cells(Mode);
            for (int r = 0; r < cells.GetLength(0); r++)
                for (int c = 0; c < 2; c++)
                {
                    var cell = cells[r, c];
                    if (cell == null) continue;
                    cell.Enabled = d != null;
                    if (learnPlayer == player && learnRow == r && learnCol == c) { cell.Text = Tx.T("押して…", "Press..."); continue; }
                    int idx = m == null ? -1 : (c == 0 ? m.Normal[r] : m.Turbo[r]);
                    cell.Text = d == null || idx < 0 ? "-" : d.InputName(idx);
                }
        }

        ulong InputsNow(PadDevice d)
        {
            if (d == null) return 0;
            RawPad r;
            try { if (!d.Read(chkStick.Checked, out r)) return 0; } catch (Exception) { return 0; }
            return Mode == SendMode.Snes ? Input.Bits(r) : r.Buttons;
        }

        internal void StartLearn(int player, int row, int col)
        {
            var d = players[player].Device;
            if (d == null) return;
            int old = learnPlayer;
            learnPlayer = player; learnRow = row; learnCol = col;
            learnBase = InputsNow(d);
            learnUntil = clock.ElapsedMilliseconds + 6000;
            if (old >= 0 && old != player) RefreshCells(old);
            RefreshCells(player);
        }

        internal void ClearCell(int player, int row, int col)
        {
            var m = MapFor(players[player].Device);
            if (m == null) return;
            CancelLearn();
            (col == 0 ? m.Normal : m.Turbo)[row] = -1;
            RefreshCells(player);
        }

        void CancelLearn()
        {
            if (learnPlayer < 0) return;
            int p = learnPlayer;
            learnPlayer = -1;
            RefreshCells(p);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && learnPlayer >= 0) { CancelLearn(); e.Handled = true; return; }
            base.OnKeyDown(e);
        }

        void Tick()
        {
            long now = clock.ElapsedMilliseconds;
            if (learnPlayer >= 0)
            {
                var d = players[learnPlayer].Device;
                ulong cur = InputsNow(d);
                ulong fresh = cur & ~learnBase;
                learnBase &= cur;
                if (fresh != 0 && d != null)
                {
                    int idx = 0;
                    while ((fresh & (1UL << idx)) == 0) idx++;
                    var m = MapFor(d);
                    (learnCol == 0 ? m.Normal : m.Turbo)[learnRow] = idx;
                    CancelLearn();
                }
                else if (now > learnUntil) CancelLearn();
            }
            var mode = Mode;
            for (int i = 0; i < 2; i++)
            {
                var d = players[i].Device;
                int bits = 0;
                if (d != null)
                {
                    RawPad r;
                    bool ok;
                    try { ok = d.Read(chkStick.Checked, out r); } catch (Exception) { ok = false; r = new RawPad(); }
                    bits = Protocol.Logical(mode, r, ok, MapFor(d), now);
                    players[i].SetConnected(ok);
                }
                else players[i].SetConnected(true);
                players[i].State.Bits = bits;
            }
            if (output.Running) lblStatus.Text = output.Status;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timer.Stop();
            output.Stop();
            if (!renderOnly)
            {
                settings.Mode = Mode == SendMode.Snes ? "S" : Mode == SendMode.One4 ? "4" : "3";
                settings.Port1 = SelectedPort(cbPort1) ?? "";
                settings.Port2 = SelectedPort(cbPort2) ?? "";
                settings.Pad1 = players[0].Key ?? "";
                settings.Pad2 = players[1].Key ?? "";
                settings.AutoStart = chkAuto.Checked;
                settings.UseStick = chkStick.Checked;
                foreach (var kv in maps) settings.Maps[kv.Key] = kv.Value.Save();
                foreach (var kv in snesMaps) settings.SnesMaps[kv.Key] = kv.Value.Save();
                settings.Save();
            }
            base.OnFormClosing(e);
        }
    }

    sealed class MapTable
    {
        public readonly TableLayoutPanel Panel;
        public readonly Button[,] Cells;
        public readonly Label[] Labels;
        readonly MainForm form;
        readonly int player, u;
        readonly string[] names;
        int column;

        public MapTable(MainForm form, int player, int u, string[] names, int columns)
        {
            this.form = form; this.player = player; this.u = u; this.names = names;
            Cells = new Button[names.Length, 2];
            Labels = new Label[names.Length];
            Panel = new TableLayoutPanel { ColumnCount = columns, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = new Padding(0) };
        }

        public MapTable Add(bool turbo, params int[] rows)
        {
            Panel.Controls.Add(new Label { Text = Tx.T("押している間", "Normal"), AutoSize = true, Anchor = AnchorStyles.None }, column + 1, 0);
            if (turbo) Panel.Controls.Add(new Label { Text = Tx.T("連射", "Turbo"), AutoSize = true, Anchor = AnchorStyles.None }, column + 2, 0);
            for (int i = 0; i < rows.Length; i++)
            {
                int r = rows[i];
                Labels[r] = new Label { Text = names[r], AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(column == 0 ? 3 : u, 7, 3, 3) };
                Panel.Controls.Add(Labels[r], column, i + 1);
                for (int c = 0; c < (turbo ? 2 : 1); c++)
                {
                    var cell = new Button { Width = u * 7, Height = (int)(u * 1.7), Text = "-" };
                    int cc = c;
                    cell.Click += (s, e) => form.StartLearn(player, r, cc);
                    cell.MouseUp += (s, e) => { if (e.Button == MouseButtons.Right) form.ClearCell(player, r, cc); };
                    Cells[r, c] = cell;
                    Panel.Controls.Add(cell, column + 1 + c, i + 1);
                }
            }
            column += turbo ? 3 : 2;
            return this;
        }
    }

    sealed class PlayerPanel
    {
        static readonly string[] ButtonRows = { Tx.T("ボタン 1", "Button 1"), Tx.T("ボタン 2", "Button 2"), Tx.T("ボタン 3", "Button 3"), Tx.T("ボタン 4", "Button 4") };
        static readonly string[] SnesRows = { Tx.T("上", "Up"), Tx.T("下", "Down"), Tx.T("左", "Left"), Tx.T("右", "Right"), "START", "SELECT", "① (A)", "② (B)", "X", "Y", "SL", "SR" };

        public readonly GroupBox Box;
        public readonly ComboBox Devices;
        public readonly StateView State;
        public string Key;
        readonly MapTable buttons, snes;
        readonly int u;
        readonly Label lblLost;

        public Button[,] Cells(SendMode mode) { return (mode == SendMode.Snes ? snes : buttons).Cells; }

        public PadDevice Device { get { return Devices.SelectedItem as PadDevice; } }

        public PlayerPanel(MainForm form, int player, int u)
        {
            this.u = u;
            Box = new GroupBox { Text = player == 0 ? "1P" : "2P", AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill };
            var t = new TableLayoutPanel { ColumnCount = 1, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill };
            Box.Controls.Add(t);
            Devices = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = u * 21 };
            t.Controls.Add(Devices, 0, 0);
            buttons = new MapTable(form, player, u, ButtonRows, 3).Add(true, 0, 1, 2, 3);
            snes = new MapTable(form, player, u, SnesRows, 5).Add(false, 0, 1, 2, 3, 5, 4).Add(true, 6, 7, 8, 9, 10, 11);
            snes.Panel.Visible = false;
            t.Controls.Add(buttons.Panel, 0, 1);
            t.Controls.Add(snes.Panel, 0, 2);
            State = new StateView { Height = (int)(u * 1.6), Width = u * 18, Margin = new Padding(3, 8, 3, 3) };
            t.Controls.Add(State, 0, 3);
            lblLost = new Label { AutoSize = true, ForeColor = Color.Firebrick, Visible = false, Text = Tx.T("このコントローラが見つかりません(つなぎ直したら「コントローラを探し直す」)", "Controller not found (reconnect it, then \"Find controllers again\")"), MaximumSize = new Size(u * 21, 0) };
            t.Controls.Add(lblLost, 0, 4);
            Devices.SelectedIndexChanged += (s, e) => form.DeviceChanged(player);
        }

        public void SetMode(SendMode mode)
        {
            bool s = mode == SendMode.Snes;
            buttons.Panel.Visible = !s;
            snes.Panel.Visible = s;
            buttons.Labels[3].ForeColor = mode == SendMode.One4 ? SystemColors.ControlText : SystemColors.GrayText;
            State.Width = u * (s ? 29 : 18);
            State.Snes = s;
        }

        public void SetConnected(bool ok)
        {
            if (lblLost.Visible == ok) lblLost.Visible = !ok;
        }
    }

    sealed class StateView : Control
    {
        static readonly string[] ButtonLabels = { "↑", "↓", "←", "→", "1", "2", "3", "4" };
        static readonly string[] SnesLabels = { "↑", "↓", "←", "→", "①", "②", "X", "Y", "SEL", "STA", "SL", "SR" };
        static readonly int[] SnesBits = { 0, 1, 2, 3, 6, 7, 8, 9, 5, 4, 10, 11 };
        int bits;
        bool snes;

        public StateView()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        public int Bits
        {
            get { return bits; }
            set { if (bits != value) { bits = value; Invalidate(); } }
        }

        public bool Snes
        {
            set { if (snes != value) { snes = value; bits = 0; Invalidate(); } }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor);
            var labels = snes ? SnesLabels : ButtonLabels;
            float w = (Width - 1) / (float)labels.Length;
            for (int i = 0; i < labels.Length; i++)
            {
                var r = Rectangle.Round(new RectangleF(i * w + 1, 1, w - 3, Height - 3));
                bool on = (bits & (1 << (snes ? SnesBits[i] : i))) != 0;
                using (var b = new SolidBrush(on ? Color.FromArgb(0x2E, 0x7D, 0x32) : SystemColors.ControlLight))
                    g.FillRectangle(b, r);
                TextRenderer.DrawText(g, labels[i], Font, r, on ? Color.White : SystemColors.ControlText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }

    sealed class PortItem
    {
        public readonly string Port, Text;

        PortItem(string port, string text) { Port = port; Text = text; }

        public override string ToString() { return Text; }

        public static List<PortItem> Find()
        {
            var names = SerialPort.GetPortNames().Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n.Length).ThenBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
            var friendly = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (var q = new ManagementObjectSearcher("SELECT Name FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'"))
                using (var res = q.Get())
                    foreach (ManagementBaseObject o in res)
                    {
                        var n = o["Name"] as string;
                        if (n == null) continue;
                        int i = n.LastIndexOf("(COM", StringComparison.OrdinalIgnoreCase);
                        if (i < 0) continue;
                        string port = n.Substring(i + 1).TrimEnd(')', ' ');
                        friendly[port] = n;
                    }
            }
            catch (Exception) { }
            var list = new List<PortItem>();
            foreach (var n in names)
            {
                string f;
                list.Add(new PortItem(n, friendly.TryGetValue(n, out f) ? f : n));
            }
            return list;
        }
    }
}
