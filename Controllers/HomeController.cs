using DoAnChuyenNganh.ASP.net.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DoAnChuyenNganh.ASP.net.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Thêm Action cho trang Giới thiệu
        public IActionResult About()
        {
            return View();
        }

        // Thêm Action cho trang Liên hệ
        public IActionResult Contact()
        {
            return View();
        }

        // Action mặc định của project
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
}