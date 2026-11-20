using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace RaceDayMVC.Controllers
{
    public class OrganiserController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OrganiserController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Organiser") return RedirectToAction("Login", "Account");

            return View();
        }

        public async Task<IActionResult> Events()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Organiser") return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("RaceDayApi");
            var response = await client.GetAsync("api/events");

            if (response.IsSuccessStatusCode)
            {
                var events = await response.Content.ReadFromJsonAsync<List<EventDto>>();
                return View(events);
            }
            return View(new List<EventDto>());
        }

        [HttpGet]
        public IActionResult CreateEvent()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Organiser") return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent(EventDto newEvent, IFormFile bannerImage)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Organiser") return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("RaceDayApi");

            // NOTE: Your Part 2 API does not handle images yet. This sends the event data.
            // To pass the image, you will need to update Part 2. 
            var response = await client.PostAsJsonAsync("api/events", newEvent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Events");
            }

            ViewBag.Error = "Failed to create event. Check API connection."; 
            return View(newEvent);
            // Handles organizer actions
        }
    }

    public class EventDto
    {
        public int EventID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public double Distance { get; set; }
        public string EventType { get; set; } = string.Empty;
    }
}