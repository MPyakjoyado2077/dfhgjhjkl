using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICompanyService
{
    Task<IEnumerable<Companie>> GetAllCompaniesAsync();
    Task<Companie?> GetByIdCompaniesAsync(int id);
    Task<int> CreateCompaniesAsync(Companie companie);
    Task<bool> UpdateCompaniesAsync(int id, Companie companie);
    Task<bool> DeleteCompaniesAsync(int id);
}