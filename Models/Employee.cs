using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeDirectory.Models
{
    /// <summary>
    /// Represents an employee in the directory.
    /// Includes data annotations for validation in both MVC and API scenarios.
    /// </summary>
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(100, ErrorMessage = "First name cannot exceed 100 characters")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(100, ErrorMessage = "Last name cannot exceed 100 characters")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Job title is required")]
        [StringLength(150, ErrorMessage = "Job title cannot exceed 150 characters")]
        [Display(Name = "Job Title")]
        public string JobTitle { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        [Display(Name = "Department")]
        public string DepartmentName { get; set; }

        [Required(ErrorMessage = "Hire date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Hire Date")]
        public DateTime HireDate { get; set; }

        [Range(0, 1000000, ErrorMessage = "Salary must be between 0 and 1,000,000")]
        [DataType(DataType.Currency)]
        public decimal? Salary { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        /// <summary>
        /// Gets the employee's full name.
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";

        /// <summary>
        /// Gets the formatted salary for display.
        /// </summary>
        public string FormattedSalary => Salary.HasValue ? Salary.Value.ToString("C0") : "Not specified";

        /// <summary>
        /// Gets the length of employment in years and months.
        /// </summary>
        public string TenureDisplay
        {
            get
            {
                var tenure = DateTime.Now - HireDate;
                var years = (int)(tenure.TotalDays / 365.25);
                var months = (int)((tenure.TotalDays % 365.25) / 30.44);

                if (years > 0)
                    return $"{years} year{(years == 1 ? "" : "s")}, {months} month{(months == 1 ? "" : "s")}";
                else
                    return $"{months} month{(months == 1 ? "" : "s")}";
            }
        }
    }
}
