namespace educationalProject2.Models
{
    public enum CellStatus
    {
        None,
        Miss,
        Shot
    }
    public class Cell
    {
        public int Id { get; set; }
        public int PosX {  get; set; }
        public int PosY { get; set; }
        public CellStatus CellStatus { get; set; } = CellStatus.None;
        public int ShieldId { get; set; }
        public Shield? Shield { get; set; }
    }
}
