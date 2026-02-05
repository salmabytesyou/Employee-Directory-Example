using System.Web.Mvc;
using EmployeeDirectory.Data;

namespace EmployeeDirectory.Controllers
{
    /// <summary>
    /// Controller for the home/dashboard page.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly EmployeeRepository _repository;

        public HomeController()
        {
            _repository = new EmployeeRepository();
        }

        /// <summary>
        /// Displays the main dashboard with employee statistics.
        /// </summary>
        public ActionResult Index()
        {
            try
            {
                var statistics = _repository.GetStatistics();
                var recentEmployees = _repository.GetAllEmployees();

                ViewBag.Statistics = statistics;
                ViewBag.RecentEmployees = recentEmployees;

                return View();
            }
            catch (System.Exception ex)
            {
                ViewBag.Error = $"Unable to connect to database: {ex.Message}";
                return View();
            }
        }

        /// <summary>
        /// Displays the API documentation page.
        /// </summary>
        public ActionResult ApiDocs()
        {
            return View();
        }
    }
}
