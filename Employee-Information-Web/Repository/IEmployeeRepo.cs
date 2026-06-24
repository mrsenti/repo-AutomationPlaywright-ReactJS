using Employee_Information_Web.Models;

namespace Employee_Information_Web.Repository
{
    public interface IEmployeeRepo
    {
        Task<List<Employee>?> GetEmployeesAsync();

        Task<Employee?> GetEmployeeByIdAsync(int id);

        Task<Employee?> GetEmployeeByEmpNoAsync(string empNo);

        Task<Employee?> AddNewEmployee(Employee emp);

        Task<Employee?> UpdateEmployee(Employee emp);

        Task<Employee?> DeleteEmployeeByEmpNoAsync(string empNo);
    }
}
