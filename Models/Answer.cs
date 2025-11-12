using System.ComponentModel.DataAnnotations;

namespace StackOverflowClone.Models
{
    public class Answer
    {
        public int Id { get; set; }

        [Required]
        public string Body { get; set; }

        public string PostedBy { get; set; } 

        public DateTime PostedDate { get; set; } 

        public int QuestionId { get; set; } = 0;

        public virtual Question Question { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Answer answer &&
                   Id == answer.Id &&
                   Body == answer.Body &&
                   PostedBy == answer.PostedBy &&
                   PostedDate == answer.PostedDate &&
                   QuestionId == answer.QuestionId &&
                   EqualityComparer<Question>.Default.Equals(Question, answer.Question);
        }
    }
}