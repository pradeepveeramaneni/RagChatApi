using DocumentFormat.OpenXml.Office.Word;
using Npgsql;
using RagChatApi.Models;

namespace RagChatApi.Data
{
    public interface IChatMessageRepository
    {
        Task<List<ChatMessageDto>> GetRecentAsync(Guid chatId, int limit, CancellationToken ct = default);
        Task<List<ChatMessageDto>> GetAllAsync(Guid chatId, CancellationToken ct = default);
        Task SaveAsync(Guid chatId, string role, string content, CancellationToken ct = default);
    }
    public class ChatMessageRepository : IChatMessageRepository
    {
        private readonly Db _db;
        public ChatMessageRepository(Db db) => _db = db;

        public async Task<List<ChatMessageDto>> GetRecentAsync(Guid chatId, int limit, CancellationToken ct = default)
        {
            var list = new List<ChatMessageDto>();
            await using var conn = await _db.OpenAsync(ct);

            await using var cmd = new NpgsqlCommand(@"
                        SELECT id, chat_id, role, content, created_at
                        FROM chat_messages
                        WHERE chat_id = @c
                        ORDER BY created_at DESC
                        LIMIT @l;", conn);

            cmd.Parameters.AddWithValue("c", chatId);
            cmd.Parameters.AddWithValue("l", limit);

            await using var r = await cmd.ExecuteReaderAsync(ct);
            while (await r.ReadAsync(ct))
            {
                list.Add(new ChatMessageDto
                {
                    Id = r.GetInt64(0),
                    ChatId = r.GetGuid(1),
                    Role = r.GetString(2),
                    Content = r.GetString(3),
                    CreatedAt = r.GetDateTime(4)
                });
            }

            list.Reverse();
            return list;
        }


        public async Task<List<ChatMessageDto>> GetAllAsync(Guid chatId, CancellationToken ct = default)
        {
            var list = new List<ChatMessageDto>();
            await using var conn = await _db.OpenAsync(ct);

            await using var cmd = new NpgsqlCommand(@"
                                    SELECT id, chat_id, role, content, created_at
                                    FROM chat_messages
                                    WHERE chat_id = @c
                                    ORDER BY created_at ASC;", conn);

            cmd.Parameters.AddWithValue("c", chatId);

            await using var r = await cmd.ExecuteReaderAsync(ct);
            while (await r.ReadAsync(ct))
            {
                list.Add(new ChatMessageDto
                {
                    Id = r.GetInt64(0),
                    ChatId = r.GetGuid(1),
                    Role = r.GetString(2),
                    Content = r.GetString(3),
                    CreatedAt = r.GetDateTime(4)
                });
            }
            return list;
        }

        public async Task SaveAsync(Guid chatId, string role, string content, CancellationToken ct = default)
        {
            await using var conn = await _db.OpenAsync(ct);
            await using var cmd = new NpgsqlCommand(@"
                                    INSERT INTO chat_messages(chat_id, role, content)
                                    VALUES(@c, @r, @m);", conn);

            cmd.Parameters.AddWithValue("c", chatId);
            cmd.Parameters.AddWithValue("r", role);
            cmd.Parameters.AddWithValue("m", content);

            await cmd.ExecuteNonQueryAsync(ct);
        }
    }

}
