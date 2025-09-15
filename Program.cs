using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class Answer
{
    public string Text { get; set; }
    public bool IsCorrect { get; set; }

    public Answer(string text, bool isCorrect)
    {
        Text = text;
        IsCorrect = isCorrect;
    }
}

public class AnswerList : List<Answer> { }

public abstract class Question
{
    public string Header { get; set; }
    public int Marks { get; set; }
    public AnswerList Answers { get; set; }

    public Question(string header, int marks, AnswerList answers)
    {
        Header = header;
        Marks = marks;
        Answers = answers;
    }
}

public class TrueFalseQuestion : Question
{
    public TrueFalseQuestion(string header, int marks, bool correct)
        : base(header, marks, new AnswerList
        {
            new Answer("True", correct),
            new Answer("False", !correct)
        })
    { }
}

public class MCQQuestion : Question
{
    public MCQQuestion(string header, int marks, params (string, bool)[] options)
        : base(header, marks, new AnswerList())
    {
        foreach (var opt in options)
            Answers.Add(new Answer(opt.Item1, opt.Item2));
    }
}

public class QuestionList : List<Question> { }

public class Subject
{
    public string Name { get; set; }
    public Subject(string name) => Name = name;
}

public class Student
{
    public string Name { get; set; }
    public string Id { get; set; }

    public Student(string name, string id)
    {
        Name = name;
        Id = id;
    }
}

public abstract class Exam
{
    public Subject Subject { get; set; }
    public QuestionList Questions { get; set; }
    public int TotalMarks => Questions.Sum(q => q.Marks);

    public Exam(Subject subject, QuestionList questions)
    {
        Subject = subject;
        Questions = questions;
    }

    public abstract void ShowExam(Student student);

    protected void ShowResult(Student student, string examType, int score, int totalMarks)
    {
        string status = score >= totalMarks * 0.5 ? "Pass" : "Fail";
        string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        double percentage = (totalMarks == 0) ? 0 : ((double)score / totalMarks) * 100;

        Console.WriteLine("********************************************");
        Console.WriteLine("            Exam Finished ");
        Console.WriteLine("********************************************");
        Console.WriteLine($" Student Name : {student.Name}");
        Console.WriteLine($" Student ID   : {student.Id}");
        Console.WriteLine($" Exam Type    : {examType}");
        Console.WriteLine($" Total Score  : {score}/{totalMarks}");
        Console.WriteLine($" Percentage   : {percentage:F0}%");
        Console.WriteLine($" Status       : {status} {(status == "Pass" ? "✅" : "❌")}");
        Console.WriteLine($" Date         : {dateTime}");
        Console.WriteLine("********************************************");
        Console.WriteLine(" Result saved on Desktop at results.txt");
        Console.WriteLine("********************************************");

        // save to Desktop
        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string filePath = Path.Combine(desktopPath, "results.txt");

        string result = $"{examType} - {student.Name} (ID: {student.Id}), " +
                        $"Score: {score}/{totalMarks}, Percentage: {percentage:F0}%, " +
                        $"Status: {status}, Date: {dateTime}";

        File.AppendAllText(filePath, result + Environment.NewLine);
    }
}

public class PracticeExam : Exam
{
    public PracticeExam(Subject subject, QuestionList questions) : base(subject, questions) { }

    public override void ShowExam(Student student)
    {
        int score = 0;
        int qNum = 1;

        foreach (var q in Questions)
        {
            Console.WriteLine("********************************************");
            Console.WriteLine($"Q{qNum}: {q.Header} ({q.Marks} marks)");

            for (int i = 0; i < q.Answers.Count; i++)
                Console.WriteLine($"{i + 1}. {q.Answers[i].Text}");

            Console.Write("Enter your answer (number): ");
            int ansIndex = int.Parse(Console.ReadLine() ?? "0") - 1;

            string chosenAnswer = (ansIndex >= 0 && ansIndex < q.Answers.Count)
                ? q.Answers[ansIndex].Text
                : "Invalid";

            Console.WriteLine($" You answered: {chosenAnswer}");
            Console.WriteLine($"Correct Answer: {q.Answers.First(a => a.IsCorrect).Text}");

            if (ansIndex >= 0 && ansIndex < q.Answers.Count && q.Answers[ansIndex].IsCorrect)
            {
                Console.WriteLine($" You got {q.Marks} marks");
                score += q.Marks;
            }
            else
            {
                Console.WriteLine(" You got 0 marks");
            }

            qNum++;
        }

        ShowResult(student, "Practice Exam", score, TotalMarks);
    }
}

public class FinalExam : Exam
{
    public FinalExam(Subject subject, QuestionList questions) : base(subject, questions) { }

    public override void ShowExam(Student student)
    {
        int score = 0;
        int qNum = 1;

        foreach (var q in Questions)
        {
            Console.WriteLine("********************************************");
            Console.WriteLine($"Q{qNum}: {q.Header} ({q.Marks} marks)");

            for (int i = 0; i < q.Answers.Count; i++)
                Console.WriteLine($"{i + 1}. {q.Answers[i].Text}");

            Console.Write("Enter your answer (number): ");
            int ansIndex = int.Parse(Console.ReadLine() ?? "0") - 1;

            if (ansIndex >= 0 && ansIndex < q.Answers.Count && q.Answers[ansIndex].IsCorrect)
                score += q.Marks;

            Console.WriteLine("********************************************");
            qNum++;
        }

        ShowResult(student, "Final Exam", score, TotalMarks);
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("********************************************");
        Console.WriteLine("          Welcome to Exam System ");
        Console.WriteLine("********************************************");

        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Enter your ID: ");
        string id = Console.ReadLine();

        Student student = new Student(name, id);
        Subject csharp = new Subject("C#");
        Console.WriteLine("\n********************************************");
        Console.WriteLine($" Welcome {student.Name} (ID: {student.Id}) ");
        Console.WriteLine(" You are about to take an exam in C#");
        Console.WriteLine("********************************************\n");

        // Practice Exam
        QuestionList practiceQuestions = new QuestionList
        {
            new TrueFalseQuestion("C# is an object-oriented language", 5, true),
            new MCQQuestion("Which keyword is used to define a class in C#?", 5,
                ("class", true), ("struct", false))
        };

        // Final Exam
        QuestionList finalQuestions = new QuestionList
        {
            new TrueFalseQuestion("C# supports multiple inheritance", 2, false),
            new MCQQuestion("Which symbol is used for single-line comments in C#?", 2,
                ("//", true), ("/* */", false)),
            new MCQQuestion("Which data type is used to store true/false values?", 3,
                ("bool", true), ("int", false)),
            new MCQQuestion("Which method is the entry point of a C# program?", 3,
                ("Main", true), ("Start", false))
        };

        Console.WriteLine("Select Exam: 1. Practice  2. Final");
        string choice = Console.ReadLine();

        Exam exam = choice == "1"
            ? new PracticeExam(csharp, practiceQuestions)
            : new FinalExam(csharp, finalQuestions);

        exam.ShowExam(student);
    }
}
