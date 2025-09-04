using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using task_mvc.Models;

namespace task_mvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
