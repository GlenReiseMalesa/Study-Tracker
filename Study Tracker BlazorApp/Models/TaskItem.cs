using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace Study_Tracker_BlazorApp.Models
{
    public class TaskItem
    {
        public static readonly string[] Priorities = { "High", "Medium", "Low" };

        public int Id { get; set; }

        [Required(ErrorMessage = "Give the task a name.")]
        public string? Title { get; set; }
        public string? Subject { get; set; }

        // Stored as text. New tasks save whole minutes; older ones may hold "45 min" or "1 hour".
        public string? EstimatedTime { get; set; } = "25";
        public string? Priority { get; set; } = "Medium";
        public string? Notes { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Older versions saved "medium" in lowercase, so match without case.
        public string PriorityLabel =>
            Priorities.FirstOrDefault(p => p.Equals(Priority, StringComparison.OrdinalIgnoreCase)) ?? "Medium";

        [NotMapped]
        [Required(ErrorMessage = "Enter how many minutes to study.")]
        [Range(1, MaxMinutes, ErrorMessage = "Enter between 1 and 1440 minutes.")]
        public int? Minutes
        {
            get => ParseMinutes(EstimatedTime);
            set => EstimatedTime = value?.ToString();
        }

        // Falls back to the saved text when it can't be read as minutes.
        public string? TimeLabel => Minutes switch
        {
            null => EstimatedTime,
            1 => "1 minute",
            var minutes => $"{minutes} minutes"
        };

        private const int MaxMinutes = 1440;

        private static int? ParseMinutes(string? text)
        {
            if (int.TryParse(text, out var whole)) return whole;

            var match = Regex.Match(text?.Trim() ?? "",
                @"^(?:(\d{1,4}(?:[.,]\d{1,2})?)\s*h(?:ours?|rs?)?)?\s*(?:(\d{1,4})\s*(?:m(?:in(?:ute)?s?)?)?)?$",
                RegexOptions.IgnoreCase);
            if (!match.Success) return null;

            decimal.TryParse(match.Groups[1].Value.Replace(',', '.'), out var hours);
            int.TryParse(match.Groups[2].Value, out var minutes);
            var total = (int)(hours * 60) + minutes;
            return total is > 0 and <= MaxMinutes ? total : null;
        }

        // A copy to edit, so cancelling leaves the original untouched.
        public TaskItem Copy()
        {
            var copy = (TaskItem)MemberwiseClone();
            copy.Priority = PriorityLabel;
            return copy;
        }
    }
}
