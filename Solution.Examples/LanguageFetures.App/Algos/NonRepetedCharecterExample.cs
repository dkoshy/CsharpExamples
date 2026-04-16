namespace LanguageFetures.App.Algos;

public class NonRepetedCharecterExample
{

    public NonRepetedCharecterExample()
    {
        
    }


    public void RunAgo1()
    {
        var word = "swiss";
        Console.WriteLine(word);
        for (int i = 0; i < word.Length; i++)
        {
            int r = 0;
            for (int j = i + 1; j < word.Length; j++)
            {
                if (word[i] == word[j])
                    r++;
            }
            if (r == 0)
            {
                Console.WriteLine(word[i]);
                return;
            }

        }
    }
}
