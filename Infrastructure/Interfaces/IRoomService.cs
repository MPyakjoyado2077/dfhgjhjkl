using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IRoomService
{
    public Task<List<Room>> GetAllAsync();
    public Task<Room> GetByIdAsync(int id);
    public Task<int> CreateAsync(Room request);
    public Task<bool> UpdateAsync(int id, Room request);
    public Task<bool> DeleteAsync(int id);
}
