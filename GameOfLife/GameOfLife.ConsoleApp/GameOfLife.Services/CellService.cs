using GameOfLife.Data;

namespace GameOfLife.Services
{
    public class CellService
    {
        public string GetSymbol(Cell cell, CellStyle style)
        {
            return cell.State switch
            {
                CellState.Dead => style.DeadSymbol,
                CellState.JustDied => style.JustDiedSymbol,
                CellState.JustBorn => style.JustBornSymbol,
                CellState.Alive => style.AliveSymbol,
                _ => throw new ArgumentOutOfRangeException(nameof(cell))
            };
        }
    }
}