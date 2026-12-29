using Microsoft.EntityFrameworkCore;
using SqliteWasmHelper;
using Study_Tracker_BlazorApp.Data;
using Study_Tracker_BlazorApp.Models;

namespace Study_Tracker_BlazorApp.Services
{
    //Contains our CRUD functions
    public class TaskService
    {
        private readonly ISqliteWasmDbContextFactory<AppDbContext> _dbContextFactory;

        public TaskService(ISqliteWasmDbContextFactory<AppDbContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        //READ : unfinished tasks first, then by priority, then oldest first
        public async Task<List<TaskItem>> GetTasksAsync()
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync();
            var tasks = await context.TaskItems.AsNoTracking().ToListAsync();
            return tasks
                .OrderBy(t => t.IsCompleted)
                .ThenBy(t => Array.IndexOf(TaskItem.Priorities, t.PriorityLabel))
                .ThenBy(t => t.Id)
                .ToList();
        }

        //CREATE or UPDATE : a task that has no Id yet is added
        public async Task SaveTaskAsync(TaskItem task)
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync();
            task.Title = task.Title?.Trim();
            context.TaskItems.Update(task);
            await context.SaveChangesAsync();
        }

        //DELETE
        public async Task DeleteTaskAsync(int id)
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync();
            var task = await context.TaskItems.FindAsync(id);
            if (task == null) return;

            context.TaskItems.Remove(task);
            await context.SaveChangesAsync();
        }
    }
}
