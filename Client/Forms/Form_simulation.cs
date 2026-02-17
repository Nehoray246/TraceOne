using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;

using Client.Models;

namespace Client.Forms
{
    public partial class Form_simulation : Form
    {
        // Simulation State
        public List<NetworkDevice> devices = new List<NetworkDevice>(); 
        public List<NetworkLink> links = new List<NetworkLink>();
        public List<Packet> packets = new List<Packet>();

        // Timer for animation
        private System.Windows.Forms.Timer simulationTimer;
        private enum ToolMode { Select, AddPC, AddSwitch, AddRouter, AddLink }
        private ToolMode currentTool = ToolMode.Select;
        private NetworkDevice selectedDevice = null;
        private NetworkDevice draggingDevice = null;
        private Point dragOffset;
        
        // Linking state
        private NetworkDevice linkStartDevice = null;

        public Form_simulation()
        {
            InitializeComponent();
            EnableDoubleBuffering(pnlCanvas);

            simulationTimer = new System.Windows.Forms.Timer();
            simulationTimer.Interval = 50; // 20 FPS
            simulationTimer.Tick += SimulationTimer_Tick;
            simulationTimer.Start();
        }

        public void LoadFromFile(string filePath)
        {
            try
            {
                string json = File.ReadAllText(filePath);
                var settings = new JsonSerializerSettings 
                { 
                    TypeNameHandling = TypeNameHandling.Auto,
                    PreserveReferencesHandling = PreserveReferencesHandling.Objects 
                };
                
                var data = JsonConvert.DeserializeObject<SimulationData>(json, settings);
                if (data != null)
                {
                    this.devices = data.Devices ?? new List<NetworkDevice>();
                    this.links = data.Links ?? new List<NetworkLink>();
                    pnlCanvas.Invalidate();
                    if (lblStatus != null) lblStatus.Text = "Project loaded: " + Path.GetFileName(filePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading project: " + ex.Message);
            }
        }

        private void EnableDoubleBuffering(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered", 
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic, 
                null, control, new object[] { true });
        }

        // --- Event Handlers ---

        private void btnPC_Click(object sender, EventArgs e) { SetTool(ToolMode.AddPC); }
        private void btnSwitch_Click(object sender, EventArgs e) { SetTool(ToolMode.AddSwitch); }
        private void btnRouter_Click(object sender, EventArgs e) { SetTool(ToolMode.AddRouter); }
        private void btnLink_Click(object sender, EventArgs e) { SetTool(ToolMode.AddLink); }
        private void btnSelect_Click(object sender, EventArgs e) { SetTool(ToolMode.Select); }
        
        private void btnClear_Click(object sender, EventArgs e) 
        { 
            if (MessageBox.Show("Are you sure you want to clear the canvas?", "Confirm Clear", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                devices.Clear(); 
                links.Clear(); 
                pnlCanvas.Invalidate(); 
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "TracerOne Project (*.trace)|*.trace|JSON Files (*.json)|*.json";
                sfd.DefaultExt = "trace";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var data = new SimulationData { Devices = devices, Links = links };
                        var settings = new JsonSerializerSettings 
                        { 
                            TypeNameHandling = TypeNameHandling.Auto,
                            PreserveReferencesHandling = PreserveReferencesHandling.Objects,
                            Formatting = Formatting.Indented
                        };
                        string json = JsonConvert.SerializeObject(data, settings);
                        File.WriteAllText(sfd.FileName, json);
                        if (lblStatus != null) lblStatus.Text = "Saved: " + Path.GetFileName(sfd.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error saving project: " + ex.Message);
                    }
                }
            }
        }

        private void SetTool(ToolMode mode)
        {
            currentTool = mode;
            if (lblStatus != null) lblStatus.Text = "Mode: " + mode.ToString();
            linkStartDevice = null;
            pnlCanvas.Invalidate();
        }

        private void pnlCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            var clickedDevice = devices.LastOrDefault(d => d.Bounds.Contains(e.Location)); // Last is top-most

            if (currentTool == ToolMode.Select)
            {
                if (clickedDevice != null)
                {
                    draggingDevice = clickedDevice;
                    dragOffset = new Point(e.X - clickedDevice.Location.X, e.Y - clickedDevice.Location.Y);
                    selectedDevice = clickedDevice;
                }
                else
                {
                    selectedDevice = null;
                }
            }
            else if (currentTool == ToolMode.AddPC)
            {
                devices.Add(new PC { Location = new Point(e.X - 20, e.Y - 20), Hostname = "PC " + (devices.Count(d => d is PC) + 1) });
                SetTool(ToolMode.Select);
            }
            else if (currentTool == ToolMode.AddSwitch)
            {
                devices.Add(new Switch { Location = new Point(e.X - 25, e.Y - 15), Hostname = "Switch " + (devices.Count(d => d is Switch) + 1) });
                SetTool(ToolMode.Select);
            }
            else if (currentTool == ToolMode.AddRouter)
            {
                devices.Add(new Router { Location = new Point(e.X - 25, e.Y - 25), Hostname = "Router " + (devices.Count(d => d is Router) + 1) });
                SetTool(ToolMode.Select);
            }
            else if (currentTool == ToolMode.AddLink)
            {
                if (clickedDevice != null)
                {
                    if (linkStartDevice == null)
                    {
                        linkStartDevice = clickedDevice;
                        if (lblStatus != null) lblStatus.Text = "Select second device to link...";
                    }
                    else
                    {
                        if (linkStartDevice != clickedDevice)
                        {
                            // Avoid duplicate links
                            if (!links.Any(l => (l.DeviceA == linkStartDevice && l.DeviceB == clickedDevice) || (l.DeviceA == clickedDevice && l.DeviceB == linkStartDevice)))
                            {
                                links.Add(new NetworkLink(linkStartDevice, clickedDevice));
                            }
                            linkStartDevice = null;
                            SetTool(ToolMode.Select);
                            if (lblStatus != null) lblStatus.Text = "Link Created.";
                        }
                    }
                }
            }

            pnlCanvas.Invalidate();
        }

