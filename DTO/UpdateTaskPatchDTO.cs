using System;
using System.Diagnostics;
using TaskApiWeb.Models;
using static TaskApiWeb.Models.TaskItem;
namespace TaskApiWeb.DTO
{
    public class UpdateTaskPatchDTO
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool? IsCompleted { get; set; }
        public PriorityLevel? Priority { get; set; }


    }
}
