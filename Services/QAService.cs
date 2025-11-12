using Microsoft.EntityFrameworkCore;
using StackOverflowClone.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bash.Data;

namespace StackOverflowClone.Services
{
    public class QAService
    {
        private readonly AppDbContext _context;

        public QAService(AppDbContext context) 
        {
            _context = context;
        }

        public async Task AddQuestionAsync(Question q)
        {
            q.PostedDate = System.DateTime.Now;
            _context.Questions.Add(q);
            await _context.SaveChangesAsync(); 
        }

        public async Task<List<Question>> GetAllQuestionsAsync()
        {
            return await _context.Questions
                                 .Include(q => q.Answers) 
                                 .OrderByDescending(q => q.PostedDate) 
                                 .ToListAsync();
        }

        public async Task<Question> GetQuestionByIdAsync(int id)
        {
            return await _context.Questions
                                 .Include(q => q.Answers) 
                                 .FirstOrDefaultAsync(q => q.Id == id);
        }

        public async Task AddAnswerAsync(int qId, Answer a)
        {
            a.QuestionId = qId;
            a.PostedDate = System.DateTime.Now;
            _context.Answers.Add(a);
            await _context.SaveChangesAsync(); 
        }

        public async Task DeleteQuestionAsync(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question != null)
            {
                _context.Questions.Remove(question);
                await _context.SaveChangesAsync(); 
            }
        }
    }
}