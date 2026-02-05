using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using EmployeeDirectory.Models;

namespace EmployeeDirectory.Data
{
    /// <summary>
    /// Repository class for employee and department data access.
    /// Demonstrates proper use of ADO.NET with stored procedures
    /// and parameterised queries for security.
    /// </summary>
    public class EmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["EmployeeDirectoryDB"]?.ConnectionString
                ?? throw new InvalidOperationException("Connection string 'EmployeeDirectoryDB' not found.");
        }

        #region Employee Operations

        /// <summary>
        /// Retrieves all active employees.
        /// </summary>
        public List<Employee> GetAllEmployees()
        {
            var employees = new List<Employee>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_GetAllEmployees", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(MapEmployeeFromReader(reader));
                    }
                }
            }

            return employees;
        }

        /// <summary>
        /// Retrieves a single employee by ID.
        /// </summary>
        public Employee GetEmployeeById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_GetEmployeeById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmployeeId", id);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapEmployeeFromReader(reader);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Searches employees by name, email, job title, or department.
        /// </summary>
        public List<Employee> SearchEmployees(string searchTerm = null, int? departmentId = null)
        {
            var employees = new List<Employee>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_SearchEmployees", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SearchTerm",
                    string.IsNullOrWhiteSpace(searchTerm) ? (object)DBNull.Value : searchTerm);
                command.Parameters.AddWithValue("@DepartmentId",
                    departmentId.HasValue ? (object)departmentId.Value : DBNull.Value);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(MapEmployeeFromReader(reader));
                    }
                }
            }

            return employees;
        }

        /// <summary>
        /// Adds a new employee to the database.
        /// </summary>
        public int AddEmployee(Employee employee)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_AddEmployee", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                command.Parameters.AddWithValue("@LastName", employee.LastName);
                command.Parameters.AddWithValue("@Email", employee.Email);
                command.Parameters.AddWithValue("@Phone",
                    string.IsNullOrWhiteSpace(employee.Phone) ? (object)DBNull.Value : employee.Phone);
                command.Parameters.AddWithValue("@JobTitle", employee.JobTitle);
                command.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
                command.Parameters.AddWithValue("@HireDate", employee.HireDate);
                command.Parameters.AddWithValue("@Salary",
                    employee.Salary.HasValue ? (object)employee.Salary.Value : DBNull.Value);

                connection.Open();
                var result = command.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }

        /// <summary>
        /// Updates an existing employee.
        /// </summary>
        public void UpdateEmployee(Employee employee)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_UpdateEmployee", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
                command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                command.Parameters.AddWithValue("@LastName", employee.LastName);
                command.Parameters.AddWithValue("@Email", employee.Email);
                command.Parameters.AddWithValue("@Phone",
                    string.IsNullOrWhiteSpace(employee.Phone) ? (object)DBNull.Value : employee.Phone);
                command.Parameters.AddWithValue("@JobTitle", employee.JobTitle);
                command.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
                command.Parameters.AddWithValue("@HireDate", employee.HireDate);
                command.Parameters.AddWithValue("@Salary",
                    employee.Salary.HasValue ? (object)employee.Salary.Value : DBNull.Value);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Soft deletes an employee.
        /// </summary>
        public void DeleteEmployee(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_DeleteEmployee", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmployeeId", id);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Maps a data reader row to an Employee object.
        /// </summary>
        private Employee MapEmployeeFromReader(SqlDataReader reader)
        {
            return new Employee
            {
                EmployeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Phone = reader.IsDBNull(reader.GetOrdinal("Phone"))
                    ? null : reader.GetString(reader.GetOrdinal("Phone")),
                JobTitle = reader.GetString(reader.GetOrdinal("JobTitle")),
                DepartmentId = reader.IsDBNull(reader.GetOrdinal("DepartmentId"))
                    ? 0 : reader.GetInt32(reader.GetOrdinal("DepartmentId")),
                DepartmentName = reader.IsDBNull(reader.GetOrdinal("DepartmentName"))
                    ? "Unassigned" : reader.GetString(reader.GetOrdinal("DepartmentName")),
                HireDate = reader.GetDateTime(reader.GetOrdinal("HireDate")),
                Salary = reader.IsDBNull(reader.GetOrdinal("Salary"))
                    ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("Salary")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                ModifiedDate = reader.GetDateTime(reader.GetOrdinal("ModifiedDate"))
            };
        }

        #endregion

        #region Department Operations

        /// <summary>
        /// Retrieves all active departments.
        /// </summary>
        public List<Department> GetAllDepartments()
        {
            var departments = new List<Department>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_GetAllDepartments", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        departments.Add(new Department
                        {
                            DepartmentId = reader.GetInt32(reader.GetOrdinal("DepartmentId")),
                            DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName")),
                            Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                                ? null : reader.GetString(reader.GetOrdinal("Description")),
                            CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                        });
                    }
                }
            }

            return departments;
        }

        #endregion

        #region Statistics

        /// <summary>
        /// Retrieves employee statistics for the dashboard.
        /// </summary>
        public EmployeeStatistics GetStatistics()
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_GetEmployeeStatistics", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new EmployeeStatistics
                        {
                            TotalEmployees = reader.GetInt32(reader.GetOrdinal("TotalEmployees")),
                            ActiveDepartments = reader.GetInt32(reader.GetOrdinal("ActiveDepartments")),
                            NewHires = reader.GetInt32(reader.GetOrdinal("NewHires")),
                            AverageSalary = reader.IsDBNull(reader.GetOrdinal("AverageSalary"))
                                ? 0 : reader.GetDecimal(reader.GetOrdinal("AverageSalary"))
                        };
                    }
                }
            }

            return new EmployeeStatistics();
        }

        #endregion
    }
}
