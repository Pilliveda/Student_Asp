using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVCDemo1.Models;

namespace MVCDemo1.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;


    public IActionResult Details(int ID)
    {
        StudentsBusinessLayer sc = new StudentsBusinessLayer();


        Student s1 = sc.GetID(ID);
        return View(s1);
}




    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
