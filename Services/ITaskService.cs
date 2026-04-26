using BlazorServer2.Models;

namespace BlazorServer2.Services
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetUserTasksAsync(string userId);
        Task<List<Category>> GetAllCategoriesAsync();
        Task AddTaskAsync(TaskItem task);
        Task UpdateTaskAsync(TaskItem task);
        Task DeleteTaskAsync(int id);
        Task<int> GetCompletedCountAsync(string userId);
        Task<int> GetOverdueCountAsync(string userId);
    }
}