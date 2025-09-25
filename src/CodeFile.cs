using System;
using System.Collections.Generic;

namespace CodebaseToSingleFile
{
    public class CodeFile
    {
        public string Path { get; set; }
        public string Content { get; set; }

        public CodeFile()
        {
            Path = "";
            Content = "";
        }

        public static CodeFile[] Catalog(string folder_path, string prepend = "")
        {
            List<CodeFile> ToReturn = new List<CodeFile>();
            string[] files = System.IO.Directory.GetFiles(folder_path);
            foreach (string file in files)
            {
                CodeFile cf = new CodeFile();
                cf.Path = prepend + System.IO.Path.GetFileName(file);
                cf.Content = System.IO.File.ReadAllText(file);
                ToReturn.Add(cf);
            }
            return ToReturn.ToArray();
        }

        public static CodeFile[] CatalogRecursive(string folder_path, string prepend = "")
        {
            List<CodeFile> ToReturn = new List<CodeFile>();
            ToReturn.AddRange(Catalog(folder_path, prepend));
            string[] folders = System.IO.Directory.GetDirectories(folder_path);
            foreach (string folder in folders)
            {
                DirectoryInfo di = new DirectoryInfo(folder);
                if (di.Name != "obj" && di.Name != "bin")
                {
                    ToReturn.AddRange(CatalogRecursive(folder, di.Name + "/"));
                }
            }
            return ToReturn.ToArray();
        }
    }
}