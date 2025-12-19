using Microsoft.Extensions.Caching.Memory;
using RagChatApi.Models;

namespace RagChatApi.Services
{
    public interface IGuestChatService
    {
        int MaxMessages { get; }
        int Count(string guestId);
        List<ChatMessageDto> GetHistory(string guestId);
        void Add(string guestId, string role, string content);
        void Clear(string guestId);
        Guid GetOrCreateGuestScopeChatId(string guestId);
    }

    public class GuestChatService: IGuestChatService
    {
        private readonly IMemoryCache _cache;
        private readonly int _max;
        private readonly TimeSpan _ttl;

        public int MaxMessages => _max;

        public GuestChatService(IMemoryCache cache, IConfiguration cfg)
        {
            _cache = cache;
            _max = cfg.GetValue("Guest:MaxMessages", 10);
            _ttl = TimeSpan.FromMinutes(cfg.GetValue("Guest:TtlMinutes", 30));
        }

        public Guid GetOrCreateGuestScopeChatId(string guestId)
        {
            return _cache.GetOrCreate(ScopeKey(guestId), entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = _ttl;
                return Guid.NewGuid();
            });
        }

        public int Count(string guestId) => GetList(guestId).Count;
        public List<ChatMessageDto> GetHistory(string guestId) => GetList(guestId).ToList();

        public void Add(string guestId, string role, string content)
        {
            var list = GetList(guestId);
            list.Add(new ChatMessageDto
            {
                Id = 0,
                ChatId = Guid.Empty,
                Role = role,
                Content = content,
                CreatedAt = DateTime.UtcNow
            });
        }

        public void Clear(string guestId)
        {
            _cache.Remove(ListKey(guestId));
            _cache.Remove(ScopeKey(guestId));
        }

        private List<ChatMessageDto> GetList(string guestId)
        {
            return _cache.GetOrCreate(ListKey(guestId), entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = _ttl;
                return new List<ChatMessageDto>();
            })!;
        }

        private static string ListKey(string guestId) => $"guest:list:{guestId}";
        private static string ScopeKey(string guestId) => $"guest:scope:{guestId}";
    }
}
