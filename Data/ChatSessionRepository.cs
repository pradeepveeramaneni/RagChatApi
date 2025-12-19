using Npgsql;
using RagChatApi.Models;

namespace RagChatApi.Data
{
    public interface IChatSessionRepository
    {
        Task<Guid> CreateAsync(Guid userId, string? title = null, CancellationToken ct = default);
        Task<List<ChatSessionDto>> ListAsync(Guid userId, CancellationToken ct = default);
        Task<bool> BelongsToUserAsync(Guid chatId, Guid userId, CancellationToken ct = default);
        Task SetTitleIfDefaultAsync(Guid chatId, string title, CancellationToken ct = default);
    }

    public class ChatSessionRepository: IChatSessionRepository
    {
        private readonly Db _db;
        public ChatSessionRepository(Db db) => _db = db;

        public async Task<Guid> CreateAsync(Guid userId, string? title = null, CancellationToken ct = default)
        {
            var chatId = Guid.NewGuid();
            await using var conn = await _db.OpenAsync(ct);

            await using var cmd = new NpgsqlCommand(
                "INSERT INTO chat_sessions(id, user_id, title) VALUES(@id, @u, @t)", conn);

            cmd.Parameters.AddWithValue("id", chatId);
            cmd.Parameters.AddWithValue("u", userId);
            cmd.Parameters.AddWithValue("t", title ?? "New Chat");

            await cmd.ExecuteNonQueryAsync(ct);
            return chatId;
        }

        public async Task<List<ChatSessionDto>> ListAsync(Guid userId, CancellationToken ct = default)
        {
            var list = new List<ChatSessionDto>();
            await using var conn = await _db.OpenAsync(ct);

            await using var cmd = new NpgsqlCommand(@"
                                    SELECT id, title, created_at
                                    FROM chat_sessions
                                    WHERE user_id = @u
                                    ORDER BY created_at DESC;", conn);
            cmd.Parameters.AddWithValue("u", userId);

            await using var r = await cmd.ExecuteReaderAsync(ct);
            while (await r.ReadAsync(ct))
            {
                list.Add(new ChatSessionDto
                {
                    Id = r.GetGuid(0),
                    Title = r.GetString(1),
                    CreatedAt = r.GetDateTime(2)
                });
            }
            return list;
        }

        public async Task<bool> BelongsToUserAsync(Guid chatId, Guid userId, CancellationToken ct = default)
        {
            await using var conn = await _db.OpenAsync(ct);
            await using var cmd = new NpgsqlCommand(
                "SELECT 1 FROM chat_sessions WHERE id=@c AND user_id=@u", conn);

            cmd.Parameters.AddWithValue("c", chatId);
            cmd.Parameters.AddWithValue("u", userId);

            return (await cmd.ExecuteScalarAsync(ct)) != null;
        }

        public async Task SetTitleIfDefaultAsync(Guid chatId, string title, CancellationToken ct = default)
        {
            await using var conn = await _db.OpenAsync(ct);
            await using var cmd = new NpgsqlCommand(@"
                                        UPDATE chat_sessions
                                        SET title = @t
                                        WHERE id = @c AND title = 'New Chat';", conn);

            cmd.Parameters.AddWithValue("t", title);
            cmd.Parameters.AddWithValue("c", chatId);

            await cmd.ExecuteNonQueryAsync(ct);
        }


    }
}
