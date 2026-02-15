using educationalProject2.Models;

namespace educationalProject2.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}
