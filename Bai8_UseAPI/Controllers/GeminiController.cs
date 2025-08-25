using Bai8_UseAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bai8_UseAPI.Controllers
{
    public class GeminiController : Controller
    {
        private readonly GeminiService _geminiService;

        public GeminiController(GeminiService geminiService)
        {
            _geminiService = geminiService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ask(string prompt)
        {
            var result = await _geminiService.GenerateTextAsync(prompt);
            ViewBag.Response = result;
            return View("Index");
        }
    }
}

