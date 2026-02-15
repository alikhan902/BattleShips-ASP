namespace educationalProject2.Models
{
    public enum ShieldCategory
    {
        PlyerShield,
        OpponentShield
    }
    public class Shield
    {
        public int Id { get; set; }
        public ShieldCategory ShieldCategory { get; set; }
        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
        public int GameRoomId { get; set; }

        public GameRoom? GameRoom { get; set; }
        public List<Cell> Cells { get; set; } = new List<Cell>();
    }
}
