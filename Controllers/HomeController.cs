using EmployeeManagement.Models;
using EmployeeManagement.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Hosting.Internal;

namespace EmployeeManagement.Controllers
{

    //[Route("[controller]/[action]")]
    public class HomeController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IWebHostEnvironment hostEnvironment;
        public HomeController(IEmployeeRepository employeeRepository, IWebHostEnvironment hostingEnvironment)
        {
            _employeeRepository = employeeRepository;
            this.hostEnvironment= hostingEnvironment;
        }
        

        //[Route("/")]
        //[Route("~/Home")]

        public ViewResult Index()
        {
            var model = _employeeRepository.GetAllEmployee();
            return View(model);
        }
        //[Route("{id?}")]
        public ViewResult Details(int? id)
        {
            HomeDetailsViewModel homeDetailsViewModel = new HomeDetailsViewModel()
            {
                Employee = _employeeRepository.GetEmployee(id ?? 1),
                PageTitle = "Employee Details"
            };
            return View(homeDetailsViewModel);
        }
        [HttpGet]
        public ViewResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(EmployeeCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Photo != null)
                {
                   String UploadFiles= Path.Combine(hostEnvironment.WebRootPath, "Images");
                }
                    Employee newemp = _employeeRepository.AddEmp(employee);
                
               // return RedirectToAction("Details", new { id = newemp.id });
            }
            return View();
        }

        [HttpDelete]
        public RedirectToActionResult Delete(int id)
        {
            _employeeRepository.DeleteEmp(id);
            return RedirectToAction("Index");
        }
}}



