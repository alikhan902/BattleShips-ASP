namespace educationalProject2.Models
{
    public class GameRoom
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        public List<Shield> Shields{ get; set; } = new List<Shield>();
    }
}
