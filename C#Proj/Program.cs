using System;

namespace CraftingInterpretor
{
    
    internal class Clox
    {
        private static void runFile(string path)
        {
            string source = System.IO.File.ReadAllText(path);
            run(source);
        }

        private static void runPrompt()
        {
            StreamReader sr = new StreamReader(Console.OpenStandardInput());
            
            for (; ;)
            {
                Console.Write("> ");
                var line = sr.ReadLine();
                if (line == null)
                {
                    break;
                }
                run(line);
            }
        }

        private static void run(string line)
        {
            // TODO: 
            throw new NotImplementedException();

            Scanner scanner = new Scanner(line);
            List<Token> tokens = scanner.scanTokens();

            for (Token token : tokens)
            {
                Console.WriteLine(token);
            }
        }
        static void Main(string[] args)
        {
            if (args.Length > 1)
            {
                Console.WriteLine("Usage: clox [script]");
                Environment.Exit(64); 
            }
            else if (args.Length == 1)
            {
                runFile(args[0]);
            }
            else
            {
                runPrompt();
            }

        }
    }
}
