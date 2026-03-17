using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingControllers : ControllerBase
{
    private readonly ILogger<BookingService> _logger;
    private readonly IBookingService _bookingService;

    public BookingControllers(ILogger<BookingService> logger, IBookingService bookingService)
    {
        _logger = logger;
        _bookingService = bookingService;
    }

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetByCompany(int companyId)
    {
        _logger.LogInformation("Запрос на получение бронирований компании {CompanyId}", companyId);

        var bookings = await _bookingService.GetCompanyIdBookingsAsync(companyId);

        return Ok(bookings);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingRequest request)
    {
        _logger.LogInformation(
            "Запрос на создание бронирования CompanyId={CompanyId}, WorkspaceId={WorkspaceId}",
            request.CompanyId,
            request.WorkspaceId
        );

        var id = await _bookingService.CreateBookingAsync(request);

        return Created($"/api/bookings/{id}", new { id });
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        _logger.LogInformation(
            "Запрос на обновление статуса бронирования {BookingId} → {Status}",
            id,
            status
        );

        await _bookingService.UpdateBookingStatusAsync(id, status);

        return Ok(new { message = "Updated successfully" });
    }

    [HttpGet("daily")]
    public async Task<IActionResult> GetDaily([FromQuery] DateTime date)
    {
        _logger.LogInformation("Запрос на получение бронирований за дату {Date}", date);

        var bookings = await _bookingService.GetBookingsByDateAsync(date);

        return Ok(bookings);
    }

    
}
