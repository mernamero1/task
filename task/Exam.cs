using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task
{
    public class Exam
    {
        public List<Questions> questions { get; set; } = new();
        public DateTime date { get; set; } = DateTime.UtcNow;
        public int minutes { get; set; } = 100 ; 

        public string Display()
        {
            return $"Number of Questions  {questions.Count} , Time of Exam {minutes}, Date Time {date}";
        }

        public string DisplayQuestion()
        {
            StringBuilder sb = new StringBuilder();

            foreach (var q in questions)
            {
                sb.AppendLine(q.DisplayAll());

            }

            return sb.ToString();
        }
    }
}
