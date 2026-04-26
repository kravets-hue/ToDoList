using Microsoft.EntityFrameworkCore;
using BlazorServer2.Data;
using BlazorServer2.Models;

namespace BlazorServer2.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskItem>> GetUserTasksAsync(string userId)
        {
            return await _context.Tasks
                .Include(t => t.Category)
                .Where(t => t.UserId == userId)
                .OrderBy(t => t.IsCompleted)
                .ThenByDescending(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task AddTaskAsync(TaskItem task)
        {
            task.CreatedAt = DateTime.Now;
            task.Id = 0; // гарантуємо, що Id не задано
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            var existing = await _context.Tasks.FindAsync(task.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(task);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetCompletedCountAsync(string userId)
        {
            return await _context.Tasks.CountAsync(t => t.UserId == userId && t.IsCompleted);
        }

        public async Task<int> GetOverdueCountAsync(string userId)
        {
            return await _context.Tasks.CountAsync(t => t.UserId == userId && !t.IsCompleted && t.DueDate < DateTime.Today);
        }
    }
}