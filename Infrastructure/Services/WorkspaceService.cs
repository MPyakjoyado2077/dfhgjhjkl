using Dapper;
using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace WebAPI.Controllers;

public class WorkspaceService : IWorkspaceService
{
    private ILogger<WorkspaceService> _logger;
    private Context _context;

    public WorkspaceService(Context context, ILogger<WorkspaceService> logger)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IEnumerable<Workspace>> GetAllAsync()
    {
        _logger.LogInformation("get all Workspace");

        using var connection = _context.GetConnection();

        var cmd = @"select * from workspaces";

        return await connection.QueryAsync<Workspace>(cmd);
    }

    public async Task<Workspace> GetByIdAsync(int id)
    {
        _logger.LogInformation("Get workspace {WorkspaceId}", id);

        if (id <= 0)
           { throw new ArgumentOutOfRangeException(nameof(id));
           }
        using var connection = _context.GetConnection();

        var cmd = @"select * from workspaces where id = @id";

        var workspace = await connection.QueryFirstOrDefaultAsync<Workspace>(cmd, new { id });

        if (workspace == null)
            throw new KeyNotFoundException($"Workspace with id {id} not found");

        return workspace;
    }

    public async Task<IEnumerable<Workspace>> GetByRoomAsync(int roomId)
    {
        _logger.LogInformation("Get workspace by roomid {RoomId}", roomId);

        if (roomId <= 0)
            {throw new ArgumentOutOfRangeException(nameof(roomId));
            }
        using var connection = _context.GetConnection();

        var checkRoom = @"select count(1) from rooms where id = @roomId";
        var exists = await connection.ExecuteScalarAsync<int>(checkRoom, new { roomId });

        if (exists == 0)
           { throw new KeyNotFoundException($"Room with id {roomId} not found");
           }
        var cmd = @"select * from workspaces where roomid = @roomId";

        return await connection.QueryAsync<Workspace>(cmd, new { roomId });
    }

    public async Task<int> CreateAsync(Workspace request)
    {
        _logger.LogInformation("create workspace");

        if (request == null)
            throw new ArgumentNullException(nameof(request));

        if (string.IsNullOrWhiteSpace(request.Name))
          {  throw new ArgumentException("Workspace name is required");
          }
       
        if (string.IsNullOrWhiteSpace(request.Type))
           { throw new ArgumentException("Workspace type is required");
           }
      

        if (request.RoomId <= 0)
      {      throw new ArgumentException("RoomId is required");
      }
        using var connection = _context.GetConnection();

        var checkRoom = @"select count(1) from rooms where id = @roomId";
        var exists = await connection.ExecuteScalarAsync<int>(checkRoom, new { request.RoomId });

        if (exists == 0)
       {     throw new KeyNotFoundException($"Room with id {request.RoomId} not found");
       }
        var cmd =
            @"
            insert into workspaces (roomid, name, type, createdat)
            values (@roomid, @name, @type, @createdat)
            returning id";

        var id = await connection.ExecuteScalarAsync<int>(
            cmd,
            new
            {
                request.RoomId,
                request.Name,
                request.Type,
                CreatedAt = DateTime.UtcNow,
            }
        );

        _logger.LogInformation(
            "Workspace {WorkspaceName} создан с ID {WorkspaceId}",
            request.Name,
            id
        );

        return id;
    }

    public async Task<bool> UpdateAsync(int id, Workspace request)
    {
        _logger.LogInformation("Обновление workspace {WorkspaceId}", id);

        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id));

        if (request == null)
           { throw new ArgumentNullException(nameof(request));
           }
        if (string.IsNullOrWhiteSpace(request.Name))
            {throw new ArgumentException("Workspace name is required");
            }
        if (string.IsNullOrWhiteSpace(request.Type))
           { throw new ArgumentException("Workspace type is required");
           }
        if (request.RoomId <= 0)
            {throw new ArgumentException("RoomId is required");
            }
        using var connection = _context.GetConnection();

        var checkRoom = @"select count(1) from rooms where id = @roomId";
        var exists = await connection.ExecuteScalarAsync<int>(checkRoom, new { request.RoomId });

        if (exists == 0)
           { throw new KeyNotFoundException($"Room with id {request.RoomId} not found");
           }
        var cmd =
            @"
            update workspaces
            set roomid = @roomid,
                name = @name,
                type = @type
            where id = @id";

        var result = await connection.ExecuteAsync(
            cmd,
            new
            {
                id,
                request.RoomId,
                request.Name,
                request.Type,
            }
        );

        if (result == 0)
            {throw new KeyNotFoundException($"Workspace with id {id} not found");
            }
        _logger.LogInformation("Workspace {WorkspaceId} обновлён", id);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation("Удаление workspace {WorkspaceId}", id);

        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id));

        using var connection = _context.GetConnection();

        var cmd = @"delete from workspaces where id = @id";

        var result = await connection.ExecuteAsync(cmd, new { id });

        if (result == 0)
            throw new KeyNotFoundException($"Workspace with id {id} not found");

        _logger.LogInformation("Workspace {WorkspaceId} delete", id);

        return true;
    }
}
