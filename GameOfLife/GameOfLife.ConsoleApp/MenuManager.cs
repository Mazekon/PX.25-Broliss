using static GameOfLife.Data.GameSettings;
using GameOfLife.Data;
using GameOfLife.Services;

namespace GameOfLife.ConsoleApp
{
    internal class MenuManager : IMenuManager
    {
        private readonly IGameLogic gameLogic = new GameLogic();
        private readonly CellStyle cellStyle = new CellStyle();
        private readonly CellService cellService = new CellService();

        public void Run()
        {
            var running = true;
            while (running)
            {
                ShowMenu();
                string? input = Console.ReadLine();

                int.TryParse(input, out int option);
                switch ((MenuOption)option)
                {
                    case MenuOption.StartGame:
                        StartGame();
                        break;
                    case MenuOption.LoadGame:
                        LoadGame();
                        break;
                    case MenuOption.Exit:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Enter 1, 2 or 3, then press Enter.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        public void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine($"{(int)MenuOption.StartGame}) Start new game");
            Console.WriteLine($"{(int)MenuOption.LoadGame}) Load game");
            Console.WriteLine($"{(int)MenuOption.Exit}) Exit");
            Console.Write("\nType 1, 2 or 3 and press Enter: ");
        }

        public void StartGame()
        {
            Console.Clear();
            Console.Write($"Enter number of games (1-{MaxGames}), then press Enter: ");

            if (!int.TryParse(Console.ReadLine(), out int gameCount) || gameCount < 1 || gameCount > MaxGames)
                return;

            int size;
            while (true)
            {
                Console.Write($"Enter game field size ({DefaultMinSize}-{DefaultMaxSize}), then press Enter: ");
                if (int.TryParse(Console.ReadLine(), out size) && size >= DefaultMinSize && size <= DefaultMaxSize)
                    break;

                Console.WriteLine($"Size must be between {DefaultMinSize} and {DefaultMaxSize}.");
            }

            var games = new List<Cell[,]>();
            for (int index = 0; index < gameCount; index++)
                games.Add(gameLogic.CreateRandomGrid(size));

            PlayGames(games, Enumerable.Range(0, Math.Min(games.Count, MaxDisplayedGames)).ToList());
        }

        private void LoadGame()
        {
            string fileName = new FileMenu().ChooseFile();
            if (string.IsNullOrEmpty(fileName))
                return;

            SavedGamesSession? session = new FileHelper().LoadSession(fileName);
            if (session == null || session.Games.Count == 0)
            {
                Console.WriteLine("Games could not be loaded. Press Enter to return.");
                Console.ReadLine();
                return;
            }

            var games = session.Games.Select(game => ConvertToCells(game.CurrentGrid)).ToList();
            List<int> displayedGames = session.DisplayedGames
                .Where(index => index >= 0 && index < games.Count)
                .Take(MaxDisplayedGames)
                .ToList();

            if (displayedGames.Count == 0)
                displayedGames = Enumerable.Range(0, Math.Min(games.Count, MaxDisplayedGames)).ToList();

            PlayGames(games, displayedGames, session.Games[0].CurrentGeneration, session.Games.Select(game => game.DeadGenerations).ToArray());
        }

        private void PlayGames(List<Cell[,]> games, List<int> displayedGames, int generation = 0, int[]? savedDeadGenerations = null)
        {
            int[] liveCounts = games.Select(gameLogic.CountLiveCells).ToArray();
            int[] amplitudes = new int[games.Count];
            int[] deadGenerations = savedDeadGenerations != null && savedDeadGenerations.Length == games.Count
                ? savedDeadGenerations
                : new int[games.Count];
            bool[] deadGames = liveCounts.Select((count, index) => count == 0 || deadGenerations[index] > 0).ToArray();

            for (int index = 0; index < games.Count; index++)
            {
                if (deadGames[index] && deadGenerations[index] == 0)
                    deadGenerations[index] = generation;
            }

            bool paused = false;
            string message = string.Empty;

            while (true)
            {
                PrintGames(games, displayedGames, generation, liveCounts, amplitudes, deadGames, deadGenerations, paused, message);
                DateTime nextGeneration = DateTime.UtcNow.AddMilliseconds(GenerationDelayMilliseconds);
                bool redraw = false;

                while (paused || DateTime.UtcNow < nextGeneration)
                {
                    if (Console.KeyAvailable)
                    {
                        ConsoleKey key = Console.ReadKey(true).Key;
                        switch (key)
                        {
                            case ConsoleKey.Escape:
                                return;
                            case ConsoleKey.L:
                                LoadGame();
                                return;
                            case ConsoleKey.P:
                                paused = !paused;
                                message = paused ? "Game paused." : "Game resumed.";
                                redraw = true;
                                break;
                            case ConsoleKey.V:
                                displayedGames = ChooseDisplayedGames(games, displayedGames, deadGames, liveCounts, generation);
                                message = "Displayed games updated.";
                                redraw = true;
                                break;
                            case ConsoleKey.S:
                                var data = games.Select(game => CreateGameData(game, generation)).ToList();
                                var fileHelper = new FileHelper();
                                bool saved = fileHelper.TrySaveGames(data, displayedGames, deadGenerations);
                                message = saved ? $"Saved: {fileHelper.LastSavedFileName}" : "Games could not be saved.";
                                redraw = true;
                                break;
                        }
                        if (redraw)
                            break;
                    }
                    if (!paused)
                        System.Threading.Thread.Sleep(InputDelayMilliseconds);
                }

                if (paused || redraw)
                    continue;

                gameLogic.UpdateGames(games, generation, liveCounts, amplitudes, deadGames, deadGenerations);

                generation++;
                message = string.Empty;
            }
        }

        private void PrintGames(List<Cell[,]> games, List<int> displayedGames, int generation, int[] liveCounts, int[] amplitudes, bool[] deadGames, int[] deadGenerations, bool paused, string message)
        {
            ClearConsole();
            int gamesPerRow = Math.Max(1, Math.Min(4, Console.WindowWidth / GetGameBlockWidth(games[displayedGames[0]])));

            for (int first = 0; first < displayedGames.Count; first += gamesPerRow)
            {
                int last = Math.Min(first + gamesPerRow, displayedGames.Count);
                for (int index = first; index < last; index++)
                {
                    int gameIndex = displayedGames[index];
                    Console.Write($"Game {gameIndex + 1}".PadRight(GetGameBlockWidth(games[gameIndex])));
                }
                Console.WriteLine();

                int maxRows = displayedGames.Skip(first).Take(last - first).Max(gameIndex => games[gameIndex].GetLength(0));
                for (int row = 0; row < maxRows; row++)
                {
                    for (int index = first; index < last; index++)
                    {
                        Cell[,] game = games[displayedGames[index]];
                        string line = row < game.GetLength(0)
                            ? string.Concat(Enumerable.Range(0, game.GetLength(1)).Select(column => cellService.GetSymbol(game[row, column], cellStyle)))
                            : string.Empty;
                        Console.Write(line.PadRight(GetGameBlockWidth(game)));
                    }
                    Console.WriteLine();
                }

                for (int index = first; index < last; index++)
                    Console.Write($"Generation: {generation}".PadRight(GetGameBlockWidth(games[displayedGames[index]])));
                Console.WriteLine();

                for (int index = first; index < last; index++)
                {
                    int gameIndex = displayedGames[index];
                    Console.Write($"Live cells: {liveCounts[gameIndex]}".PadRight(GetGameBlockWidth(games[gameIndex])));
                }
                Console.WriteLine();

                for (int index = first; index < last; index++)
                {
                    int gameIndex = displayedGames[index];
                    Console.Write($"Amplitude: {amplitudes[gameIndex]}".PadRight(GetGameBlockWidth(games[gameIndex])));
                }
                Console.WriteLine();

                for (int index = first; index < last; index++)
                {
                    int gameIndex = displayedGames[index];
                    string status = deadGames[gameIndex] ? $"FINISHED ({deadGenerations[gameIndex]})" : "ACTIVE";
                    Console.Write(status.PadRight(GetGameBlockWidth(games[gameIndex])));
                }
                Console.WriteLine();
                Console.WriteLine();
            }

            Console.WriteLine($"{cellStyle.DeadSymbol}: dead | {cellStyle.JustDiedSymbol}: just died | {cellStyle.JustBornSymbol}: just born | {cellStyle.AliveSymbol}: alive");
            Console.WriteLine($"P: {(paused ? "resume" : "pause")} | V: choose games | S: save all games | L: load game | Esc: main menu");
            if (!string.IsNullOrEmpty(message))
                Console.WriteLine(message);
        }

        private List<int> ChooseDisplayedGames(List<Cell[,]> games, List<int> currentSelection, bool[] deadGames, int[] liveCounts, int generation)
        {
            var selected = new HashSet<int>(currentSelection);
            int cursor = currentSelection.Count > 0 ? currentSelection[0] : 0;
            int firstVisible = 0;
            int visibleRows = Math.Max(5, Math.Min(20, Console.WindowHeight - 6));

            while (true)
            {
                ClearConsole();
                Console.WriteLine("Choose games to display:");
                Console.WriteLine("Up/Down: move | Space: select | Enter: confirm | Esc: cancel");
                Console.WriteLine($"Selected: {selected.Count}/{MaxDisplayedGames}");
                Console.WriteLine();

                if (cursor < firstVisible)
                    firstVisible = cursor;
                if (cursor >= firstVisible + visibleRows)
                    firstVisible = cursor - visibleRows + 1;

                int lastVisible = Math.Min(firstVisible + visibleRows, games.Count);
                for (int index = firstVisible; index < lastVisible; index++)
                {
                    bool focused = index == cursor;
                    bool isSelected = selected.Contains(index);
                    string status = deadGames[index] ? "FINISHED" : "ACTIVE";
                    string line = $"{(isSelected ? "[X]" : "[ ]")} Game {index + 1}, Generation: {generation}, Live cells: {liveCounts[index]}, {status}";

                    if (focused)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkGray;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }
                    else
                    {
                        Console.ForegroundColor = deadGames[index] ? ConsoleColor.Red : ConsoleColor.Green;
                    }

                    Console.WriteLine($"{(focused ? ">" : " ")} {line}");
                    Console.ResetColor();
                }

                ConsoleKey key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.Escape:
                        return currentSelection;
                    case ConsoleKey.Enter:
                        return selected.Count == 0 ? currentSelection : selected.OrderBy(index => index).ToList();
                    case ConsoleKey.UpArrow:
                        cursor = cursor == 0 ? games.Count - 1 : cursor - 1;
                        break;
                    case ConsoleKey.DownArrow:
                        cursor = cursor == games.Count - 1 ? 0 : cursor + 1;
                        break;
                    case ConsoleKey.Spacebar:
                        if (selected.Contains(cursor))
                            selected.Remove(cursor);
                        else
                        {
                            if (selected.Count == MaxDisplayedGames)
                                selected.Remove(selected.First());
                            selected.Add(cursor);
                        }
                        break;
                }
            }
        }

