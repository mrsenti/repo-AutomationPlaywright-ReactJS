using Employee_Information_Web.Models;
using Employee_Information_Web.Repository;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Employee_Information_Web.Helper
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly EmployeeDbContext _db;
        public EmployeeRepo(EmployeeDbContext db)
        {
            _db = db;
        }
        public async Task<Employee?> AddNewEmployee(Employee emp)
        {

            await _db.Employees.AddAsync(emp);
            await _db.SaveChangesAsync();

            return emp;
        }

        public async Task<Employee?> DeleteEmployeeByEmpNoAsync(string empNo)
        {
            var employee = await _db.Employees.FirstOrDefaultAsync(e => e.EmpNo == empNo);

            if (employee == null)
            {
                return null;
            }

            _db.Employees.Remove(employee);
            await _db.SaveChangesAsync();

            return employee;
        }

        public async Task<Employee?> GetEmployeeByEmpNoAsync(string empNo)
        {
            var employee = await _db.Employees.FirstOrDefaultAsync(e => e.EmpNo == empNo);

            if (employee == null)
            {
                return null;
            }

            return employee;
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _db.Employees.FindAsync(id);

            if (employee == null)
            {
                return null;
            }

            return employee;
        }

        public async Task<List<Employee>?> GetEmployeesAsync()
        {
            var employees = await _db.Employees.ToListAsync();

            if (employees == null)
            {
                return null;
            }

            return employees; 
        }


        public async Task<Employee?> UpdateEmployee(Employee emp)
        {
            var _employee = await _db.Employees.FindAsync(emp.Id);

            if (_employee != null)
            {
                _db.Entry(_employee).State = EntityState.Detached;
            }

            _db.Employees.Update(emp);

            await _db.SaveChangesAsync();

            return emp;
        }
    }
}
