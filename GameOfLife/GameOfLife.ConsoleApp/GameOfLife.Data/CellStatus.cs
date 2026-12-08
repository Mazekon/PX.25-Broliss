namespace GameOfLife.Data
{
    public class CellStatus
    {
        public bool Current { get; set; }

        public CellStatus(bool current = false)
        {
            Current = current;
        }

    }
}
