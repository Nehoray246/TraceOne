using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using Newtonsoft.Json;

namespace Client.Models
{
    public class SimulationData
    {
        public List<NetworkDevice> Devices { get; set; } = new List<NetworkDevice>();
        public List<NetworkLink> Links { get; set; } = new List<NetworkLink>();
        
        [JsonIgnore]
        public List<Packet> Packets { get; set; } = new List<Packet>();
    }

    public abstract class NetworkDevice
    {
        public string Hostname { get; set; }
        public string MACAddress { get; set; }
        public Point Location { get; set; }
        public List<NetworkPort> Ports { get; set; } = new List<NetworkPort>();

        [JsonIgnore]
        public abstract Size Size { get; }

        [JsonIgnore]
        public Rectangle Bounds => new Rectangle(Location, Size);

        [JsonIgnore]
        public Point Center => new Point(Location.X + Size.Width / 2, Location.Y + Size.Height / 2);

        protected NetworkDevice()
        {
            MACAddress = GenerateRandomMAC();
        }

        private static string GenerateRandomMAC()
        {
            var random = new Random();
            var buffer = new byte[6];
            random.NextBytes(buffer);
            return string.Join(":", buffer.Select(b => b.ToString("X2")));
        }

        public abstract void Draw(Graphics g, bool selected);

        protected void DrawLabel(Graphics g)
        {
            using (Font f = new Font("Segoe UI", 8))
            {
                SizeF size = g.MeasureString(Hostname, f);
                g.DrawString(Hostname, f, Brushes.Black, Location.X + (Size.Width - size.Width) / 2, Location.Y + Size.Height + 2);
                
                // Draw IP if applicable (quick debug view)
                if (this is PC pc && !string.IsNullOrEmpty(pc.IPAddress))
                {
                    string ip = pc.IPAddress;
                    SizeF ipSize = g.MeasureString(ip, f);
                    g.DrawString(ip, f, Brushes.DarkBlue, Location.X + (Size.Width - ipSize.Width) / 2, Location.Y + Size.Height + 14);
                }
            }
        }
    }

    public class NetworkPort
    {
        public string Name { get; set; }
        [JsonIgnore] 
        public NetworkDevice Parent { get; set; }
        public NetworkLink Connection { get; set; }

        public NetworkPort() { }
        public NetworkPort(string name, NetworkDevice parent)
        {
            Name = name;
            Parent = parent;
        }
    }

    public class PC : NetworkDevice
    {
        public string IPAddress { get; set; }
        public string SubnetMask { get; set; } = "255.255.255.0";
        public string DefaultGateway { get; set; }

        public PC() : base()
        {
            Ports.Add(new NetworkPort("FastEthernet0", this));
        }

        public override Size Size => new Size(50, 50);

        public override void Draw(Graphics g, bool selected)
        {
            // Monitor
            Rectangle screenRect = new Rectangle(Location.X + 5, Location.Y + 5, 40, 30);
            
            // Bezel
            using (GraphicsPath path = new GraphicsPath())
            {
                int r = 4;
                path.AddArc(screenRect.Left, screenRect.Top, r, r, 180, 90);
                path.AddArc(screenRect.Right - r, screenRect.Top, r, r, 270, 90);
                path.AddArc(screenRect.Right - r, screenRect.Bottom - r, r, r, 0, 90);
                path.AddArc(screenRect.Left, screenRect.Bottom - r, r, r, 90, 90);
                path.CloseFigure();
                
                g.FillPath(Brushes.WhiteSmoke, path);
                g.DrawPath(selected ? Pens.Blue : Pens.DimGray, path);
            }

            // Screen
            Rectangle innerScreen = new Rectangle(screenRect.Left + 3, screenRect.Top + 3, screenRect.Width - 6, screenRect.Height - 6);
            LinearGradientBrush screenBrush = new LinearGradientBrush(innerScreen, Color.FromArgb(220, 240, 255), Color.FromArgb(180, 220, 255), 45f);
            g.FillRectangle(screenBrush, innerScreen);
            g.DrawRectangle(Pens.LightGray, innerScreen);
            
            // Stand    
            g.FillRectangle(Brushes.DimGray, Location.X + 20, Location.Y + 35, 10, 8);
            g.FillEllipse(Brushes.DimGray, Location.X + 10, Location.Y + 40, 30, 6);

            DrawLabel(g);
        }
    }

    public class Switch : NetworkDevice
    {
        public Switch() : base()
        {
            for (int i = 1; i <= 24; i++)
            {
                Ports.Add(new NetworkPort($"FastEthernet0/{i}", this));
            }
        }

