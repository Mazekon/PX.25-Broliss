using GameOfLife.Services;

namespace GameOfLife.ConsoleApp
{
    public interface IFileMenu
    {
        string ChooseFile();
    }

    public class FileMenu : IFileMenu
    {
        private readonly IFileHelper fileHelper = new FileHelper();

        public string ChooseFile()
        {
            string[] files = fileHelper.GetSavedFiles();
            if (files.Length == 0)
            {
                Console.Clear();
                Console.WriteLine("No saved games are available. Press Enter to return.");
                Console.ReadLine();
                return string.Empty;
            }

            int selectedIndex = 0;
            int firstVisible = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Select a saved game (newest first):");
                Console.WriteLine("Up/Down: move | Enter: load | Esc: cancel");
                int visibleRows = Math.Max(1, Console.WindowHeight - 4);
                if (selectedIndex < firstVisible)
                    firstVisible = selectedIndex;
                if (selectedIndex >= firstVisible + visibleRows)
                    firstVisible = selectedIndex - visibleRows + 1;

                for (int i = firstVisible; i < Math.Min(firstVisible + visibleRows, files.Length); i++)
                {
                    string marker = i == selectedIndex ? ">" : " ";
                    if (i == selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkGray;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }
                    Console.WriteLine($"{marker} {files[i]}");
                    Console.ResetColor();
                }

                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.Enter:
                        return files[selectedIndex];
                    case ConsoleKey.Escape:
                        return string.Empty;
                    case ConsoleKey.UpArrow:
                        selectedIndex = (selectedIndex - 1 + files.Length) % files.Length;
                        break;
                    case ConsoleKey.DownArrow:
                        selectedIndex = (selectedIndex + 1) % files.Length;
                        break;
                }
            }
        }
    }
}