using System;
using System.Drawing;

namespace Client.Models
{
    public enum PacketType
    {
        ICMP_Request,
        ICMP_Reply,
        ARP_Request,
        ARP_Reply
    }

    public enum PacketStatus
    {
        InTransit,
        Arrived,
        Dropped
    }

    public class Packet
    {
        public string SourceIP { get; set; }
        public string DestinationIP { get; set; }
        public string SourceMAC { get; set; }
        public string DestinationMAC { get; set; }
        public PacketType Type { get; set; }
        public string Payload { get; set; }

        public PacketStatus Status { get; set; } = PacketStatus.InTransit;

        // Animation State
        public NetworkDevice CurrentDevice { get; set; }
        public NetworkDevice TargetDevice { get; set; }
        public float Progress { get; set; } = 0f; // 0.0 to 1.0
        
        // Visual
        public Color Color => Type switch
        {
            PacketType.ICMP_Request => Color.LightGreen,
            PacketType.ICMP_Reply => Color.DarkGreen,
            PacketType.ARP_Request => Color.Orange,
            PacketType.ARP_Reply => Color.DarkOrange,
            _ => Color.Gray
        };

        public Packet(string srcIp, string dstIp, string srcMac, string dstMac, PacketType type)
        {
            SourceIP = srcIp;
            DestinationIP = dstIp;
            SourceMAC = srcMac;
            DestinationMAC = dstMac;
            Type = type;
        }
    }
}
