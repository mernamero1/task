using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task
{
    internal class TFQuestion : Questions
    {
        public override string DisplayAll()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Question: {Text}");
            sb.AppendLine($"Degree: {Degree}");
            
            sb.AppendLine(new string('-', 40)); 
            return sb.ToString();
        }

    }
}
