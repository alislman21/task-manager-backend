using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.DTOs.RequestDTO;
using TaskManager.DTOs.ResponseDTO;
using TaskManager.Models;

namespace TaskManager.Services
{
    public class StepServices
    {
        private readonly ApplicationDbContext _context;

        public StepServices(ApplicationDbContext context)
        {
            _context = context;
        }

        // Update Status
        public async Task<ResStepDto> ToggleStatusAsync(int Id, int taskId)
        {
            var step = await _context.Steps.FindAsync(Id);

            if (step == null)
            {
                return null;
            }

            if (step.TaskItemId != taskId)
            {
                return null;
            }

            step.IsCompleted = !step.IsCompleted;
            await _context.SaveChangesAsync();

            return new ResStepDto {
                Id = step.Id,
                Title = step.Title,
                IsCompleted = step.IsCompleted
            };
        }

        // Update Step
        public async Task<ResStepDto> UpdateStepTitleAsync(int id, ReqStepDto dto)
        {
            var step = await _context.Steps.FindAsync(id);
            if (step == null)
            {
                return null;
            }

            step.Title = dto.Title;

            await _context.SaveChangesAsync();
            return new ResStepDto
            {
                Id = step.Id,
                Title = dto.Title,
                IsCompleted = dto.IsCompleted,
            };
        }

        // Create Step
        public async Task<ResStepDto> CreateStepAsync(ReqStepDto dto) 
        {
            if (dto == null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return null;
            }


            Step step = new Step
            {
                Title = dto.Title,
                IsCompleted = dto.IsCompleted,
                TaskItemId = dto.TaskItemId,
            };

            await _context.Steps.AddAsync(step);
            await _context.SaveChangesAsync();

            return new ResStepDto
            {
                Id = step.Id,
                Title = dto.Title,
                IsCompleted = dto.IsCompleted,
            };
        }

        // Delete
        public async Task<bool> DeleteStepAsync(int id)
        {
            var step = await _context.Steps.FindAsync(id);

            if (step == null)
            {
                return false;
            }

            _context.Steps.Remove(step);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
