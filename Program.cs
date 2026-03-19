class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: dotnet run <filename.lang>");
            return;
        }

        string filePath = $"Programs/{args[0]}";

        if (!File.Exists(filePath))
        {
            Console.WriteLine("File not found: " + filePath);
            return;
        }

        string[] lines = File.ReadAllLines(filePath);

        Interpreter interpreter = new Interpreter();
        interpreter.run(lines);
    }
}
