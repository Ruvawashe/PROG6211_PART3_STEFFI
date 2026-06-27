using System;

namespace CybersecurityChatbotGUI
{
    // ── Task model stored in MySQL ────────────────────────────────────────────
    public class CyberTask
    {
        public int    Id          { get; set; }
        public string Title       { get; set; } = "";
        public string Description { get; set; } = "";
        public string Reminder    { get; set; } = "";   // e.g. "2026-07-01" or "3 days"
        public bool   IsCompleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public override string ToString()
        {
            string status = IsCompleted ? "✅" : "⏳";
            string rem    = string.IsNullOrEmpty(Reminder) ? "" : $"  🔔 {Reminder}";
            return $"{status} [{Id}] {Title}{rem}";
        }
    }
}
