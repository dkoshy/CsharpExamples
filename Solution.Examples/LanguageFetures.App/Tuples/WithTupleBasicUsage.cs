using LanguageFetures.App.Models;

namespace LanguageFetures.App.Tuples;

public class WithTupleBasicUsage
{
    public List<Student> Students { get; }

    public WithTupleBasicUsage()
    {
        Students = new List<Student>
        {
            new Student
            {
                Id = 1,
                Name = "Alice",
                Hobbies = new List<string> { "Reading"},
                Scores = new Dictionary<string, int> { { "Math", 90 }, { "Science", 85 } }
            },
            new Student
            {
                Id = 2,
                Name = "Bob",
                Hobbies = new List<string> { "Cycling", "Hiking" },
                Scores = new Dictionary<string, int> { { "Math", 80 }, { "Science", 75 } }
            },
             new Student
               {
                 Id = 3,
                 Name = "Charlie",
                 Hobbies = new List<string> { "Gaming", "Cooking" },
                 Scores = new Dictionary<string, int> { { "Math", 85 }, { "Science", 80 } }
               }
        };
    }

    public void Run()
    {
        //tuple is a struct
        var studentSummary = (TotalNumber: Students.Count, AverageScore: Students.Average(s => s.Scores.Values.Sum()),
            AverageNumberofHobies: Math.Round(Students.Average(s => s.Hobbies.Count()), 2));

        Console.WriteLine("Student Summary details");
        Console.WriteLine($"Total Number of Students: {studentSummary.TotalNumber}");
        Console.WriteLine($"Average Score: {studentSummary.AverageScore}");
        Console.WriteLine($"Average Number of Hobies: {studentSummary.AverageNumberofHobies}");

        var topStudent = Students.MaxBy(s => s.Scores.Values.Sum()) switch
        {
            Student s => (s.Name, TotalScore: s.Scores.Values.Sum()),
            _ => (Name: "", TotalScore: 0)
        };

        Console.WriteLine($"Top Student: {topStudent.Name}, Total Score: {topStudent.TotalScore}");

        //defining a value collection of tuple.
        IEnumerable<(string Name, int TotalScore)> studentGradeInfo = Students.Select(s => (s.Name, s.Scores.Values.Sum()));
        foreach (var info in studentGradeInfo)
        {
            Console.WriteLine($"Name: {info.Name}, Total Score: {info.TotalScore}");
        }

        //destructuring tuple
        //congarjulate Top student
        var (name, _) = topStudent;
        Console.WriteLine($"Congratulations {name} for being the top student!");

        // imprvemt for belowavaerage students 
        var belowAverageStudents = Students.Where(s => s.Scores.Values.Sum() < studentSummary.AverageScore).Select(s => (s.Name, s.Scores.Values.Sum()));

        foreach (var (n, s) in belowAverageStudents)
        {
            Console.WriteLine($"Dear {n}, your total score of {s} is below the average. Let's work together to improve it!");
        }

        //Take adavatage of object destucturing method
        foreach (var (n, h, ts) in Students)
        {
            Console.WriteLine($"Name: {n}, Hobbies: {h}, Total Score: {ts}");
        }
    }

}
