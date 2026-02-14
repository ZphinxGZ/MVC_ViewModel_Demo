using Microsoft.AspNetCore.Mvc;
using MvcViewModelDemo.ViewModels;

namespace MvcViewModelDemo.Controllers;
public class OtherController : Controller
{
    [HttpPost]
    public IActionResult Receive(SimpleFormViewModel vm)
    {
        return View(vm);
    }
    public IActionResult ShowAll()
    {
        return View(HomeController.dataList);
    }
}