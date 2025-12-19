using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace RagChatApi.Utils
{
    public static class ClaimsExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(id)) throw new Exception("Missing user id claim");
            return Guid.Parse(id);
        }
    }
}
