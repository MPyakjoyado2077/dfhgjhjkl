using Dapper;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class RoomService : IRoomService
{
    private readonly ILogger<RoomService> _logger;
    private readonly Context _contaxt;

    public RoomService(Context contaxt, ILogger<RoomService> logger)
    {
        _logger = logger;
        _contaxt = contaxt;
    }

    public async Task<List<Room>> GetAllAsync()
    {
        _logger.LogInformation("Получение всех комнат");

        using var connection = _contaxt.GetConnection();

        var cmd = @"select * from rooms";

        var rooms = await connection.QueryAsync<Room>(cmd);

        return rooms.ToList();
    }

    public async Task<Room> GetByIdAsync(int id)
    {
        _logger.LogInformation("Получение комнаты с ID {RoomId}", id);

        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id));

        using var connection = _contaxt.GetConnection();

        var cmd = @"select * from rooms where id = @id";

        var room = await connection.QueryFirstOrDefaultAsync<Room>(cmd, new { id });

        if (room == null)
            throw new KeyNotFoundException($"Room with id {id} not found");

        return room;
    }

    public async Task<int> CreateAsync(Room request)
    {
        _logger.LogInformation("Создание комнаты");

        if (request == null)
            throw new ArgumentNullException(nameof(request));

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Room name is required");

        if (request.Name.Length > 255)
            throw new ArgumentException("Room name is too long");

        if (request.Capacity <= 0)
            throw new ArgumentException("Capacity must be greater than 0");

        if (request.PricePerHour <= 0){
            throw new ArgumentException("Price per hour must be greater than 0");
        }
        using var connection = _contaxt.GetConnection();

        var cmd =
            @"
        insert into rooms (name, capacity, priceperhour, createdat)
        values (@name, @capacity, @priceperhour, @createdat)
        returning id";

        var id = await connection.ExecuteScalarAsync<int>(
            cmd,
            new
            {
                request.Name,
                request.Capacity,
                request.PricePerHour,
                CreatedAt = DateTime.UtcNow,
            }
        );

        _logger.LogInformation("Комната {RoomName} создана с ID {RoomId}", request.Name, id);

        return id;
    }

    public async Task<bool> UpdateAsync(int id, Room request)
    {
        _logger.LogInformation("Обновление комнаты {RoomId}", id);

        if (id <= 0)
         {   throw new ArgumentOutOfRangeException(nameof(id));
         }
        if (request == null)
          {  throw new ArgumentNullException(nameof(request));
          }
        if (string.IsNullOrWhiteSpace(request.Name))
            {throw new ArgumentException("Room name is required");
            }
        if (request.Name.Length > 255)
            {throw new ArgumentException("Room name is too long");
            }
        if (request.Capacity <= 0)
            {throw new ArgumentException("Capacity must be greater than 0");
            }
        if (request.PricePerHour <= 0)
            {throw new ArgumentException("Price per hour must be greater than 0");
            }
        using var connection = _contaxt.GetConnection();

        var cmd =
            @"
        update rooms
        set name = @name,
            capacity = @capacity,
            priceperhour = @priceperhour
        where id = @id";

        var result = await connection.ExecuteAsync(
            cmd,
            new
            {
                id,
                request.Name,
                request.Capacity,
                request.PricePerHour,
            }
        );

        if (result == 0)
            throw new KeyNotFoundException($"Room with id {id} not found");

        _logger.LogInformation("Комната {RoomId} обновлена", id);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation("Удаление комнаты {RoomId}", id);

        if (id <= 0)
           { throw new ArgumentOutOfRangeException(nameof(id));
           }
        using var connection = _contaxt.GetConnection();

        var cmd = @"delete from rooms where id = @id";

        var result = await connection.ExecuteAsync(cmd, new { id });

        if (result == 0)
          {  throw new KeyNotFoundException($"Room with id {id} not found");
          }
        _logger.LogInformation("Комната {RoomId} удалена", id);

        return true;
    }
}
