using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using polizas_api.Datos;

namespace PruebasXUnit.Utilidades
{
    public sealed class SqliteDbUtilidades : IAsyncDisposable
    {
        private readonly SqliteConnection connection;

        public ApplicationDbContext Context { get; }

        private SqliteDbUtilidades(
            SqliteConnection connection,
            ApplicationDbContext context)
        {
            this.connection = connection;
            Context = context;
        }

        public static async Task<SqliteDbUtilidades> CreateAsync()
        {
            // 1. Crear la conexión SQLite en memoria
            var connection = new SqliteConnection(
                "Data Source=:memory:");

            await connection.OpenAsync();

            // 2. Configurar Entity Framework
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            // 3. Crear el contexto
            var context = new ApplicationDbContext(options);

            // 4. Crear las tablas
            await context.Database.EnsureCreatedAsync();

            return new SqliteDbUtilidades(connection, context);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
