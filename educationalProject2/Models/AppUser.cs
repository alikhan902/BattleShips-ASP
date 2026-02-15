using Microsoft.AspNetCore.Identity;

namespace educationalProject2.Models
{
    public class AppUser : IdentityUser
    {
        public List<GameRoom> GameRooms { get; set; } = new List<GameRoom>();
        public List<Shield> Shields { get; set; } = new List<Shield>();
    }
}
