using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IWorkspaceService
{
   Task<IEnumerable<Workspace>> GetAllAsync();
    Task<Workspace> GetByIdAsync(int id);
    Task<IEnumerable<Workspace>> GetByRoomAsync(int roomId);
    Task<int> CreateAsync(Workspace request);
    Task<bool> UpdateAsync(int id, Workspace request);
    Task<bool> DeleteAsync(int id);
    }
