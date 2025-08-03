using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace MvcMovies.Controllers
{
    public class HelloWorldController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "HelloWorld - Index";
            //return "Welcome to default action method of Hello World Controller Class";
           return View();
        }

        public IActionResult Welcome(string name , int count = 1) 
        {
            //return HtmlEncoder.Default.Encode($" Welcome  {name} , ID = {count} ");
            ViewData["name"] = name;
            ViewData["count"] = count;
            return View();
            //return "Welcome to HelloWorld Controller Class";
        }
    }
}
