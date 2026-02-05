using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeDirectory.Models
{
    /// <summary>
    /// Represents a department in the organisation.
    /// </summary>
    public class Department
    {
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, ErrorMessage = "Department name cannot exceed 100 characters")]
        [Display(Name = "Department Name")]
        public string DepartmentName { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsActive { get; set; }
    }

    /// <summary>
    /// Contains summary statistics for the employee directory dashboard.
    /// </summary>
    public class EmployeeStatistics
    {
        public int TotalEmployees { get; set; }
        public int ActiveDepartments { get; set; }
        public int NewHires { get; set; }
        public decimal AverageSalary { get; set; }

        public string FormattedAverageSalary => AverageSalary.ToString("C0");
    }
}
