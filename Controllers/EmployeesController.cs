using System;
using System.Linq;
using System.Web.Mvc;
using EmployeeDirectory.Data;
using EmployeeDirectory.Models;

namespace EmployeeDirectory.Controllers
{
    /// <summary>
    /// MVC Controller for employee management web pages.
    /// Provides full CRUD functionality through traditional web forms.
    /// </summary>
    public class EmployeesController : Controller
    {
        private readonly EmployeeRepository _repository;

        public EmployeesController()
        {
            _repository = new EmployeeRepository();
        }

        /// <summary>
        /// GET: Employees - List all employees with optional filtering.
        /// </summary>
        public ActionResult Index(string search, int? departmentId)
        {
            try
            {
                var employees = _repository.SearchEmployees(search, departmentId);
                var departments = _repository.GetAllDepartments();

                ViewBag.Departments = new SelectList(departments, "DepartmentId", "DepartmentName");
                ViewBag.SearchTerm = search;
                ViewBag.SelectedDepartment = departmentId;

                return View(employees);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading employees: {ex.Message}";
                return View(Enumerable.Empty<Employee>());
            }
        }

        /// <summary>
        /// GET: Employees/Details/5 - View employee details.
        /// </summary>
        public ActionResult Details(int id)
        {
            try
            {
                var employee = _repository.GetEmployeeById(id);
                if (employee == null)
                {
                    return HttpNotFound();
                }

                return View(employee);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading employee: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// GET: Employees/Create - Show create employee form.
        /// </summary>
        public ActionResult Create()
        {
            try
            {
                var departments = _repository.GetAllDepartments();
                ViewBag.Departments = new SelectList(departments, "DepartmentId", "DepartmentName");

                var employee = new Employee
                {
                    HireDate = DateTime.Today
                };

                return View(employee);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading form: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// POST: Employees/Create - Save new employee.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Employee employee)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _repository.AddEmployee(employee);
                    TempData["Success"] = $"Employee '{employee.FullName}' created successfully.";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error creating employee: {ex.Message}");
            }

            var departments = _repository.GetAllDepartments();
            ViewBag.Departments = new SelectList(departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        /// <summary>
        /// GET: Employees/Edit/5 - Show edit employee form.
        /// </summary>
        public ActionResult Edit(int id)
        {
            try
            {
                var employee = _repository.GetEmployeeById(id);
                if (employee == null)
                {
                    return HttpNotFound();
                }

                var departments = _repository.GetAllDepartments();
                ViewBag.Departments = new SelectList(departments, "DepartmentId", "DepartmentName", employee.DepartmentId);

                return View(employee);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading employee: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// POST: Employees/Edit/5 - Update employee.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Employee employee)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _repository.UpdateEmployee(employee);
                    TempData["Success"] = $"Employee '{employee.FullName}' updated successfully.";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating employee: {ex.Message}");
            }

            var departments = _repository.GetAllDepartments();
            ViewBag.Departments = new SelectList(departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        /// <summary>
        /// GET: Employees/Delete/5 - Show delete confirmation.
        /// </summary>
        public ActionResult Delete(int id)
        {
            try
            {
                var employee = _repository.GetEmployeeById(id);
                if (employee == null)
                {
                    return HttpNotFound();
                }

                return View(employee);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading employee: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// POST: Employees/Delete/5 - Confirm deletion.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var employee = _repository.GetEmployeeById(id);
                _repository.DeleteEmployee(id);
                TempData["Success"] = $"Employee '{employee?.FullName}' deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting employee: {ex.Message}";
            }

            return RedirectToAction("Index");
        }
    }
}
