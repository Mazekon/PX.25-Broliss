using GameOfLife.Data;

namespace GameOfLife.Services
{
    public class CellService
    {
        public string GetSymbol(Cell cell, CellStyle style)
        {
            // Беру символ из оформления по состоянию клетки.
            return cell.IsAlive ? style.AliveSymbol : style.DeadSymbol;
        }
    }
}