using System.ComponentModel.DataAnnotations;

namespace Study_Tracker_BlazorApp.Models
{
    public class TaskItem
    {
        public static readonly string[] Priorities = { "High", "Medium", "Low" };

        public int Id { get; set; }

        [Required(ErrorMessage = "Give the task a title.")]
        public string? Title { get; set; }
        public string? Subject { get; set; }
        public string? EstimatedTime { get; set; }
        public string? Priority { get; set; } = "Medium";
        public string? Notes { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Older versions saved "medium" in lowercase, so match without case.
        public string PriorityLabel =>
            Priorities.FirstOrDefault(p => p.Equals(Priority, StringComparison.OrdinalIgnoreCase)) ?? "Medium";

        // A copy to edit, so cancelling leaves the original untouched.
        public TaskItem Copy()
        {
            var copy = (TaskItem)MemberwiseClone();
            copy.Priority = PriorityLabel;
            return copy;
        }
    }
}
