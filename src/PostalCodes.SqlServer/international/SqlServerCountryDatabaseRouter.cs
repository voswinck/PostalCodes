using System.Data;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class SqlServerCountryDatabaseRouter
{
    private readonly string _controlConnectionString;

    public SqlServerCountryDatabaseRouter(string controlConnectionString)
    {
        if (string.IsNullOrWhiteSpace(controlConnectionString))
            throw new ArgumentException(
                "A SQL Server control connection string is required.",
                nameof(controlConnectionString));
        _controlConnectionString = controlConnectionString;
    }

    public async Task<string> EnsureCountryDatabaseAsync(
        string countryIso,
        CancellationToken cancellationToken)
    {
        var database = DatabaseNameForCountry(countryIso);
        var master = ConnectionForDatabase("master");
        await using (var connection = new SqlConnection(master))
        {
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(
                $"""
                 IF DB_ID(N'{database}') IS NULL
                     EXEC(N'CREATE DATABASE [{database}]');
                 """,
                connection)
            {
                CommandTimeout = 180
            };
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        var countryConnection = ConnectionForDatabase(database);
        await using (var repository =
                     new SqlServerIngestionRepository(countryConnection))
        {
            await repository.InitializeAsync(cancellationToken);
        }

        await EnsureControlSchemaAsync(cancellationToken);
        await using (var connection = new SqlConnection(_controlConnectionString))
        {
            await connection.OpenAsync(cancellationToken);
            await using var register = new SqlCommand(
                """
                MERGE ingest.CountryDatabase AS target
                USING (SELECT @CountryIso, @DatabaseName) AS source(CountryIso, DatabaseName)
                ON target.CountryIso = source.CountryIso
                WHEN MATCHED THEN UPDATE SET
                    DatabaseName = source.DatabaseName,
                    IsActive = 1,
                    UpdatedAtUtc = SYSUTCDATETIME()
                WHEN NOT MATCHED THEN INSERT (CountryIso, DatabaseName, IsActive)
                    VALUES (source.CountryIso, source.DatabaseName, 1);
                """,
                connection);
            register.Parameters.Add("@CountryIso", SqlDbType.Char, 2).Value =
                countryIso.ToUpperInvariant();
            register.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 128).Value =
                database;
            await register.ExecuteNonQueryAsync(cancellationToken);
        }

        return countryConnection;
    }

    public async Task RebuildGlobalViewAsync(CancellationToken cancellationToken)
    {
        await EnsureControlSchemaAsync(cancellationToken);
        string[] databases;
        await using (var connection = new SqlConnection(_controlConnectionString))
        {
            await connection.OpenAsync(cancellationToken);
            await using var read = new SqlCommand(
                """
                SELECT DatabaseName
                FROM ingest.CountryDatabase
                WHERE IsActive = 1
                ORDER BY CountryIso;
                """,
                connection);
            var names = new List<string>();
            await using var reader = await read.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                names.Add(reader.GetString(0));
            databases = names.ToArray();
        }

        await using (var connection = new SqlConnection(_controlConnectionString))
        {
            await connection.OpenAsync(cancellationToken);
            var union = databases.Length == 0
                ? """
                  SELECT TOP (0) *
                  FROM geo.vwPostalCode
                  """
                : string.Join(
                    "\nUNION ALL\n",
                    databases.Select(database =>
                        $"SELECT * FROM [{database.Replace("]", "]]")}].geo.vwPostalCode"));
            await using var create = new SqlCommand(
                """
                IF OBJECT_ID(N'geo.vwGlobalPostalCode', N'V') IS NULL
                    EXEC(N'CREATE VIEW geo.vwGlobalPostalCode AS SELECT 1 AS Placeholder;');
                """,
                connection);
            await create.ExecuteNonQueryAsync(cancellationToken);
            await using var alter = new SqlCommand(
                $"ALTER VIEW geo.vwGlobalPostalCode AS\n{union};",
                connection)
            {
                CommandTimeout = 600
            };
            await alter.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    public async Task FinalizeCountryIndexesAsync(
        string countryIso,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(
            ConnectionForDatabase(DatabaseNameForCountry(countryIso)));
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            IF NOT EXISTS
            (
                SELECT 1 FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'geo.PostalCodeObservation')
                  AND name = N'CX_PostalCodeObservation_Analytics'
            )
                CREATE COLUMNSTORE INDEX CX_PostalCodeObservation_Analytics
                ON geo.PostalCodeObservation
                    (CountryIso, PostalCodeNormalized, SourceId, City, StateIso,
                     Latitude, Longitude, StatKey, Population, RetrievedAtUtc);
            """,
            connection)
        {
            CommandTimeout = 1_800
        };
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public static string DatabaseNameForCountry(string countryIso)
    {
        if (string.IsNullOrWhiteSpace(countryIso)
            || countryIso.Length != 2
            || countryIso.Any(character => !char.IsAsciiLetter(character)))
            throw new ArgumentException(
                "A two-letter ASCII country code is required.",
                nameof(countryIso));
        return $"PostalCodes_{countryIso.ToUpperInvariant()}";
    }

    private string ConnectionForDatabase(string database)
    {
        var builder = new SqlConnectionStringBuilder(_controlConnectionString)
        {
            InitialCatalog = database
        };
        return builder.ConnectionString;
    }

    private async Task EnsureControlSchemaAsync(CancellationToken cancellationToken)
    {
        await using var repository =
            new SqlServerIngestionRepository(_controlConnectionString);
        await repository.InitializeAsync(cancellationToken);
    }
}
