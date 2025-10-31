using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task
{
   
    
        public  class Questions
        {
            public string Text { get; set; }
            public string Degree { get; set; }
            public string Level { get; set; }

            public string Answer { get; set; }

         public virtual  string DisplayAll()
        {
            return $"{Text} + {Degree} + {Level}"; 
        }
        }



}

