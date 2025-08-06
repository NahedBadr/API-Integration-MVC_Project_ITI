using System.Net.Http.Json;
using ConsumerMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConsumerMVC.Controllers
{
    public class EmployeeController : Controller
    {
        HttpClient client;
        public EmployeeController(HttpClient client)
        {
            this.client = client;
        }
        public async Task<IActionResult> Index()
        {
            List<Emp> emps=await client.GetFromJsonAsync<List<Emp>>("http://localhost:5116/api/Employee/GetAll");
            return View(emps);
        }

        public async Task<IActionResult> Details(int id)
        {
            Emp res=await client.GetFromJsonAsync<Emp>($"http://localhost:5116/api/Employee/GetById?id={id}");
           
            return View(res);
        }

        public async Task<IActionResult> Add(Emp employee)
        {
            Emp emp=await client.GetFromJsonAsync<Emp>("http://localhost:5116/api/Employee/Add");
            return View();
        }

    }
}
