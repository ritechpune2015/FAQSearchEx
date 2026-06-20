using FAQSearchEx.Models;
using FAQSearchEx.Services;
using Microsoft.AspNetCore.Mvc;

namespace FAQSearchEx.Controllers
{
    public class HomeController : Controller
    {
        private readonly FaqSearchService _service;

        public HomeController(
            FaqSearchService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(
                new FaqViewModel());
        }

        [HttpPost]
        public IActionResult Index(
            FaqViewModel model)
        {
            model.Answer =
                _service.Search(
                    model.Question);

            return View(model);
        }

    }
}
