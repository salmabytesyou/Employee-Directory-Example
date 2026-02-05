using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;
using EmployeeDirectory.Data;
using EmployeeDirectory.Models;

namespace EmployeeDirectory.Controllers.Api
{
    /// <summary>
    /// REST API Controller for employee operations.
    /// Demonstrates RESTful API design with proper HTTP methods,
    /// status codes, and consistent response formatting.
    /// 
    /// API Endpoints:
    /// GET    /api/employees          - Get all employees
    /// GET    /api/employees/{id}     - Get employee by ID
    /// GET    /api/employees/search   - Search employees
    /// POST   /api/employees          - Create new employee
    /// PUT    /api/employees/{id}     - Update employee
    /// DELETE /api/employees/{id}     - Delete employee
    /// GET    /api/employees/stats    - Get statistics
    /// </summary>
    [RoutePrefix("api/employees")]
    public class EmployeesApiController : ApiController
    {
        private readonly EmployeeRepository _repository;

        public EmployeesApiController()
        {
            _repository = new EmployeeRepository();
        }

        /// <summary>
        /// GET /api/employees
        /// Retrieves all active employees.
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var employees = _repository.GetAllEmployees();
                return Ok(ApiResponse<IEnumerable<Employee>>.SuccessResponse(
                    employees, 
                    employees.Count, 
                    "Employees retrieved successfully"));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// GET /api/employees/{id}
        /// Retrieves a single employee by ID.
        /// </summary>
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var employee = _repository.GetEmployeeById(id);
                
                if (employee == null)
                {
                    return Content(HttpStatusCode.NotFound, 
                        ApiResponse<Employee>.ErrorResponse($"Employee with ID {id} not found"));
                }

                return Ok(ApiResponse<Employee>.SuccessResponse(
                    employee, 
                    "Employee retrieved successfully"));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// GET /api/employees/search?term={term}&departmentId={id}
        /// Searches employees by name, email, job title, or department.
        /// </summary>
        [HttpGet]
        [Route("search")]
        public IHttpActionResult Search(string term = null, int? departmentId = null)
        {
            try
            {
                var employees = _repository.SearchEmployees(term, departmentId);
                return Ok(ApiResponse<IEnumerable<Employee>>.SuccessResponse(
                    employees, 
                    employees.Count, 
                    $"Found {employees.Count} matching employees"));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// POST /api/employees
        /// Creates a new employee.
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult Create([FromBody] Employee employee)
        {
            try
            {
                // Validate model
                if (employee == null)
                {
                    return BadRequest("Employee data is required");
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return Content(HttpStatusCode.BadRequest, 
                        ApiResponse<Employee>.ErrorResponse("Validation failed", errors));
                }

                // Create employee
                var newId = _repository.AddEmployee(employee);
                var createdEmployee = _repository.GetEmployeeById(newId);

                return Content(HttpStatusCode.Created, 
                    ApiResponse<Employee>.SuccessResponse(
                        createdEmployee, 
                        $"Employee '{createdEmployee.FullName}' created successfully"));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// PUT /api/employees/{id}
        /// Updates an existing employee.
        /// </summary>
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] Employee employee)
        {
            try
            {
                // Validate model
                if (employee == null)
                {
                    return BadRequest("Employee data is required");
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return Content(HttpStatusCode.BadRequest, 
                        ApiResponse<Employee>.ErrorResponse("Validation failed", errors));
                }

                // Check if employee exists
                var existing = _repository.GetEmployeeById(id);
                if (existing == null)
                {
                    return Content(HttpStatusCode.NotFound, 
                        ApiResponse<Employee>.ErrorResponse($"Employee with ID {id} not found"));
                }

                // Update employee
                employee.EmployeeId = id;
                _repository.UpdateEmployee(employee);
                var updatedEmployee = _repository.GetEmployeeById(id);

                return Ok(ApiResponse<Employee>.SuccessResponse(
                    updatedEmployee, 
                    $"Employee '{updatedEmployee.FullName}' updated successfully"));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// DELETE /api/employees/{id}
        /// Soft deletes an employee.
        /// </summary>
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                // Check if employee exists
                var existing = _repository.GetEmployeeById(id);
                if (existing == null)
                {
                    return Content(HttpStatusCode.NotFound, 
                        ApiResponse.ErrorResponse($"Employee with ID {id} not found"));
                }

                _repository.DeleteEmployee(id);

                return Ok(ApiResponse.SuccessResponse(
                    $"Employee '{existing.FullName}' deleted successfully"));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// GET /api/employees/stats
        /// Retrieves employee statistics.
        /// </summary>
        [HttpGet]
        [Route("stats")]
        public IHttpActionResult GetStatistics()
        {
            try
            {
                var stats = _repository.GetStatistics();
                return Ok(ApiResponse<EmployeeStatistics>.SuccessResponse(
                    stats, 
                    "Statistics retrieved successfully"));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
