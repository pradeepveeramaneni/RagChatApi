using Npgsql;

namespace RagChatApi.Data
{
    public class Db
    {
        private readonly string _cs;

        public Db(IConfiguration config)
        {
            _cs = config.GetConnectionString("Postgres")
                  ?? throw new Exception("ConnectionStrings:Postgres missing");
        }

        public async Task<NpgsqlConnection> OpenAsync(CancellationToken ct = default)
        {
            var dsb = new NpgsqlDataSourceBuilder(_cs);
            dsb.UseVector();
            var ds = dsb.Build();

            var conn = await ds.OpenConnectionAsync(ct);
            conn.ReloadTypes();
            return conn;
        }

    }
}