        public override Size Size => new Size(60, 30);
        public override void Draw(Graphics g, bool selected)
        {
            // Box
            Rectangle body = Bounds;
            
            using (GraphicsPath path = new GraphicsPath())
            {
                int r = 2; // slight rounded corners
                path.AddRectangle(body);
                
                using (LinearGradientBrush brush = new LinearGradientBrush(body, Color.FromArgb(245, 245, 250), Color.FromArgb(220, 220, 230), 90f))
                {
                    g.FillPath(brush, path);
                }
                g.DrawPath(selected ? Pens.Blue : Pens.DarkSlateGray, path);
            }
            
            // Front panel arrows
            using(Pen p = new Pen(Color.Black, 2))
            {
                int y = Location.Y + 10;
                // Forward arrow
                g.DrawLine(p, Location.X + 15, y, Location.X + 45, y);
                g.DrawLine(p, Location.X + 40, y - 3, Location.X + 45, y);
                g.DrawLine(p, Location.X + 40, y + 3, Location.X + 45, y);
                
                // Back arrow
                y = Location.Y + 20;
                g.DrawLine(p, Location.X + 15, y, Location.X + 45, y);
                g.DrawLine(p, Location.X + 20, y - 3, Location.X + 15, y);
                g.DrawLine(p, Location.X + 20, y + 3, Location.X + 15, y);
            }
            
            // Ports lights (visual style)
            for(int i=0; i<4; i++)
            {
                g.FillRectangle(Brushes.Green, Location.X + 5 + (i*3), Location.Y + 4, 2, 2);
            }

            DrawLabel(g);
        }
    }

    public class Router : NetworkDevice
    {
        public Router() : base()
        {
            Ports.Add(new NetworkPort("GigabitEthernet0/0", this));
            Ports.Add(new NetworkPort("GigabitEthernet0/1", this));
        }

        public override Size Size => new Size(50, 50);
        public override void Draw(Graphics g, bool selected)
        {
            Rectangle body = Bounds;
            
            using (LinearGradientBrush brush = new LinearGradientBrush(body, Color.FromArgb(220, 240, 255), Color.FromArgb(180, 220, 240), 45f))
            {
                g.FillEllipse(brush, body);
            }
            g.DrawEllipse(selected ? Pens.Blue : Pens.DarkSlateGray, body);

            // Cross arrows
            using(Pen p = new Pen(Color.FromArgb(50, 50, 50), 2))
            {
                int cx = Center.X;
                int cy = Center.Y;
                
                // Arrows Inward/Outward
                g.DrawLine(p, cx, body.Top + 10, cx, body.Bottom - 10);
                g.DrawLine(p, body.Left + 10, cy, body.Right - 10, cy);
                
                // Arrowheads
                // Top
                g.DrawLine(p, cx, body.Top + 10, cx - 3, body.Top + 14);
                g.DrawLine(p, cx, body.Top + 10, cx + 3, body.Top + 14);
                // Right
                g.DrawLine(p, body.Right - 10, cy, body.Right - 14, cy - 3);
                g.DrawLine(p, body.Right - 10, cy, body.Right - 14, cy + 3);
                // Bottom
                g.DrawLine(p, cx, body.Bottom - 10, cx - 3, body.Bottom - 14);
                g.DrawLine(p, cx, body.Bottom - 10, cx + 3, body.Bottom - 14);
                // Left
                g.DrawLine(p, body.Left + 10, cy, body.Left + 14, cy - 3);
                g.DrawLine(p, body.Left + 10, cy, body.Left + 14, cy + 3);
            }
            DrawLabel(g);
        }
    }

    public class NetworkLink
    {
        // Now links connect Ports, not just devices directly, but for now we will keep the device reference for drawing
        // For the first step of refactoring, we'll keep it simple to match existing serialization
        
        public NetworkDevice DeviceA { get; set; }
        public NetworkDevice DeviceB { get; set; }
        
        // In the future we will bind to specific ports:
        // public NetworkPort PortA { get; set; }
        // public NetworkPort PortB { get; set; }

        public NetworkLink() { }

        public NetworkLink(NetworkDevice a, NetworkDevice b)
        {
            DeviceA = a;
            DeviceB = b;
        }

        public void Draw(Graphics g)
        {
            using (Pen p = new Pen(Color.Black, 2))
            {
                if (DeviceA != null && DeviceB != null)
                    g.DrawLine(p, DeviceA.Center, DeviceB.Center);
            }
        }
    }
}
