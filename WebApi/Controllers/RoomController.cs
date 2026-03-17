using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;
[ApiController]
[Route("api/rooms")]
public class RoomController : ControllerBase
{
    private ILogger<RoomController> _logger;
    private IRoomService _roomService;

    public RoomController(IRoomService roomService, ILogger<RoomController> logger)
    {
        _roomService = roomService;
        _logger = logger;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Запрос на получение всех комнат");
        var rooms = await _roomService.GetAllAsync();
        return Ok(rooms);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("Запрос на получение комнаты {RoomId}", id);
        var room = await _roomService.GetByIdAsync(id);
        return Ok(room);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Room request)
    {
        _logger.LogInformation("Запрос на создание комнаты {RoomName}", request.Name);
        var id = await _roomService.CreateAsync(request);
        return Ok(new{id});
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Room request)
    {
        _logger.LogInformation("Запрос на обновление комнаты {RoomId}", id);

        await _roomService.UpdateAsync(id, request);

        return Ok(new { message = "Updated successfully" });
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("Запрос на удаление комнаты {RoomId}", id);

        await _roomService.DeleteAsync(id);

        return Ok(new { message = "Deleted successfully" });
    }
}