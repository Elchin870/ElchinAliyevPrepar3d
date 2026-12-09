using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ScottPlot.WinForms;

using ElchinAliyevPrepar3d.Controls;
using ElchinAliyevPrepar3d.Helpers;
using ElchinAliyevPrepar3d.Models;
using ElchinAliyevPrepar3d.Services;

namespace ElchinAliyevPrepar3d
{
    public partial class Form1 : Form
    {
        private const int HistoryLength = 120;

        private readonly Prepar3DService _service = new Prepar3DService();
        private readonly Queue<double> _altitudes = new Queue<double>();
        private readonly Queue<double> _speeds = new Queue<double>();
        private readonly Queue<double> _climbs = new Queue<double>();
        private DateTime _lastSample = DateTime.MinValue;

        private Label lblConnection, lblAltitude, lblSpeed, lblHeading, lblVerticalSpeed, lblInfo;
        private Button btnConnect;
        private FormsPlot altitudePlot, speedPlot, climbPlot;
        private ArtificialHorizon horizon;

        public Form1()
        {
            InitializeComponent();
            BuildUi();

            _service.OnTelemetryReceived += UpdateTelemetry;
            _service.OnStatusChanged += UpdateConnectionStatus;
            FormClosing += (s, e) => { _service.Dispose(); };
        }

        private void BuildUi()
        {
            Text = "Flight Telemetry Monitor";
            Size = new Size(1450, 900);
            MinimumSize = new Size(1150, 750);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 10);
            Controls.Clear();

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18) };
            var header = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Theme.Sidebar };
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 210, BackColor = Theme.Sidebar };
            Controls.Add(body);
            Controls.Add(header);
            Controls.Add(sidebar);

            sidebar.Controls.Add(new Label
            {
                Text = "✈ FLIGHT MONITOR",
                ForeColor = Theme.Accent,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(14, 20),
                Size = new Size(195, 35)
            });
            AddMenu(sidebar, "▣   Dashboard", 90, () => { });

            header.Controls.Add(new Label
            {
                Text = "Flight Dashboard",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(22, 17),
                Size = new Size(350, 40)
            });

            btnConnect = new Button
            {
                Text = "CONNECT TO PREPAR3D",
                Dock = DockStyle.Right,
                Width = 220,
                BackColor = Theme.Accent,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            btnConnect.Click += (s, e) =>
            {
                btnConnect.Enabled = false;
                _service.Connect(Handle);
            };
            header.Controls.Add(btnConnect);

            body.Controls.Add(BuildDashboard());
        }

        private Control BuildDashboard()
        {
            var root = Grid(1, 4);
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 165));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            lblConnection = new Label
            {
                Text = "●  SIMULATOR DISCONNECTED",
                ForeColor = Theme.Warning,
                Dock = DockStyle.Fill
            };
            root.Controls.Add(lblConnection, 0, 0);

            var cards = Grid(4, 1);
            for (int i = 0; i < 4; i++)
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            lblAltitude = Card(cards, 0, "Altitude (ft)");
            lblSpeed = Card(cards, 1, "Airspeed (kt)");
            lblHeading = Card(cards, 2, "Heading (magnetic)");
            lblVerticalSpeed = Card(cards, 3, "Vertical speed (ft/min)");
            root.Controls.Add(cards, 0, 1);

            var middle = Grid(2, 1);
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            var charts = Grid(1, 3);
            for (int i = 0; i < 3; i++)
                charts.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3f));
            altitudePlot = TelemetryPlot.Create("Altitude (ft)");
            speedPlot = TelemetryPlot.Create("Airspeed (kt)");
            climbPlot = TelemetryPlot.Create("Vertical speed (ft/min)");
            charts.Controls.Add(altitudePlot, 0, 0);
            charts.Controls.Add(speedPlot, 0, 1);
            charts.Controls.Add(climbPlot, 0, 2);
            middle.Controls.Add(charts, 0, 0);
            horizon = new ArtificialHorizon { Dock = DockStyle.Fill };
            middle.Controls.Add(horizon, 1, 0);
            root.Controls.Add(middle, 0, 2);

            lblInfo = new Label
            {
                Text = "Pitch, bank and position appear after connecting.",
                Dock = DockStyle.Fill,
                ForeColor = Theme.Accent,
                TextAlign = ContentAlignment.MiddleLeft
            };
            root.Controls.Add(lblInfo, 0, 3);
            return root;
        }

        private static TableLayoutPanel Grid(int columns, int rows)
        {
            return new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = columns,
                RowCount = rows,
                Margin = new Padding(0)
            };
        }

        private static Label Card(TableLayoutPanel parent, int column, string title)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Card, Padding = new Padding(12) };
            var value = new Label
            {
                Text = "—",
                Dock = DockStyle.Fill,
                ForeColor = Theme.Accent,
                Font = new Font("Segoe UI", 34, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(value);
            card.Controls.Add(new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 25,
                ForeColor = Theme.Muted
            });
            parent.Controls.Add(card, column, 0);
            return value;
        }

        private static void AddMenu(Panel sidebar, string text, int y, Action onClick)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(10, y),
                Size = new Size(190, 45),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Theme.Card;
            button.Click += (s, e) => onClick();
            sidebar.Controls.Add(button);
        }

        private void UpdateConnectionStatus(string status)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => UpdateConnectionStatus(status)));
                return;
            }

            bool connected = status == "Connected to Prepar3D";
            bool connecting = status == "Connecting...";
            lblConnection.Text = "●  " + status.ToUpper();
            lblConnection.ForeColor = connected ? Theme.Success : Theme.Warning;
            btnConnect.Enabled = !connected && !connecting && !_service.IsConnected;
            btnConnect.Text = connected ? "CONNECTED"
                : connecting ? "CONNECTING..." : "CONNECT TO PREPAR3D";

            if (status == "Simulator disconnected")
            {
                _altitudes.Clear();
                _speeds.Clear();
                _climbs.Clear();
                btnConnect.Enabled = true;
            }
        }

        private void UpdateTelemetry(AircraftTelemetry data)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => UpdateTelemetry(data)));
                return;
            }

            lblAltitude.Text = data.Altitude.ToString("N0");
            lblSpeed.Text = data.Airspeed.ToString("N0");
            lblHeading.Text = data.Heading.ToString("000") + "°";
            lblVerticalSpeed.Text = data.VerticalSpeed.ToString("+0;-0;0");
            horizon.SetAttitude(data.Pitch, data.Bank);

            lblInfo.Text = string.Format("Pitch {0:0.0}°     Bank {1:0.0}°     Lat {2:0.0000}     Lon {3:0.0000}",
                -data.Pitch, -data.Bank, data.Latitude, data.Longitude);

            DateTime now = DateTime.Now;
            if ((now - _lastSample).TotalMilliseconds < 950) return;
            _lastSample = now;

            Push(_altitudes, data.Altitude, altitudePlot);
            Push(_speeds, data.Airspeed, speedPlot);
            Push(_climbs, data.VerticalSpeed, climbPlot);
        }

        private static void Push(Queue<double> queue, double value, FormsPlot plot)
        {
            queue.Enqueue(value);
            if (queue.Count > HistoryLength) queue.Dequeue();
            TelemetryPlot.Show(plot, queue);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Prepar3DService.WM_USER_SIMCONNECT)
                _service?.ProcessMessages();

            base.WndProc(ref m);
        }

        private void Form1_Load(object sender, EventArgs e) { }
    }
}