        private void ClearConsole()
        {
            try
            {
                Console.Write("\u001b[2J\u001b[3J\u001b[H");
                Console.Out.Flush();
            }
            catch (IOException)
            {
                Console.Clear();
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.Clear();
            }
        }

        private int GetGameBlockWidth(Cell[,] game)
        {
            return game.GetLength(1) * 4;
        }

        private GridDataobj CreateGameData(Cell[,] grid, int generation)
        {
            var currentGrid = new CellStatus[grid.GetLength(0), grid.GetLength(1)];
            for (int row = 0; row < grid.GetLength(0); row++)
            {
                for (int column = 0; column < grid.GetLength(1); column++)
                    currentGrid[row, column] = new CellStatus(grid[row, column].IsAlive) { Previous = grid[row, column].WasAlive };
            }

            return new GridDataobj(currentGrid)
            {
                CurrentGeneration = generation
            };
        }

        private Cell[,] ConvertToCells(CellStatus[,] statusGrid)
        {
            Cell[,] grid = new Cell[statusGrid.GetLength(0), statusGrid.GetLength(1)];
            for (int row = 0; row < statusGrid.GetLength(0); row++)
            {
                for (int column = 0; column < statusGrid.GetLength(1); column++)
                    grid[row, column] = new Cell(statusGrid[row, column].Current, statusGrid[row, column].Previous);
            }
            return grid;
        }

    }
}
