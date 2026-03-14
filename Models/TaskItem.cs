using System;

namespace TaskApiWeb.Models
{
    public class TaskItem
    {
        public enum PriorityLevel
        {
            Low,
            Medium,
            High
        }

        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsCompleted { get; set; }
        public PriorityLevel Priority { get; set; } = PriorityLevel.Medium;

    }
}
