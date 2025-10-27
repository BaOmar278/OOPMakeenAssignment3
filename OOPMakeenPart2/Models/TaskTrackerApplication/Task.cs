using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenPart2.Models.TaskTrackerApplication
{
    public class Task
    {
        private string v1;
        private string v2;
        private TaskPriority high;

        public string Title { get; set; }
        public string Description { get; set; }
        public TaskPriority Priority { get; set; }
        public bool IsCompleted { get; set; }

        public Task(string title, string description, TaskPriority priority, bool isCompleted)
        {
            Title = title;
            Description = description;
            Priority = priority;
            IsCompleted = isCompleted;
        }

        public Task(string v1, string v2, TaskPriority high)
        {
            this.v1 = v1;
            this.v2 = v2;
            this.high = high;
        }

        public void MarkComplete()
        {
            IsCompleted = true;
        }

        public override string ToString()
        {
            return $"Title: {Title}, Priority: {Priority}, Completed: {IsCompleted}";
        }
    }
}
