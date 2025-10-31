
using System.Text;


namespace task
{
    public class choosemany : Questions
    {
        public List<string> choices { get; set; } = new();
        public override string DisplayAll()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Question: {Text}");
            sb.AppendLine($"Degree: {Degree}");
            sb.AppendLine("Choices:");

            

            for (int i = 0; i < choices.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {choices[i]}");
            }
            sb.AppendLine(new string('-', 40));

            return sb.ToString();
        }

    }
}
