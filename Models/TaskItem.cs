using System;
using System.ComponentModel.DataAnnotations;
using BlazorServer2.Models;

namespace BlazorServer2.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва обов'язкова")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        public bool IsCompleted { get; set; }

        public int CategoryId { get; set; }

        public Priority Priority { get; set; }

        public string UserId { get; set; } = string.Empty;

        public virtual Category? Category { get; set; }
    }

    public enum Priority
    {
        Low, Medium, High, Urgent
    }
}