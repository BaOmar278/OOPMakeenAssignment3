using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenPart2.Models.TaskTrackerApplication
{
    public class TaskList
    {
        private List<Task> tasks = new List<Task>();

        public void AddTask(Task task)
        {
            tasks.Add(task);
        }

        public void MarkComplete(string taskTitle)
        {
            foreach (var t in tasks)
            {
                if (t.Title.Equals(taskTitle, StringComparison.OrdinalIgnoreCase))
                {
                    t.MarkComplete();
                    Console.WriteLine($"Task '{taskTitle}' marked as completed ✅");
                    return;
                }
            }
            Console.WriteLine($"Task '{taskTitle}' not found ❌");
        }


        public List<Task> this[TaskPriority priority]
        {
            get
            {
                List<Task> filtered = new List<Task>();
                foreach (var t in tasks)
                {
                    if (t.Priority == priority)
                        filtered.Add(t);
                }
                return filtered;
            }
        }

      
        public void ShowAll()
        {
            Console.WriteLine("\nAll Tasks:");
            foreach (var t in tasks)
            {
                Console.WriteLine(t);
            }
        }
    }
}

