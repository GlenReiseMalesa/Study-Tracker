using System.Text.Json;
using Microsoft.JSInterop;

namespace Study_Tracker_BlazorApp.Services
{
    public class Countdown
    {
        public int Minutes { get; set; }
        public double SecondsLeft { get; set; }

        // Set only while running. Using a clock time keeps the countdown right
        // when the phone sleeps or the page is closed.
        public DateTimeOffset? EndsAt { get; set; }
    }

    // One countdown per task, kept in the browser's local storage.
    public class CountdownService
    {
        private const string StorageKey = "study-tracker-countdowns";
        private readonly IJSRuntime _js;
        private Dictionary<int, Countdown> _countdowns = new();
        private bool _ticking;

        public CountdownService(IJSRuntime js) => _js = js;

        public event Action? Changed;

        public async Task LoadAsync()
        {
            var json = await _js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            try
            {
                if (json != null) _countdowns = JsonSerializer.Deserialize<Dictionary<int, Countdown>>(json) ?? new();
            }
            catch (JsonException)
            {
                // Unreadable data only costs the countdown progress, so start afresh.
            }
            _ = TickAsync();
        }

        // Null until started, or when the task's time has been changed since.
        private Countdown? Find(int taskId, int minutes) =>
            _countdowns.TryGetValue(taskId, out var countdown) && countdown.Minutes == minutes ? countdown : null;

        public bool IsStarted(int taskId, int minutes) => Find(taskId, minutes) != null;

        public bool IsRunning(int taskId, int minutes) => Find(taskId, minutes)?.EndsAt != null;

        public TimeSpan TimeLeft(int taskId, int minutes)
        {
            var countdown = Find(taskId, minutes);
            return TimeSpan.FromSeconds(countdown == null ? minutes * 60 : Math.Ceiling(SecondsLeft(countdown)));
        }

        // Starts or resumes. Only one task is studied at a time, so any other countdown pauses.
        public async Task StartAsync(int taskId, int minutes)
        {
            foreach (var other in _countdowns.Values) Stop(other);
            var countdown = Find(taskId, minutes) ?? new Countdown { Minutes = minutes, SecondsLeft = minutes * 60 };
            countdown.EndsAt = DateTimeOffset.UtcNow.AddSeconds(countdown.SecondsLeft);
            _countdowns[taskId] = countdown;
            await SaveAsync();
            _ = TickAsync();
        }

        public async Task PauseAsync(int taskId)
        {
            if (!_countdowns.TryGetValue(taskId, out var countdown)) return;
            Stop(countdown);
            await SaveAsync();
        }

        public async Task ResetAsync(int taskId)
        {
            if (_countdowns.Remove(taskId)) await SaveAsync();
        }

        private static double SecondsLeft(Countdown countdown) =>
            countdown.EndsAt is { } end ? Math.Max(0, (end - DateTimeOffset.UtcNow).TotalSeconds) : countdown.SecondsLeft;

        private static void Stop(Countdown countdown)
        {
            countdown.SecondsLeft = SecondsLeft(countdown);
            countdown.EndsAt = null;
        }

        private async Task SaveAsync()
        {
            Changed?.Invoke();
            await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, JsonSerializer.Serialize(_countdowns));
        }

        private async Task TickAsync()
        {
            if (_ticking) return;
            _ticking = true;
            while (_countdowns.Values.FirstOrDefault(c => c.EndsAt != null) is { } running)
            {
                if (SecondsLeft(running) <= 0)
                {
                    Stop(running);
                    await SaveAsync();
                }
                else
                {
                    Changed?.Invoke();
                    await Task.Delay(250);
                }
            }
            _ticking = false;
        }
    }
}
