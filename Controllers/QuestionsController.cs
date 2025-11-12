using Microsoft.AspNetCore.Mvc;
using StackOverflowClone.Models;
using StackOverflowClone.Services;
using System.Threading.Tasks;

namespace Bash.Controllers
{
    public class QuestionsController : Controller
    {
        private readonly QAService _service;

        public QuestionsController(QAService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var questions = await _service.GetAllQuestionsAsync();
            return View(questions);
        }

        public async Task<IActionResult> Details(int id)
        {
            var question = await _service.GetQuestionByIdAsync(id);
            if (question == null)
            {
                return NotFound();
            }
            return View(question);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Body,PostedBy")] Question question)
        {
            if (ModelState.IsValid)
            {
                await _service.AddQuestionAsync(question);
                return RedirectToAction(nameof(Index)); 
            }
            return View(question);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteQuestionAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}