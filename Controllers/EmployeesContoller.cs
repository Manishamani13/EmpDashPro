using EmpDashPro.Models;
using EmpDashPro.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;

namespace EmpDashPro.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EmployeesController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Employees/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee, IFormFile? ImageFile)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            // Handle image upload
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                employee.ImagePath = "/uploads/" + fileName;
            }
            else
            {
                // Use gender-based default avatar
                if (!string.IsNullOrWhiteSpace(employee.Gender))
                {
                    var gender = employee.Gender.ToLowerInvariant();
                    if (gender == "female")
                    {
                        employee.ImagePath = "/uploads/female_avatar.png";
                    }
                    else if (gender == "male")
                    {
                        employee.ImagePath = "/uploads/male_avatar.png";
                    }
                    else
                    {
                        employee.ImagePath = "/uploads/default_avatar.png"; // optional: for 'Other'
                    }
                }
                else
                {
                    employee.ImagePath = "/uploads/default_avatar.png"; // fallback if gender is null
                }
            }

            employee.CreatedOn = DateTime.Now;

            _context.Employees.Add(employee);
            _context.SaveChanges();

            return RedirectToAction("Details", new { id = employee.EmpId });
        }

        // GET: Employees/Details/5
        public IActionResult Details(int id)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.EmpId == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // GET: Employees/Dashboard
        public IActionResult Dashboard()
        {
            var employee = _context.Employees
                .OrderByDescending(e => e.EmpId)
                .FirstOrDefault();
            return View(employee);
        }

        // GET: Employees
        public IActionResult Index()
        {
            var employees = _context.Employees
                .OrderByDescending(e => e.EmpId)
                .ToList();
            return View(employees);
        }
    }
}