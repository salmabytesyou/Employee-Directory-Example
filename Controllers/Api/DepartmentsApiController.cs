using System;
using System.Collections.Generic;
using System.Web.Http;
using EmployeeDirectory.Data;
using EmployeeDirectory.Models;

namespace EmployeeDirectory.Controllers.Api
{
    /// <summary>
    /// REST API Controller for department operations.
    /// 
    /// API Endpoints:
    /// GET /api/departments - Get all departments
    /// </summary>
    [RoutePrefix("api/departments")]
    public class DepartmentsApiController : ApiController
    {
        private readonly EmployeeRepository _repository;

        public DepartmentsApiController()
        {
            _repository = new EmployeeRepository();
        }

        /// <summary>
        /// GET /api/departments
        /// Retrieves all active departments.
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var departments = _repository.GetAllDepartments();
                return Ok(ApiResponse<IEnumerable<Department>>.SuccessResponse(
                    departments,
                    departments.Count,
                    "Departments retrieved successfully"));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
