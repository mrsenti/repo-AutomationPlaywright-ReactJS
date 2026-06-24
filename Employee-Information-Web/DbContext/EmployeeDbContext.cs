using Employee_Information_Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_Information_Web
{
    public class EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : DbContext(options)
    {
        public virtual DbSet<Employee> Employees { get; set; }
    }
}
