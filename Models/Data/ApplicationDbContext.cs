using EmpDashPro.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace EmpDashPro.Models.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
    }
}