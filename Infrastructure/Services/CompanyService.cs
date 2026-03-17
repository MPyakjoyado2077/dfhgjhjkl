using Dapper;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

public class CompanyService : ICompanyService
{
    private readonly Context _context;
    private readonly ILogger<CompanyService> _logger;

    public CompanyService(Context context, ILogger<CompanyService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Companie>> GetAllCompaniesAsync()
    {
        var sql = "SELECT * FROM companies";

        using var conn = _context.GetConnection();
        return await conn.QueryAsync<Companie>(sql);
    }

    public async Task<Companie?> GetByIdCompaniesAsync(int id)
    {
        var sql = "SELECT * FROM companies WHERE id = @Id";

        using var conn = _context.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<Companie>(sql, new { Id = id });
    }

    public async Task<int> CreateCompaniesAsync(Companie companie)
    {
        try
        {
            var sql =
                @"INSERT INTO companies(name, phone, email, createdat)
                        VALUES (@Name, @Phone, @Email, now())
                        ";

            using var conn = _context.GetConnection();
            var result = await conn.ExecuteScalarAsync<int>(sql, companie);

            _logger.LogInformation("Companie created:{Name}", companie.Name);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Companie");
            throw;
        }
    }

    public async Task<bool> UpdateCompaniesAsync(int id, Companie companie)
    {
        var sql =
            @"UPDATE companies 
                    SET name=@Name, phone=@Phone, email=@Email
                    WHERE id=@Id";

        using var conn = _context.GetConnection();
        var result = await conn.ExecuteAsync(
            sql,
            new
            {
                Id = id,
                Name = companie.Name,
                Phone = companie.Phone,
                Email = companie.Email,
            }
        );

        _logger.LogInformation("Companie updated: {Id}", id);

        return result > 0;
    }

    public async Task<bool> DeleteCompaniesAsync(int id)
    {
        var sql = "DELETE FROM companies WHERE id=@Id";

        using var conn = _context.GetConnection();
        var result = await conn.ExecuteAsync(sql, new { Id = id });

        _logger.LogInformation("Companie deleted:{Id}", id);

        return result > 0;
    }
}
