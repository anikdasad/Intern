using Microsoft.AspNetCore.Mvc;
using StackOverflowClone.Models;
using StackOverflowClone.Services;
using System.Threading.Tasks;

namespace StackOverflowClone.Controllers
{
    public class AnswersController : Controller
    {
        private readonly QAService _service;

        public AnswersController(QAService service) 
        {
            _service = service;
        }

        [HttpGet] 
        public IActionResult Create(int qId)
        {
            ViewBag.QuestionId = qId;
            return View();
        }

        [HttpPost] 
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> Create(int qId, [Bind("Body,PostedBy")] Answer answer)
        {
            if (ModelState.IsValid) 
            {
                await _service.AddAnswerAsync(qId, answer);
                return RedirectToAction("Details", "Questions", new { id = qId });
            }
            ViewBag.QuestionId = qId;
            return View(answer);
        }
    }
}