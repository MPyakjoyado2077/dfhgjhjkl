using Dapper;
using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

public class BookingService : IBookingService
{
    private readonly Context _context;
    private readonly ILogger<BookingService> _logger;

    public BookingService(Context context, ILogger<BookingService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Booking>> GetCompanyIdBookingsAsync(int companyId)
    {
        _logger.LogInformation("Get booking companyid {CompanyId}", companyId);

        if (companyId <= 0)
           { throw new ArgumentOutOfRangeException(nameof(companyId));
           }
        using var connection = _context.GetConnection();

        var cmd = @"select * from bookings where companyid = @companyId";

        return await connection.QueryAsync<Booking>(cmd, new { companyId });
    }

    public async Task<int> CreateBookingAsync(CreateBookingRequest request)
    {
        if (request.StartTime >= request.EndTime)
            {throw new ArgumentException("Invalid time");
            }
        using var conn = _context.GetConnection();

        var priceSql =
            @"SELECT r.price_per_hour
                     FROM workspaces w
                     JOIN rooms r ON w.room_id = r.id
                     WHERE w.id = @WorkspaceId";

        var price = await conn.ExecuteScalarAsync<decimal>(priceSql, request);

        var hours = (request.EndTime - request.StartTime).TotalHours;
        var total = (decimal)hours * price;

        var insertSql =
            @"INSERT INTO bookings
                    (company_id, workspace_id, booking_date, start_time, end_time, total_price, status, created_at)
                    VALUES (@CompanyId, @WorkspaceId, @BookingDate, @StartTime, @EndTime, @Total, 'pending', now())
                    RETURNING id";

        var id = await conn.ExecuteScalarAsync<int>(
            insertSql,
            new
            {
                request.CompanyId,
                request.WorkspaceId,
                request.BookingDate,
                request.StartTime,
                request.EndTime,
                Total = total,
            }
        );

        _logger.LogInformation("Booking created: {Id}", id);

        return id;
    }

    public async Task<bool> UpdateBookingStatusAsync(int id, string status)
    {
        _logger.LogInformation("update booking {Id}", id);

        if (id <= 0)
            {throw new ArgumentException("Invalid booking ID");
            }
        if (string.IsNullOrWhiteSpace(status))
           { throw new ArgumentException("Status is required");
           }
        using var connection = _context.GetConnection();

        var cmd = @"update bookings set status = @status where id = @id";

        var result = await connection.ExecuteAsync(cmd, new { id, status });

        if (result == 0)
            {throw new InvalidOperationException($"Booking {id} not found");
            }
        return true;
    }

    public async Task<IEnumerable<Booking>> GetBookingsByDateAsync(DateTime date)
    {
        _logger.LogInformation("get booking by date {Date}", date);

        using var connection = _context.GetConnection();

        var cmd = @"select * from bookings where bookingdate = @date";

        return await connection.QueryAsync<Booking>(cmd, new { date });
    }
}
