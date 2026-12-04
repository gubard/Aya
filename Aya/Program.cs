using System.Collections.Frozen;
using Aya.Contract.Helpers;
using Aya.Contract.Models;
using Aya.Contract.Services;
using Aya.Db.Services;
using Nestor.Db.Helpers;
using Nestor.Db.LiteDb.Helpers;
using Nestor.Db.Models;
using Zeus.Helpers;

DefaultBsonDocument.AddDefaultBsonDocument(
    nameof(FileEntity),
    i => new FileEntity { Id = i }.ToBsonDocument()
);

var key = 0;
var migration = new Dictionary<int, SqlQuery>();

foreach (var (_, value) in SqliteMigration.Migrations)
{
    migration.Add(++key, value);
}

foreach (var (_, value) in AyaMigration.Migrations)
{
    migration.Add(++key, value);
}

foreach (var (_, value) in IdempotenceMigration.Migrations)
{
    migration.Add(++key, value);
}

await WebApplication
    .CreateBuilder(args)
    .CreateAndRunZeusApp<
        IFileSystemService,
        FileSystemAdoDbService,
        AyaGetRequest,
        AyaPostRequest,
        AyaGetResponse,
        AyaPostResponse
    >(
        migration.ToFrozenDictionary(),
        "Aya",
        builder => builder.Services.AddSingleton(AyaJsonContext.Default.Options)
    );
