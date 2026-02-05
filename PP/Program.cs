using PP;

public static class Program
{
    // This is the Entry Point where C# starts
    public static void Main()
    {
        // Create an instance of our Window class and run it
        using (var game = new Window())
        {
            game.Run();
        }
    }
}