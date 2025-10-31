namespace task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Exam exam = new Exam();

            //Console.WriteLine("Enter 1. DR or 2. Student");
            //int d = Convert.ToInt32(Console.ReadLine());
            //switch (d)
            //{
                //case 1:
                    Console.WriteLine("How many question you want ? ");
                    int num = Convert.ToInt32(Console.ReadLine());
                    do
                    {
                        Console.WriteLine("Type of question you want ?");
                        Console.WriteLine("1. true or false");
                        Console.WriteLine("2. Choose one question ");
                        Console.WriteLine("3. MultiChoices question");
                        Console.WriteLine("choose between numbers (1-2-3)");

                        int choice = Convert.ToInt32(Console.ReadLine());
                        switch (choice)
                        {
                            case 1:
                                Console.WriteLine("Enter the question : ");
                                string q = Console.ReadLine();
                                Console.WriteLine("Enter Question level");
                                string level = Console.ReadLine();

                                Console.WriteLine("Question degree ?");
                                string degree = Console.ReadLine();
                                Console.WriteLine("Answer? (True / False )");
                                string answer = Console.ReadLine();
                                TFQuestion question = new() { Text = q, Answer = answer, Degree = degree, Level = level };
                                exam.questions.Add(question);
                                num--;
                                break;
                            case 2:
                                List<string> list = new List<string>();
                                Console.WriteLine("Enter the question : ");
                                string qu = Console.ReadLine();
                                Console.WriteLine("Question degree ?");
                                string degr = Console.ReadLine();
                                Console.WriteLine("Enter Question level");
                                string l = Console.ReadLine();
                                Console.WriteLine("Enter choice 1 ");
                                string c = Console.ReadLine();
                                list.Add(c);
                                Console.WriteLine("Enter choice 2 ");
                                string c2 = Console.ReadLine();
                                list.Add(c2);
                                Console.WriteLine("Enter choice 3 ");
                                string c3 = Console.ReadLine();
                                list.Add(c3);
                                Console.WriteLine("Enter choice 4 ");
                                string c4 = Console.ReadLine();
                                list.Add(c4);
                                Console.WriteLine("Answer? ");
                                string ans = Console.ReadLine();
                                Chooseone questions = new() { Text = qu, Answer = ans, Degree = degr, Level = l, choices = list };
                                exam.questions.Add(questions);
                                num--;
                                break;
                            case 3:
                                List<string> lists = new List<string>();
                                Console.WriteLine("Enter the question : ");
                                string que = Console.ReadLine();
                                Console.WriteLine("Question degree ?");
                                string deg = Console.ReadLine();
                                Console.WriteLine("Enter Question level");
                                string lev = Console.ReadLine();
                                Console.WriteLine("Enter choice 1 ");
                                string ch1 = Console.ReadLine();
                                lists.Add(ch1);
                                Console.WriteLine("Enter choice 2 ");
                                string ch2 = Console.ReadLine();
                                lists.Add(ch2);
                                Console.WriteLine("Enter choice 3 ");
                                string ch3 = Console.ReadLine();
                                lists.Add(ch3);
                                Console.WriteLine("Enter choice 4 ");
                                string ch4 = Console.ReadLine();
                                lists.Add(ch4);
                                Console.WriteLine("Answer? ");
                                string an = Console.ReadLine();
                                choosemany quest = new() { Text = que, Answer = an, Degree = deg, Level = lev, choices = lists };
                                exam.questions.Add(quest);
                                num--;
                                break;


                        }

                    } while (num > 0);
                    Console.WriteLine("=====================Exam====================================");
                    Console.WriteLine(exam.Display());
                    Console.WriteLine(exam.DisplayQuestion());
                    

                
                    

                    

            
            Console.WriteLine("Student Mode");
            int degrees = 0;
            Console.WriteLine("=====================Exam====================================");
            Console.WriteLine(exam.Display());
            for (int i = 0; i < exam.questions.Count; i++)
            {
                Console.WriteLine(exam.questions[i].DisplayAll());
             
                Console.WriteLine("Enter Your Answer ");
                string answer = Console.ReadLine();
                if (exam.questions[i].Answer.Trim().ToLower() == answer.Trim().ToLower())
                    degrees += Convert.ToInt32(exam.questions[i].Degree);

            }
            Console.WriteLine($" Your degree : {degrees}");
        }
        }
    } 
