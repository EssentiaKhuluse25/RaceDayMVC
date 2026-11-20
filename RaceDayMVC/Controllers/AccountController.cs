using Microsoft.AspNetCore.Mvc;
using RaceDayMVC.Models;
using System.Net.Http.Json;

namespace RaceDayMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory; 
        }

        [HttpGet] 
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var client = _httpClientFactory.CreateClient("RaceDayApi");

            var response = await client.PostAsJsonAsync("api/auth/login", new { Email = model.Email, Password = model.Password });

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

                HttpContext.Session.SetString("UserRole", result.role);
                HttpContext.Session.SetString("UserEmail", model.Email);

                if (result.role == "Organiser") return RedirectToAction("Dashboard", "Organiser");
                if (result.role == "Participant") return RedirectToAction("Index", "Participant");
            }

            ViewBag.Error = "Invalid login attempt.";
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }

    public class LoginResponse
    {
        public string message { get; set; }
        public string role { get; set; }
    }
}