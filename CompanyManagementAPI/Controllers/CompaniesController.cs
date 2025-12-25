using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CompanyManagementAPI.Data;
using CompanyManagementAPI.DTOs;
using CompanyManagementAPI.Models;

namespace CompanyManagementAPI.Controllers
{
    [ApiController]
    [Route("api/v1/companies")]
    public class CompaniesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CompaniesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> GetCompanies()
        {
            var companies = await _context.Companies
                                          .Select(c => new CompanyDto(c.Id, c.Name))
                                          .ToListAsync();
            return Ok(companies);
        }

        [HttpGet("{companyId}")]
        public async Task<ActionResult<CompanyDto>> GetCompany(int companyId)
        {
            var company = await _context.Companies
                                        .Select(c => new CompanyDto(c.Id, c.Name))
                                        .FirstOrDefaultAsync(c => c.Id == companyId);

            if (company == null)
            {
                return NotFound();
            }

            return Ok(company);
        }

        [HttpGet("{companyId}/departments")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetCompanyDepartments(int companyId)
        {
            var companyExists = await _context.Companies.AnyAsync(c => c.Id == companyId);
            if (!companyExists)
            {
                return NotFound("Company not found.");
            }

            var departments = await _context.Departments
                                            .Where(d => d.CompanyId == companyId)
                                            .Select(d => new DepartmentDto(d.Id, d.Name))
                                            .ToListAsync();
            return Ok(departments);
        }

        [HttpGet("{companyId}/departments/{departmentId}/employees")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetDepartmentEmployees(int companyId, int departmentId)
        {
            // Проверка на существованик
            var department = await _context.Departments
                                           .Include(d => d.Employees) // Загружаем сотрудников
                                           .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == departmentId);

            if (department == null)
            {
                // Отдел не найден или не принадлежит компании
                return NotFound("Department not found for the specified company.");
            }

            // Мапирование сотрудников в DTO
            var employees = department.Employees
                                      .Select(e => new EmployeeDto(e.Id, e.FirstName, e.LastName))
                                      .ToList();
            return Ok(employees);
        }
    }
}
