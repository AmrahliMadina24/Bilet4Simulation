using Bilet4Madina.Contexts;
using Bilet4Madina.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Bilet4Madina.Areas.Admin.Controllers
{
    [Area("Admin")]



    public class EmployeeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.Select(employee => new EmployeeGetVM()
            {
                Id = employee.Id,
                FullName = employee.FullName,
                ImagePath = employee.ImagePath,
                TeamName = employee.Team.Name
            }).ToListAsync();
            return View(employees);
        }

        public async Task<IActionResult> Create()
        {
            var teams = await _context.Teams.ToListAsync();
            ViewBag.Teams = teams;
            return View();
        }
       

    }
}
