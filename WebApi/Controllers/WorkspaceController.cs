using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Middlewares;

[ApiController]
[Route("api/workspaces")]
public class WorkspaceController : ControllerBase
{
    private readonly ILogger<WorkspaceController> _logger;
    private readonly IWorkspaceService _workspaceService;

    public WorkspaceController(
        ILogger<WorkspaceController> logger,
        IWorkspaceService workspaceService
    )
    {
        _logger = logger;
        _workspaceService = workspaceService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Запрос на получение всех рабочих мест");

        var workspaces = await _workspaceService.GetAllAsync();

        return Ok(workspaces);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("Запрос на получение workspace {WorkspaceId}", id);

        var workspace = await _workspaceService.GetByIdAsync(id);

        return Ok(workspace);
    }

    [HttpGet("room/{roomId}")]
    public async Task<IActionResult> GetByRoom(int roomId)
    {
        _logger.LogInformation("Запрос на получение рабочих мест комнаты {RoomId}", roomId);

        var workspaces = await _workspaceService.GetByRoomAsync(roomId);

        return Ok(workspaces);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Workspace request)
    {
        _logger.LogInformation("Запрос на создание workspace {WorkspaceName}", request.Name);

        var id = await _workspaceService.CreateAsync(request);

        return Ok(new { id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Workspace request)
    {
        _logger.LogInformation("Запрос на обновление workspace {WorkspaceId}", id);

        await _workspaceService.UpdateAsync(id, request);

        return Ok(new { message = "Updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("Запрос на удаление workspace {WorkspaceId}", id);

        await _workspaceService.DeleteAsync(id);

        return Ok(new { message = "Deleted successfully" });
    }
}
