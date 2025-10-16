using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.DTOs.RequestDTO;
using TaskManager.Models;
using TaskManager.DTOs.ResponseDTO;

namespace TaskManager.Services
{
    public class TaskItemService
    {
        private readonly ApplicationDbContext _context;

        public TaskItemService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Create 
        public async Task<ResTaskDto> CreateTaskItem(ReqTaskDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.UserId);

            if (user == null)
                throw new Exception($"User with Id {dto.UserId} not found.");

            var taskItem = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow,
                Priority = dto.Priority,
                Status = dto.Status,
                DueDate = dto.DueDate,
                UserId = dto.UserId,
                Steps = new List<Step>(),
                Tags = new List<Tag>()
            };

            // Add Tags
            if (dto.Tags != null)
            {
                foreach (var tagDto in dto.Tags)
                {
                    var tag = await ImplementTagToTask(tagDto.Id, tagDto.Name);

                    if (tag != null)
                        taskItem.Tags.Add(tag);
                }
            }

            // Add Steps
            if (dto.Steps != null)
            {
                taskItem.Steps = ImplementSteps(dto.Steps);
            }

            await _context.TaskItems.AddAsync(taskItem);
            await _context.SaveChangesAsync();

            return new ResTaskDto
            {
                Id = taskItem.Id,
                Title = taskItem.Title,
                Description = taskItem.Description,
                Status = taskItem.Status.ToString(),
                Priority = taskItem.Priority.ToString(),
                DueDate = taskItem.DueDate,
                CreatedAt = taskItem.CreatedAt,
                UserId = taskItem.UserId,
                Steps = taskItem.Steps.Select(s => new ResStepDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    IsCompleted = s.IsCompleted
                }).ToList(),
                Tags = taskItem.Tags.Select(t => new ReqTagDto
                {
                    Id = t.Id,
                    Name = t.Name
                }).ToList()
            };
        }


        // Read - Get all tasks for a user (with tags + steps)
        public async Task<ResTaskDto[]> UserTasks(int userId)
        {
            var taskItems = await _context.TaskItems
                .Where(t => t.UserId == userId)
                .Include(t => t.Tags)
                .Include(t => t.Steps)
                .ToArrayAsync();

            return taskItems.Select(t => new ResTaskDto
            {
                Id= t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status.ToString(),
                Priority = t.Priority.ToString(),
                DueDate = t.DueDate,
                CreatedAt = t.CreatedAt,
                UserId = t.UserId,

                Steps = t.Steps.Select(s => new ResStepDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    IsCompleted = s.IsCompleted
                }).ToList(),
                Tags = t.Tags.Select(tag => new ReqTagDto
                {
                    Id = tag.Id,
                    Name = tag.Name
                }).ToList()
            }).ToArray(); 
        }


        // Read - Get one task by id (with tags + steps)
        public async Task<ResTaskDto?> TaskByIdAsync(int taskId)
        {
            var taskItem = await _context.TaskItems
                .Include(t => t.Tags)
                .Include(t => t.Steps)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            return new ResTaskDto
            {
                Id = taskItem.Id,
                Title = taskItem.Title,
                Description = taskItem.Description,
                Status = taskItem.Status.ToString(),
                Priority = taskItem.Priority.ToString(),
                DueDate = taskItem.DueDate,
                CreatedAt = taskItem.CreatedAt,
                UserId = taskItem.UserId,
                Steps = taskItem.Steps.Select(s => new ResStepDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    IsCompleted = s.IsCompleted
                }).ToList(),
                Tags = taskItem.Tags.Select(t => new ReqTagDto
                {
                    Id = t.Id,
                    Name = t.Name
                }).ToList()
            };
        }

        // Update 
        public async Task<TaskItem?> UpdateTask(ReqTaskDto dto, int taskId)
        {
            var task = await _context.TaskItems
                .Include(t => t.Tags)
                .Include(t => t.Steps)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
                return null;

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = dto.Status;
            task.DueDate = dto.DueDate;
            task.Priority = dto.Priority;
            task.UserId = dto.UserId;

            // Update Tags clear then re-add
            task.Tags.Clear();
            if (dto.Tags != null)
            {
                foreach (var tagDto in dto.Tags)
                {
                    var tag = await ImplementTagToTask(tagDto.Id, tagDto.Name);

                    if (tag != null)
                        task.Tags.Add(tag);
                }
            }

            // Update Steps clear then re-add
            task.Steps.Clear();
            if (dto.Steps != null)
            {
                task.Steps = ImplementSteps(dto.Steps);
            }

            await _context.SaveChangesAsync();
            return task;
        }

        // Delete
        public async Task<bool> DeleteTaskByIdAsync(int taskId)
        {
            var task = await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId);
            if (task == null)
                return false;

            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();

            return true;
        }

        // Helper: Tags
        private async Task<Tag?> ImplementTagToTask(int? id, string? name)
        {
            Tag? tag = null;

            if (id.HasValue)
            {
                tag = await _context.Tags.FindAsync(id);
            }

            if (tag == null && !string.IsNullOrEmpty(name))
            {
                tag = await _context.Tags.FirstOrDefaultAsync(t => t.Name == name);
                if (tag == null)
                {
                    tag = new Tag { Name = name };
                    await _context.Tags.AddAsync(tag);
                }
            }

            return tag;
        }

        // Helper: Steps
        private List<Step> ImplementSteps(ICollection<ReqStepDto> dtos)
        {
            var steps = new List<Step>();
            foreach (var d in dtos)
            {
                steps.Add(new Step
                {
                    Title = d.Title,
                    IsCompleted = false
                });
            }
            return steps;
        }
    }
}
