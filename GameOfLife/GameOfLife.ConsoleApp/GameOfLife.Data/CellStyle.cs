namespace GameOfLife.Data
{
    public class CellStyle
    {
        public string DeadSymbol { get; set; } = "░░";
        public string JustDiedSymbol { get; set; } = "▒▒";
        public string JustBornSymbol { get; set; } = "▓▓";
        public string AliveSymbol { get; set; } = "██";
    }
}