using System;

namespace CodebaseToSingleFile
{
    public class Program()
    {
        public static void Main(string[] args)
        {
            Run();
        }

        public static void Run()
        {
            //Ask for folder path
            Console.Write("Codebase folder path? ");
            string? path = Console.ReadLine();
            if (path == null || System.IO.Directory.Exists(path) == false)
            {
                Console.WriteLine("Folder does not exist.");
                return;
            }

            //Catalog
            CodeFile[] codefiles = CodeFile.CatalogRecursive(path);

            //Print
            Console.WriteLine();
            Console.WriteLine("--------------------");
            foreach (CodeFile cf in codefiles)
            {
                Console.WriteLine(cf.Path + ":" + "\n\n" + cf.Content + "\n\n" + "--------------------");
            }
        }
    }
}