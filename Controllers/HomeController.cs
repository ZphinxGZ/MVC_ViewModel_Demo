using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
// Models
using MvcViewModelDemo.Models;
// ViewModels
using MvcViewModelDemo.ViewModels;

namespace MvcViewModelDemo.Controllers;

public class HomeController : Controller
{
    //ส่งข้อมูลแบบเป็น List
    public static List<SimpleFormViewModel> dataList = new List<SimpleFormViewModel>();
    public IActionResult Index()
    {
        var vm = new UserViewModel
        {
            Name = "Au",
            Age = 23
        };

        return View(vm);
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

    public IActionResult SimpleForm()
    {
        return View(dataList);
    }
    [HttpPost]
    public IActionResult SimpleForm(SimpleFormViewModel vm)
    {
        // ViewBag.Name = vm.Name;
        // ViewBag.Age = vm.Age;

        // return View(vm);

        //ส่งข้อมูลไปหน้าเดียวกัน (แบบเป็น List)
        // dataList.Add(vm);
        // return View(dataList);
        
        //ส่งข้อมูลไปหน้าใหม่แต่ controller เดิม (แบบเป็น List)
        // dataList.Add(vm);
        // return RedirectToAction("ResultTable");
        
        //ส่งข้อมูลไปหน้าใหม่และ controller ใหม่ (แบบเป็น List)
        dataList.Add(vm);
        return RedirectToAction(
            "ShowAll",
            "Other"
        );
    }
    public IActionResult ResultTable()
    {
        return View(dataList);
    }
}
