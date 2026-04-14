using System;

namespace SmartPlannerApp
{
    public class TaskItem
    {
        public string Title { get; set; }
        public DateTime Time { get; set; }
        public string Priority { get; set; }
        public bool IsCompleted { get; set; }

        public override string ToString()
        {
            return $"{Title} | {Priority} | {Time}";
        }
    }
}