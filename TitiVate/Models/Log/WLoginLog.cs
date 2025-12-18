using System;
using System.ComponentModel.DataAnnotations;

namespace TitiVat
{
    public class WLoginLog
    {
        public int ID { get; set; }
        public string? UserName { get; set; }
        public DateTime LoginTime { get; set; }
        public string? IPAddress { get; set; }
        public string? Browser { get; set; }
        public string? BrowserVersion { get; set; }
        public string? OS { get; set; }
        public string? DeviceType { get; set; }
        public string? ActionType { get; set; }
        public int? UserID { get; set; }
        public string? SessionID { get; set; }
        public string? Location { get; set; }
        public DateTime? LogoutTime { get; set; }
        public int? LoginDuration { get; set; } // خليها nullable
        public string? UserAgent { get; set; }
    }
}
