using System;
using System.IO;
using System.Collections.Generic;

namespace FileOrganizer
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----Automated File Organizer----");
            string userProfilePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string downloadsPath = Path.Combine(userProfilePath, "Downloads");
            if (!Directory.Exists(downloadsPath))
            {
                Console.WriteLine("Downloads folder not found. Exiting.");
                return;
            }
            Console.WriteLine($"Scanning folder: {downloadsPath}\n");
            Dictionary<string, string> categories = new Dictionary<string, string>
            {
                { ".jpg", "Images" }, { ".jpeg", "Images" }, { ".png", "Images" }, { ".gif", "Images" },
                { ".pdf", "Documents" }, { ".docx", "Documents" }, { ".txt", "Documents" }, { ".xlsx", "Documents" },
                { ".mp4", "Videos" }, { ".mkv", "Videos" },
                { ".exe", "Installers" }, { ".msi", "Installers" },
                { ".zip", "Archives" }, { ".rar", "Archives" }
            };
            string[] files = Directory.GetFiles(downloadsPath);
            int movedCount = 0;
            int skippedCount = 0;
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string extension = Path.GetExtension(file).ToLower();
                string targetFolderName = "others";
                if (categories.ContainsKey(extension))
                {
                    targetFolderName = categories[extension];
                }
                string targetDirectory = Path.Combine(downloadsPath, targetFolderName);
                if (!Directory.Exists(targetDirectory))
                {
                    Directory.CreateDirectory(targetDirectory);
                }
                string newFilePath = Path.Combine(targetDirectory, fileName);
                int counter = 1;
                while (File.Exists(newFilePath))
                {
                    string nameWithoutExt = Path.GetFileNameWithoutExtension(file);
                    newFilePath = Path.Combine(targetDirectory, $"{nameWithoutExt}({counter}){extension}");
                    counter++;
                }
                try
                {
                    File.Move(file, newFilePath);
                    Console.WriteLine($"Moved: {fileName} -> {targetFolderName}");
                    movedCount++;

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error moving file: {fileName}. {ex.Message}");
                    skippedCount++;
                }
            }
            Console.WriteLine($"\nAll Done! Moved: {movedCount}, Skipped: {skippedCount}");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}