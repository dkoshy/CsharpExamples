namespace LanguageFetures.App;

public  static class Examples
{

    public static void TupleEamples()
    {
        var basicusage = new Tuples.WithTupleBasicUsage();
        basicusage.Run();

    }

    public static void WithExpressionExamples()
        {
            var withExpression = new Expressions.WithExpressions();
            withExpression.Run();

    }
}
