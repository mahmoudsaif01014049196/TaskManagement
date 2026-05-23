using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;
        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }   

        public async Task<IEnumerable<ProjectTask>> GetByProjectIdAsync(Guid projectId)
          => await _context.Tasks.Where(t => t.ProjectId == projectId).ToListAsync();


        public async Task<ProjectTask?> GetByIdAsync(Guid id)
              => await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);


        public async Task<ProjectTask> CreateAsync(ProjectTask task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<ProjectTask> UpdateAsync(ProjectTask task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task DeleteAsync(ProjectTask task)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}
