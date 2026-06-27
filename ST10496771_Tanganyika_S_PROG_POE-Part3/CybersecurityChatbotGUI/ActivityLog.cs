using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CybersecurityChatbotGUI
{
    // ── Single log entry ───────────────────────────────────────────────────────
    public class LogEntry
    {
        public DateTime Timestamp { get; init; } = DateTime.Now;
        public string   Action    { get; init; } = "";

        public override string ToString()
            => $"[{Timestamp:HH:mm:ss}] {Action}";
    }

    // ── Activity log — records key chatbot actions ─────────────────────────────
    public class ActivityLog
    {
        private readonly List<LogEntry> _entries = new();

        // ── Log an action ──────────────────────────────────────────────────────
        public void Log(string action)
        {
            _entries.Add(new LogEntry { Timestamp = DateTime.Now, Action = action });
        }

        // ── Return last N entries (default 10) ───────────────────────────────
        public string GetSummary(int count = 10)
        {
            if (_entries.Count == 0)
                return "No actions recorded yet.";

            var recent = _entries.TakeLast(count).Reverse().ToList();
            var sb = new StringBuilder();
            sb.AppendLine($"📋 Recent Activity (last {Math.Min(count, _entries.Count)} actions):");
            for (int i = 0; i < recent.Count; i++)
                sb.AppendLine($"  {i + 1}. {recent[i]}");
            return sb.ToString().TrimEnd();
        }

        // ── Full history ───────────────────────────────────────────────────────
        public string GetFullHistory()
        {
            if (_entries.Count == 0)
                return "No actions recorded yet.";

            var sb = new StringBuilder();
            sb.AppendLine($"📋 Full Activity History ({_entries.Count} entries):");
            for (int i = 0; i < _entries.Count; i++)
                sb.AppendLine($"  {i + 1}. {_entries[i]}");
            return sb.ToString().TrimEnd();
        }

        public int Count => _entries.Count;
    }
}
