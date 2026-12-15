namespace GameOfLife.Data
{
    public class Cell
    {
        public bool IsAlive { get; set; }
        public bool WasAlive { get; set; }

        public CellState State => (WasAlive, IsAlive) switch
        {
            (false, true) => CellState.JustBorn,
            (true, false) => CellState.JustDied,
            (true, true) => CellState.Alive,
            (false, false) => CellState.Dead
        };

        public Cell(bool isAlive = false, bool? wasAlive = null)
        {
            IsAlive = isAlive;
            WasAlive = wasAlive ?? isAlive;
        }
    }
}