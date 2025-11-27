using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniLan.Models
{
    public class Peer
    {
        public string MachineName { get; set; } = "";
        public string Ip { get; set; } = "";
        public DateTime LastSeen { get; set; } = DateTime.UtcNow;

        public override string ToString() => $"{MachineName} ({Ip})";
    }
}
