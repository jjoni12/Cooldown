using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Cooldown
{
    public sealed class UsageWindow
    {
        public string Label;
        public TimeSpan Length;
        public double UsedPercent;
        public DateTimeOffset? ResetsAt;

        public double EffectivePercent =>
            ResetsAt.HasValue && ResetsAt.Value <= DateTimeOffset.Now ? 0 : UsedPercent;

        public bool FixedReset;

        public bool IsIdle => !FixedReset && Math.Round(EffectivePercent) == 0;

        public string TimeText => IsIdle ? Text.Duration(Length) : Text.Remaining(ResetsAt);

        public static TimeSpan MonthEndingAt(DateTimeOffset? reset) =>
            reset.HasValue ? reset.Value - reset.Value.AddMonths(-1) : TimeSpan.FromDays(30);
    }

    public sealed class ServiceUsage
    {
        public string Id;
        public string Name;
        public List<UsageWindow> Windows = new List<UsageWindow>();
        public string Error;
        public DateTimeOffset? FetchedAt;

        /// <summary>Another service whose limit this one also spends ("grok" for a Cursor plan unified with Grok).</summary>
        public string SharedWith;

        /// <summary>The two bars on the taskbar, shortest first; model-specific limits ("1w|Fable") only when nothing else is reported.</summary>
        public List<UsageWindow> ChipWindows
        {
            get
            {
                var main = Windows.Where(w => w.Label.IndexOf('|') < 0).ToList();
                return (main.Count > 0 ? main : Windows).OrderBy(w => w.Length).Take(2).ToList();
            }
        }

        public static ServiceUsage Empty(IUsageProvider p) => new ServiceUsage { Id = p.Id, Name = p.Name };
    }

    public interface IUsageProvider
    {
        string Id { get; }
        string Name { get; }

        bool IsSetUp { get; }

        Task<ServiceUsage> FetchAsync(CancellationToken ct);
    }

    public sealed class UsageException : Exception
    {
        public UsageException(string message, bool transient = false) : base(message) => Transient = transient;

        /// <summary>Likely to clear up on its own (no network yet), so worth another try soon.</summary>
        public bool Transient { get; }

        public static UsageException Server(string service, int status) => new UsageException(Text.ServerError(service, status));
    }

    public sealed class RateLimitedException : Exception
    {
        public RateLimitedException(TimeSpan? retryAfter) : base("429") => RetryAfter = retryAfter;

        public TimeSpan? RetryAfter { get; }
    }
}
