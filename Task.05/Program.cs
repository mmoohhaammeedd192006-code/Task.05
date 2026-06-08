namespace Task._05
{
    


        namespace ExaminationSystem
        {
            #region Enums
            public enum QuestionLevel
            {
                Easy = 1,
                Medium,
                Hard
            }

            public enum ExamType
            {
                Practical = 1,
                Final
            }
            #endregion

            #region Base Class
            public abstract class Question
            {
                public string Header { get; set; }
                public int Marks { get; set; }
                public QuestionLevel Level { get; set; }

                public Question(string header, int marks, QuestionLevel level)
                {
                    Header = header;
                    Marks = marks;
                    Level = level;
                }

                public abstract void Display();
                public abstract bool CheckAnswer(string studentAnswer);
            }
            #endregion

            #region Derived Classes


            public class TrueFalseQuestion : Question
            {
                public string CorrectAnswer { get; set; }

                public TrueFalseQuestion(string header, int marks, QuestionLevel level, string correctAnswer)
                    : base(header, marks, level)
                {
                    CorrectAnswer = correctAnswer.Trim().ToLower();
                }

                public override void Display()
                {
                    Console.WriteLine($"[True / False] ({Marks} Marks) - Level: {Level}");
                    Console.WriteLine($"Question: {Header}");
                    Console.WriteLine("1. True\n2. False");
                }

                public override bool CheckAnswer(string studentAnswer)
                {
                    string ans = studentAnswer.Trim().ToLower();
                    if (ans == "1" || ans == "true") ans = "true";
                    if (ans == "2" || ans == "false") ans = "false";

                    return ans == CorrectAnswer;
                }
            }


            public class ChooseOneQuestion : Question
            {
                public List<string> Choices { get; set; }
                public int CorrectChoiceIndex { get; set; }

                public ChooseOneQuestion(string header, int marks, QuestionLevel level, List<string> choices, int correctChoiceIndex)
                    : base(header, marks, level)
                {
                    Choices = choices;
                    CorrectChoiceIndex = correctChoiceIndex;
                }

                public override void Display()
                {
                    Console.WriteLine($"[Choose One] ({Marks} Marks) - Level: {Level}");
                    Console.WriteLine($"Question: {Header}");
                    for (int i = 0; i < Choices.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {Choices[i]}");
                    }
                }

                public override bool CheckAnswer(string studentAnswer)
                {
                    if (int.TryParse(studentAnswer.Trim(), out int choiceNum))
                    {
                        return choiceNum == CorrectChoiceIndex;
                    }
                    return false;
                }
            }


            public class MultipleChoiceQuestion : Question
            {
                public List<string> Choices { get; set; }
                public List<string> CorrectAnswers { get; set; }

                public MultipleChoiceQuestion(string header, int marks, QuestionLevel level, List<string> choices, List<string> correctAnswers)
                    : base(header, marks, level)
                {
                    Choices = choices;
                    CorrectAnswers = correctAnswers.Select(a => a.Trim()).OrderBy(a => a).ToList();
                }

                public override void Display()
                {
                    Console.WriteLine($"[Multiple Choice] ({Marks} Marks) - Level: {Level}");
                    Console.WriteLine($"Question: {Header} (Choose all that apply, separated by comma)");
                    for (int i = 0; i < Choices.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {Choices[i]}");
                    }
                }

                public override bool CheckAnswer(string studentAnswer)
                {
                    var studentAnswersList = studentAnswer.Split(',')
                                                           .Select(a => a.Trim())
                                                           .OrderBy(a => a)
                                                           .ToList();

                    if (studentAnswersList.Count != CorrectAnswers.Count) return false;

                    for (int i = 0; i < CorrectAnswers.Count; i++)
                    {
                        if (studentAnswersList[i] != CorrectAnswers[i]) return false;
                    }
                    return true;
                }
            }

            #endregion

            #region Main Program
            class Program
            {
                static List<Question> QuestionBank = new List<Question>();

                static void Main(string[] args)
                {
                    SeedQuestions();

                    while (true)
                    {
                        Console.Clear();
                        Console.WriteLine("====== EXAMINATION SYSTEM MAIN MENU ======");
                        Console.WriteLine("1. Doctor Mode");
                        Console.WriteLine("2. Student Mode");
                        Console.WriteLine("3. Exit");
                        Console.Write("Choose an option: ");

                        string choice = Console.ReadLine();

                        switch (choice)
                        {
                            case "1":
                                DoctorMode();
                                break;
                            case "2":
                                StudentMode();
                                break;
                            case "3":
                                Console.WriteLine("Thank you for using our system. Goodbye!");
                                return;
                            default:
                                Console.WriteLine("Invalid option! Press any key to try again...");
                                Console.ReadKey();
                                break;
                        }
                    }
                }

                #region Doctor Mode
                static void DoctorMode()
                {
                    Console.Clear();
                    Console.WriteLine("--- Welcome to Doctor Mode ---");
                    Console.Write("Enter number of questions you want to add: ");
                    if (!int.TryParse(Console.ReadLine(), out int qCount) || qCount <= 0)
                    {
                        Console.WriteLine("Invalid number! Returning to main menu.");
                        Console.ReadKey();
                        return;
                    }

                    for (int i = 0; i < qCount; i++)
                    {
                        Console.WriteLine($"\n--- Adding Question #{i + 1} ---");

                        Console.WriteLine("Select Question Type:\n1. True / False\n2. Choose One\n3. Multiple Choice");
                        Console.Write("Choice: ");
                        string typeChoice = Console.ReadLine();

                        Console.WriteLine("Select Level:\n1. Easy\n2. Medium\n3. Hard");
                        Console.Write("Choice: ");
                        QuestionLevel level = (QuestionLevel)int.Parse(Console.ReadLine());

                        Console.Write("Enter Question Header: ");
                        string header = Console.ReadLine();

                        Console.Write("Enter Marks: ");
                        int marks = int.Parse(Console.ReadLine());

                        if (typeChoice == "1")
                        {
                            Console.Write("Enter Correct Answer (True/False): ");
                            string correctAnswer = Console.ReadLine();
                            QuestionBank.Add(new TrueFalseQuestion(header, marks, level, correctAnswer));
                        }
                        else if (typeChoice == "2")
                        {
                            List<string> choices = new List<string>();
                            for (int j = 1; j <= 4; j++)
                            {
                                Console.Write($"Enter Choice {j}: ");
                                choices.Add(Console.ReadLine());
                            }
                            Console.Write("Enter Correct Choice Number (1-4): ");
                            int correctChoice = int.Parse(Console.ReadLine());
                            QuestionBank.Add(new ChooseOneQuestion(header, marks, level, choices, correctChoice));
                        }
                        else if (typeChoice == "3")
                        {
                            List<string> choices = new List<string>();
                            for (int j = 1; j <= 4; j++)
                            {
                                Console.Write($"Enter Choice {j}: ");
                                choices.Add(Console.ReadLine());
                            }
                            Console.Write("Enter Correct Choices numbers separated by comma (e.g., 1,3): ");
                            List<string> correctAnswers = Console.ReadLine().Split(',').ToList();
                            QuestionBank.Add(new MultipleChoiceQuestion(header, marks, level, choices, correctAnswers));
                        }
                        else
                        {
                            Console.WriteLine("Invalid type. Question skipped.");
                            i--;
                        }
                    }

                    Console.WriteLine("\nQuestions added successfully! Press any key to return to Main Menu.");
                    Console.ReadKey();
                }
                #endregion

                #region Student Mode
                static void StudentMode()
                {
                    Console.Clear();
                    Console.WriteLine("--- Welcome to Student Mode ---");

                    Console.WriteLine("Select Exam Type:\n1. Practical\n2. Final");
                    Console.Write("Choice: ");
                    if (!int.TryParse(Console.ReadLine(), out int examTypeInput) || (examTypeInput != 1 && examTypeInput != 2))
                    {
                        Console.WriteLine("Invalid option! Returning to main menu.");
                        Console.ReadKey();
                        return;
                    }
                    ExamType examType = (ExamType)examTypeInput;

                    Console.WriteLine("Select Level:\n1. Easy\n2. Medium\n3. Hard");
                    Console.Write("Choice: ");
                    if (!int.TryParse(Console.ReadLine(), out int levelInput) || levelInput < 1 || levelInput > 3)
                    {
                        Console.WriteLine("Invalid level! Returning to main menu.");
                        Console.ReadKey();
                        return;
                    }
                    QuestionLevel selectedLevel = (QuestionLevel)levelInput;

                    var filteredQuestions = QuestionBank.Where(q => q.Level == selectedLevel).ToList();

                    if (filteredQuestions.Count == 0)
                    {
                        Console.WriteLine("\nSorry, there are no questions available for this level yet.");
                        Console.WriteLine("Please ask the Doctor to add questions first.");
                        Console.ReadKey();
                        return;
                    }

                    int questionsToDisplayCount = examType == ExamType.Practical
                        ? (int)Math.Ceiling(filteredQuestions.Count / 2.0)
                        : filteredQuestions.Count;

                    var examQuestions = filteredQuestions.Take(questionsToDisplayCount).ToList();

                    int studentScore = 0;
                    int totalMarks = examQuestions.Sum(q => q.Marks);

                    Console.WriteLine($"\n--- Starting Exam ({examType} - {selectedLevel}) ---");
                    Console.WriteLine($"Total Questions: {examQuestions.Count} | Total Marks: {totalMarks}\n");

                    for (int i = 0; i < examQuestions.Count; i++)
                    {
                        Console.WriteLine($"\nQuestion {i + 1}:");
                        examQuestions[i].Display();

                        Console.Write("Your Answer: ");
                        string answer = Console.ReadLine();

                        if (examQuestions[i].CheckAnswer(answer))
                        {
                            studentScore += examQuestions[i].Marks;
                        }
                    }

                    Console.WriteLine("\n=============================");
                    Console.WriteLine($"   Your Result: {studentScore} / {totalMarks}   ");
                    Console.WriteLine("=============================");
                    Console.WriteLine("Press any key to return to Main Menu.");
                    Console.ReadKey();
                }
                #endregion

                #region Seed Data
                static void SeedQuestions()
                {

                    QuestionBank.Add(new TrueFalseQuestion("C# is an object-oriented programming language.", 2, QuestionLevel.Easy, "True"));
                    QuestionBank.Add(new ChooseOneQuestion("Which keyword is used to create an object in C#?", 3, QuestionLevel.Easy, new List<string> { "class", "new", "object", "this" }, 2));


                    QuestionBank.Add(new MultipleChoiceQuestion("Which of these are Access Modifiers in C#?", 5, QuestionLevel.Medium, new List<string> { "public", "secure", "protected", "internal" }, new List<string> { "1", "3", "4" }));
                    QuestionBank.Add(new TrueFalseQuestion("Abstract classes can have constructors.", 3, QuestionLevel.Medium, "True"));


                    QuestionBank.Add(new ChooseOneQuestion("What is the main advantage of using structural polymorphism via Interfaces?", 5, QuestionLevel.Hard, new List<string> { "Multiple inheritance support", "Better memory optimization", "Faster compilation speed", "Automatic garbage collection" }, 1));
                }
                #endregion
            }
            #endregion
        }
    }

