using Domain.DTOs;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IBookingService
{
    Task<IEnumerable<Booking>> GetCompanyIdBookingsAsync(int companyId);
    Task<int> CreateBookingAsync(CreateBookingRequest request);
    Task<bool> UpdateBookingStatusAsync(int id, string status);
    Task<IEnumerable<Booking>> GetBookingsByDateAsync(DateTime date);
}