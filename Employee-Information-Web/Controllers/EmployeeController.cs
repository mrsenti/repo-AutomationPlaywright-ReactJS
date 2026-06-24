using Employee_Information_Web.Helper;
using Employee_Information_Web.Models;
using Employee_Information_Web.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Information_Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepo _IemployeeRepo;
        public EmployeeController(IEmployeeRepo IemployeeRepo)
        {
            _IemployeeRepo = IemployeeRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _IemployeeRepo.GetEmployeesAsync();

            //if (employees == null || employees.Count <= 0)
            //{
            //    return NotFound();
            //}

            return Ok(employees); 
        }

        [HttpGet("Edit/{empNo}")]
        public async Task<IActionResult> GetEmployee(string empNo)
        {
            var employee = await _IemployeeRepo.GetEmployeeByEmpNoAsync(empNo);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }


        //[HttpGet("Edit/{Id}")]
        //public async Task<IActionResult> GetAllEmployeeById(int Id)
        //{
        //    var employees = await _IemployeeRepo.GetEmployeeByIdAsync(Id);

        //    if (employees == null || employees.Id != Id)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(employees);
        //}

        //[HttpGet("Edit/{Id}")]
        //public async Task<IActionResult> GetEmployee(int Id)
        //{
        //    var employee = await _IemployeeRepo.GetEmployeeByIdAsync(Id);

        //    if (employee == null) return NotFound();

        //    return Ok(employee);
        //}


        [HttpPost]
        public async Task<IActionResult> NewEmployee([FromBody] Employee emp)
        {
            //try
            //{

            //}
            //catch (Exception ex)
            //{
            //    return BadRequest(ex.Message);
            //}

            //var employee = await _IemployeeRepo.AddNewEmployee(emp);

            //if (employee != null)
            //{
            //    return BadRequest("Employee No is Already Exist");
            //}

            //return Ok(employee);

            var existing = await _IemployeeRepo.GetEmployeeByEmpNoAsync(emp.EmpNo);
            if (existing != null)
            {
                return BadRequest("Employee No already exists");
            }

            var employee = await _IemployeeRepo.AddNewEmployee(emp);
            return CreatedAtAction(nameof(GetEmployee), new { empNo = employee.EmpNo }, employee);

        }

        //[HttpPut("Edit/{empNo}")]
        //public async Task<IActionResult> UpdateEmployee(string empNo, [FromBody] Employee emp)
        //{
        //    try
        //    {
        //        if (empNo != emp.EmpNo)
        //        {
        //            return BadRequest("Emp No mismatch");
        //        }

        //        var employee = await _IemployeeRepo.UpdateEmployee(emp);

        //        if (employee == null)
        //        {
        //            return NotFound();
        //        }

        //        return Ok(employee);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

        [HttpPut("Edit/{empNo}")]
        public async Task<IActionResult> UpdateEmployee(string empNo, [FromBody] Employee emp)
        {
            if (emp == null)
            {
                return BadRequest("Employee data is required");
            }

            // Normalize comparison to avoid subtle mismatches (e.g., case sensitivity, whitespace)
            if (!string.Equals(empNo?.Trim(), emp.EmpNo?.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Emp No mismatch between route and body");
            }

            try
            {
                var employee = await _IemployeeRepo.UpdateEmployee(emp);

                if (employee == null)
                {
                    return NotFound("Employee not found");
                }

                return Ok(employee);
            }
            catch (Exception ex)
            {
                // Log exception here if you have logging configured
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating employee: {ex.Message}");
            }
        }


        [HttpDelete("{empNo}")]
        public async Task<IActionResult> RemoveEmployee(string empNo)
        {
            var employee = await _IemployeeRepo.DeleteEmployeeByEmpNoAsync(empNo);

            if (employee == null)
            {
                return NotFound(); // 404 if employee not found
            }

            return Ok(employee); // 200 if deletion succeeded
        }

    }
}
