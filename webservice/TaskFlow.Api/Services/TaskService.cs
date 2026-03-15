using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs.Task;
using TaskFlow.Api.Models;
using TaskFlow.Api.Messaging;

namespace TaskFlow.Api.Services;

public class TaskService
{
    private readonly AppDbContext _context;
    private readonly RabbitMqPublisher _publisher;

    public TaskService(AppDbContext context, RabbitMqPublisher publisher)
    {
        _context = context;
        _publisher = publisher;
    }

    // Get All Tasks by UserId
    public async Task<List<TaskResponseDto>> GetAllAsync(Guid userId)
    {
        return await _context.TaskItems
            .Where(t => t.UserId == userId)
            .Select(t => new TaskResponseDto(
                t.Id,
                t.Title,
                t.Description,
                t.IsCompleted,
                t.CreatedAt
            ))
            .ToListAsync();
    }

    // Get Task by Id
    public async Task<TaskResponseDto?> GetByIdAsync(Guid id)
    {
        var task = await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == id);

        if (task is null) return null;

        return new TaskResponseDto(
            task.Id,
            task.Title,
            task.Description,
            task.IsCompleted,
            task.CreatedAt
        );
    }

    // Create Task
    public async Task<TaskResponseDto> CreateAsync(CreateTaskDto dto, Guid userId)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            UserId = userId
        };

        _context.TaskItems.Add(task);
        await _context.SaveChangesAsync();

        await _publisher.PublishAsyn(new TaskNotificationMessage(
            task.Id,
            task.Title,
            userId
        ));

        return new TaskResponseDto(
            task.Id,
            task.Title,
            task.Description,
            task.IsCompleted,
            task.CreatedAt
        );
    }

    // Update Task
    public async Task<TaskResponseDto> UpdateAsync(Guid id, UpdateTaskDto dto, Guid userId)
    {
        var task = await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task is null) return null;

        task.Title = dto.Title ?? task.Title;
        task.Description = dto.Description;
        task.IsCompleted = dto.IsCompleted;

        await _context.SaveChangesAsync();

        return new TaskResponseDto(
            task.Id,
            task.Title,
            task.Description,
            task.IsCompleted,
            task.CreatedAt
        );
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var task = await _context.TaskItems
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task is null) return false;

        _context.TaskItems.Remove(task);
        await _context.SaveChangesAsync();

        return true;
    }
}