using GameOfLife.Data;

namespace GameOfLife.Services
{
    public interface IGameLogic
    {
        Cell[,] CreateRandomGrid(int size);
        Cell[,] GetNextGeneration(Cell[,] grid);
        int CountLiveCells(Cell[,] grid);
        void UpdateGames(List<Cell[,]> games, int generation, int[] liveCounts, int[] amplitudes, bool[] deadGames, int[] deadGenerations);
    }
}

