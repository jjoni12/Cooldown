using System;
using System.Threading;
using System.Threading.Tasks;

namespace Cooldown.Providers
{
    // Fixed sample numbers instead of real accounts, for screenshots: run with COOLDOWN_DEMO=1.
    public sealed class DemoProvider : IUsageProvider
    {
        readonly (string Label, TimeSpan Length, double Used, TimeSpan Left, bool Fixed)[] _windows;

        DemoProvider(string id, string name, params (string, TimeSpan, double, TimeSpan, bool)[] windows)
        {
            Id = id;
            Name = name;
            _windows = windows;
        }

        public static bool On => Environment.GetEnvironmentVariable("COOLDOWN_DEMO") == "1";

        public static IUsageProvider[] All() => new IUsageProvider[]
        {
            new DemoProvider("claude", "Claude",
                ("5h", TimeSpan.FromHours(5), 78, new TimeSpan(2, 14, 0), false),
                ("1w", TimeSpan.FromDays(7), 41, new TimeSpan(4, 6, 0, 0), false),
                ("1w|Fable", TimeSpan.FromDays(7), 18, new TimeSpan(4, 6, 0, 0), false)),
            new DemoProvider("gpt", "GPT",
                ("5h", TimeSpan.FromHours(5), 23, new TimeSpan(3, 40, 0), false),
                ("1w", TimeSpan.FromDays(7), 93, new TimeSpan(1, 2, 0, 0), false)),
            new DemoProvider("cursor", "Cursor",
                ("1w", TimeSpan.FromDays(7), 52, new TimeSpan(3, 9, 0, 0), true)),
            new DemoProvider("copilot", "Copilot",
                ("premium", TimeSpan.FromDays(30), 34, new TimeSpan(17, 0, 0, 0), true)),
            new DemoProvider("antigravity", "Antigravity · Gemini",
                ("5h", TimeSpan.FromHours(5), 12, new TimeSpan(4, 10, 0), false),
                ("1w", TimeSpan.FromDays(7), 27, new TimeSpan(5, 3, 0, 0), false)),
            new DemoProvider("grok", "Grok",
                ("1w", TimeSpan.FromDays(7), 8, new TimeSpan(6, 1, 0, 0), false)),
            new DemoProvider("opencode", "OpenCode Go",
                ("5h", TimeSpan.FromHours(5), 31, new TimeSpan(1, 50, 0), false),
                ("1w", TimeSpan.FromDays(7), 44, new TimeSpan(2, 8, 0, 0), false),
                ("1mo", TimeSpan.FromDays(30), 19, new TimeSpan(21, 0, 0, 0), true)),
        };

        // Every service is listed in settings, but only the first three start out shown.
        public static readonly string[] HiddenAtStart = { "copilot", "antigravity", "grok", "opencode" };

        public string Id { get; }
        public string Name { get; }
        public bool IsSetUp => true;

        public Task<ServiceUsage> FetchAsync(CancellationToken ct)
        {
            var usage = new ServiceUsage { Id = Id, Name = Name };
            foreach (var w in _windows)
            {
                usage.Windows.Add(new UsageWindow
                {
                    Label = w.Label,
                    Length = w.Length,
                    UsedPercent = w.Used,
                    ResetsAt = DateTimeOffset.Now + w.Left,
                    FixedReset = w.Fixed,
                });
            }
            return Task.FromResult(usage);
        }
    }
}
