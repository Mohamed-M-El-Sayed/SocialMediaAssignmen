using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SocialMediaDemo.Models;

namespace SocialMediaDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly SocialMediaLinksOptions _options;
        public HomeController(IOptions<SocialMediaLinksOptions> options)
        {
           _options = options.Value;  
        }

        [HttpGet("/")]
        public IActionResult Index()
        {
            ViewBag.SocialMediaAccounts = _options;
            
            return View();
        }
    }
}
