using LanguageFetures.App.Models;
namespace LanguageFetures.App.Expressions;

public class WithExpressions
{
    public List<Student> Students { get; }

    public WithExpressions()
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
               },
              new Student
               {
                 Id = 3,
                 Name = "Jhon",
                 Scores = new Dictionary<string, int> { { "Math", 45}, { "Science", 70 } }
               }
        };
    }

    public void Run()
    {
        var alice = Students.FirstOrDefault();
        Student s1 = null;

        if (s1 is { })  // s1 is not null
        {
            Console.WriteLine("s1 is not null");
        }
        else
        {
            Console.WriteLine("s1 is null");
        }


        if (alice is Student { Name: "Alice" } and (_, _, 175))
        {
            Console.WriteLine($"Found Alice! and she is a brigt student with {alice.Scores.Values.Sum()}");
        }

        //Hobyy pattern matching

        Students.ForEach(s =>
        {
            var taste = s switch
            {
                { Hobbies: null } => $"{s.Name} has no hobbies.",
                { Hobbies: var h } when h.Contains("Reading", StringComparer.OrdinalIgnoreCase) => $"{s.Name} loves reading.",
                { Hobbies: var h } when new List<string> { "Cycling", "Hiking" }.Any(s => h.Contains(s, StringComparer.OrdinalIgnoreCase)) => $"{s.Name} loves outdoor activities.",
                { Hobbies: var h } when h.Contains("gaming", StringComparer.OrdinalIgnoreCase) => $"{s.Name} loves computer Games.",
                { Hobbies: var h } when new List<string> { "chess", "carrom " }.Any(s => h.Contains(s, StringComparer.OrdinalIgnoreCase)) => $"{s.Name} loves Borad games.",
                { Hobbies: var h } when new List<string> { "Table Tennis", "Darts", "Foosball" }.Any(s => h.Contains(s, StringComparer.OrdinalIgnoreCase)) => $"{s.Name} loves indoor games.",
                _ => $"{s.Name} has other hobbies."
            };
            Console.WriteLine($"{s.Name}: {taste}");
        });

        //student nature

        Students.ForEach(s =>
        {
            var nature = s.Hobbies switch
            {
                null => "not Focused",
                var h when h.Count() > 2 => "Adventurous",
                var h when h.Count() <= 2 && h.Count() >= 1 => "Balanced"

            };

            Console.WriteLine($"{s.Name} - {nature}");
        });
    }
}
