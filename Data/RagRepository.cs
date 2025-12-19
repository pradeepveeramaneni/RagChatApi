using Npgsql;
using Pgvector;

namespace RagChatApi.Data
{
    public record VectorHit(Guid DocumentId, int ChunkIndex, string Content, double Distance);

    public interface IRagRepository
    {
        Task EnsureSchema(CancellationToken ct = default);
        Task<Guid> InsertDocumentWithChunksAsync(Guid chatId, string fileName, List<(string chunk, float[] embedding)> chunks, CancellationToken ct = default);
        Task<List<VectorHit>> SearchAsync(Guid chatId, float[] queryEmbedding, int topK, CancellationToken ct = default);
        Task<int> MoveDocumentsToChatAsync(Guid fromChatId, Guid toChatId, CancellationToken ct = default);
    }

    public class RagRepository : IRagRepository
    {
        private readonly Db _db;
        public RagRepository(Db db) => _db = db;

        public async Task EnsureSchema(CancellationToken ct = default)
        { 
            await using var con = await _db.OpenAsync(ct);
            using (var cmd = new NpgsqlCommand("CREATE EXTENSION IF NOT EXISTS vector;", con))
            {
                await cmd.ExecuteNonQueryAsync();
            }

            string sql = @"
                            CREATE TABLE IF NOT EXISTS documents(
                                id uuid PRIMARY KEY,
                                file_name text,
                                uploaded_at timestamptz default now()
                            );

                            CREATE TABLE IF NOT EXISTS chunks(
                                id uuid PRIMARY KEY,
                                document_id uuid REFERENCES documents(id),
                                chunk_index int,
                                content text,
                                embedding vector(384)
                            );

                            CREATE INDEX IF NOT EXISTS idx_chunks_vector
                            ON chunks USING hnsw (embedding vector_cosine_ops);
                            ";

            using (var cmd = new NpgsqlCommand(sql, con))
            {
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<Guid> InsertDocumentWithChunksAsync(Guid chatId, string fileName, List<(string chunk, float[] embedding)> chunks, CancellationToken ct = default)
        {

            var docId = Guid.NewGuid();
            await using var con = await _db.OpenAsync(ct);

            await using var tx = await con.BeginTransactionAsync(ct);
            try
            {
                await using (var cmd = new NpgsqlCommand(
         "INSERT INTO documents(id, chat_id, file_name) VALUES(@id, @chat, @fn)", con, tx))
                {
                    cmd.Parameters.AddWithValue("id", docId);
                    cmd.Parameters.AddWithValue("chat", chatId);
                    cmd.Parameters.AddWithValue("fn", fileName);

                    await cmd.ExecuteNonQueryAsync(ct);
                }

                int index = 0;
                foreach (var (chunk, emb) in chunks)
                {
                    await using (var cmd = new NpgsqlCommand(
                         @"INSERT INTO document_chunks(id, document_id, chunk_index, content, embedding) 
          VALUES(@id, @doc, @i, @c, @e)", con, tx))
                    {
                        cmd.Parameters.AddWithValue("id", Guid.NewGuid());
                        cmd.Parameters.AddWithValue("doc", docId);
                        cmd.Parameters.AddWithValue("i", index++);
                        cmd.Parameters.AddWithValue("c", chunk);

                        cmd.Parameters.AddWithValue("e", new Vector(emb));

                        await cmd.ExecuteNonQueryAsync(ct);
                    }
                }
                await tx.CommitAsync(ct);
                return docId;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
        public async Task<List<VectorHit>> SearchAsync(Guid chatId, float[] qEmb, int topK, CancellationToken ct = default)
        {
            var list = new List<VectorHit>();
            await using var con = await _db.OpenAsync(ct);

            const string sql = @"
                        SELECT dc.document_id, dc.chunk_index, dc.content, (dc.embedding <-> @q) AS dist
                        FROM document_chunks dc
                        JOIN documents d ON d.id = dc.document_id
                        WHERE d.chat_id = @chat
                        ORDER BY dc.embedding <-> @q
                        LIMIT @k;
                        ";

            await using var cmd = new NpgsqlCommand(sql, con);
            cmd.Parameters.AddWithValue("q", new Vector(qEmb));
            cmd.Parameters.AddWithValue("chat", chatId);
            cmd.Parameters.AddWithValue("k", topK);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(new VectorHit(
                 reader.GetGuid(0),
                 reader.GetInt32(1),
                 reader.GetString(2),
                 reader.GetDouble(3)
             ));
            }

            return list;
        }


        public async Task<int> MoveDocumentsToChatAsync(Guid fromChatId, Guid toChatId, CancellationToken ct = default)
        {
            await using var conn = await _db.OpenAsync(ct);
            await using var cmd = new NpgsqlCommand(@"
                                                    UPDATE documents
                                                    SET chat_id = @to
                                                    WHERE chat_id = @from;", conn);

            cmd.Parameters.AddWithValue("to", toChatId);
            cmd.Parameters.AddWithValue("from", fromChatId);

            return await cmd.ExecuteNonQueryAsync(ct);
        }
    }
}
