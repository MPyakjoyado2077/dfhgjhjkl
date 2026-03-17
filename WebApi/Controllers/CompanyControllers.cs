using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/companies")]
public class CompanyControllers : ControllerBase
{
    private readonly ICompanyService _companyService;
    private readonly ILogger<CompanyControllers> _logger;

    public CompanyControllers(ICompanyService companyService, ILogger<CompanyControllers> logger)
    {
        _companyService = companyService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        _logger.LogInformation("Получение списка компаний");
        var companies = await _companyService.GetAllCompaniesAsync();
        return Ok(companies);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        _logger.LogInformation("Получение компаний через айди");
        var companies = await _companyService.GetByIdCompaniesAsync(id);
        return Ok(companies);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Companie request)
    {
        _logger.LogInformation("Запрос на создание компании");

        var id = await _companyService.CreateCompaniesAsync(request);

        return Ok(new { id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Companie request)
    {
        _logger.LogInformation("Запрос на обновление компании {CompanyId}", id);

        await _companyService.UpdateCompaniesAsync(id, request);

        return Ok(new { message = "Updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("Запрос на удаление компании {CompanyId}", id);

        await _companyService.DeleteCompaniesAsync(id);

        return Ok(new { message = "Deleted successfully" });
    }
}
