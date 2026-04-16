namespace LanguageFetures.App.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public IEnumerable<string> Hobbies { get; set; } = default!;
    public IDictionary<string, int> Scores { get; set; } = default!;

    //Decostruct is a user deined methos and it can be overloadede
    //to provide different ways to deconstruct an object.
    //It allows you to specify how the properties of the object
    //should be extracted and assigned to variables when using deconstruction syntax.
    public void Deconstruct( out string name, out string hobbies, out int TotalScore)
    {
        name = Name;
        hobbies = string.Join(",", Hobbies);
        TotalScore = Scores.Values.Sum();
    }
}