        private void pnlCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (draggingDevice != null && e.Button == MouseButtons.Left)
            {
                draggingDevice.Location = new Point(e.X - dragOffset.X, e.Y - dragOffset.Y);
                pnlCanvas.Invalidate();
            }
            else if (currentTool == ToolMode.AddLink && linkStartDevice != null)
            {
                pnlCanvas.Invalidate(); // To draw the elastic line
            }
        }

        private void pnlCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            draggingDevice = null;
        }

        private void SimulationTimer_Tick(object sender, EventArgs e)
        {
            if (packets.Count == 0) return;

            for (int i = packets.Count - 1; i >= 0; i--)
            {
                var p = packets[i];
                p.Progress += 0.05f; // Move 5% per tick

                if (p.Progress >= 1f)
                {
                    // Arrived
                    p.Progress = 0f;
                    
                    // Simple Echo Reply Logic for now
                    if (p.Type == PacketType.ICMP_Request)
                    {
                         // Check if we hit the destination MAC
                         if (p.TargetDevice != null && p.TargetDevice.MACAddress == p.DestinationMAC)
                         {
                             // Create Reply
                             packets.Add(new Packet(p.DestinationIP, p.SourceIP, p.DestinationMAC, p.SourceMAC, PacketType.ICMP_Reply)
                             {
                                 CurrentDevice = p.TargetDevice,
                                 TargetDevice = p.CurrentDevice, // Return trip (assuming point-to-point for now)
                                 Progress = 0f
                             });
                         }
                    }
                    
                    packets.RemoveAt(i);
                    // In real logic, we would decide next hop here
                }
            }
            pnlCanvas.Invalidate();
        }

        private void pnlCanvas_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Draw Grid
            int gridSize = 20;
            using (Pen gridPen = new Pen(Color.FromArgb(240, 242, 245)))
            {
                for (int x = 0; x < pnlCanvas.Width; x += gridSize)
                    e.Graphics.DrawLine(gridPen, x, 0, x, pnlCanvas.Height);
                for (int y = 0; y < pnlCanvas.Height; y += gridSize)
                    e.Graphics.DrawLine(gridPen, 0, y, pnlCanvas.Width, y);
            }

            // Draw Links
            foreach (var link in links)
            {
                link.Draw(e.Graphics);
            }

            // Draw Packets
            foreach (var p in packets)
            {
                if (p.CurrentDevice != null && p.TargetDevice != null)
                {
                    float x = p.CurrentDevice.Center.X + (p.TargetDevice.Center.X - p.CurrentDevice.Center.X) * p.Progress;
                    float y = p.CurrentDevice.Center.Y + (p.TargetDevice.Center.Y - p.CurrentDevice.Center.Y) * p.Progress;
                    
                    using (SolidBrush b = new SolidBrush(p.Color))
                    {
                        e.Graphics.FillEllipse(b, x - 5, y - 5, 10, 10);
                        e.Graphics.DrawEllipse(Pens.Black, x - 5, y - 5, 10, 10);
                    }
                }
            }
            
            // Draw Elastic Link Line
            if (currentTool == ToolMode.AddLink && linkStartDevice != null)
            {
                var p1 = linkStartDevice.Center;
                var p2 = pnlCanvas.PointToClient(Cursor.Position);
                using (Pen p = new Pen(Color.Gray, 2) { DashStyle = DashStyle.Dot })
                {
                    e.Graphics.DrawLine(p, p1, p2);
                }
            }

            // Draw Devices (reverse order so first added is drawn first? No, usually iterate forward. 
            // Previous code iterated forward, which means last added is on top. That matches HitTest 'LastOrDefault')
            foreach (var device in devices)
            {
                device.Draw(e.Graphics, device == selectedDevice);
            }
        }
    }

    
}
