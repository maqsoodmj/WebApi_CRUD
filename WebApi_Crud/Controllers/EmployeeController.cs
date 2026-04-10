using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi_CRUD.Data;
using WebApi_CRUD.Model;
using WebApi_CRUD.Model.Entities;

namespace WebApi_CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDBContext dBContext;

        public EmployeeController(ApplicationDBContext dBContext)
        {
            this.dBContext = dBContext;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var allEmployee = dBContext.Employees.ToList();
            return Ok(allEmployee);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEmployeeByID(Guid id)
        {
            var emp = dBContext.Employees.Find(id);
            if(emp is null)
            {
                return NotFound();
            }
            return Ok(emp);
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto)
        {
            var EmployeeEntity = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary
            };
            dBContext.Employees.Add(EmployeeEntity);
            dBContext.SaveChanges();
            return Ok(EmployeeEntity);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult updateEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
        {
            var EmployeeEntity = dBContext.Employees.Find(id);
            if(EmployeeEntity is null)
            {
                return NotFound();
            }

            EmployeeEntity.Name = updateEmployeeDto.Name;
            EmployeeEntity.Email = updateEmployeeDto.Email;
            EmployeeEntity.Phone = updateEmployeeDto.Phone;
            EmployeeEntity.Salary = updateEmployeeDto.Salary;

            dBContext.SaveChanges();
            return Ok(EmployeeEntity);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteEmployee(Guid id)
        {
            var Emp = dBContext.Employees.Find(id);
            if(Emp is null)
            {
                return NotFound();
            }
            dBContext.Employees.Remove(Emp);
            dBContext.SaveChanges();
            return Ok(Emp);
        }
    }
}
