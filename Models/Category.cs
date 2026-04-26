using System.Collections.Generic;

namespace BlazorServer2.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = "#6c757d";
        public string Icon { get; set; } = "📋";

        public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}