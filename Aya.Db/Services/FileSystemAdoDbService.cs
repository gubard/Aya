using System.Runtime.CompilerServices;
using Aya.Contract.Helpers;
using Aya.Contract.Models;
using Aya.Contract.Services;
using Gaia.Helpers;
using Gaia.Models;
using Microsoft.Extensions.Logging;
using Nestor.Db.Helpers;
using Nestor.Db.Services;

namespace Aya.Db.Services;

public sealed class FileSystemAdoDbService
    : AdoDbService<AyaGetRequest, AyaPostRequest, AyaGetResponse, AyaPostResponse>,
        IFileSystemDbService,
        IFileSystemDbCache
{
    public FileSystemAdoDbService(IAdoDatabaseFactory factory, ILoggerFactory logger)
        : base(factory, logger.CreateLogger<FileSystemAdoDbService>()) { }

    public override ConfiguredValueTaskAwaitable<Result<AyaGetResponse>> GetAsync(
        AyaGetRequest request,
        CancellationToken ct
    )
    {
        return GetCore(request, ct).ConfigureAwait(false);
    }

    public ConfiguredValueTaskAwaitable UpdateAsync(AyaPostRequest source, CancellationToken ct)
    {
        return UpdateCore(source, ct).ConfigureAwait(false);
    }

    public ConfiguredValueTaskAwaitable UpdateAsync(AyaGetResponse source, CancellationToken ct)
    {
        return TaskHelper.ConfiguredCompletedTask;
    }

    protected override ConfiguredValueTaskAwaitable ExecuteAsync(
        Guid idempotentId,
        AyaPostResponse response,
        AyaPostRequest request,
        CancellationToken ct
    )
    {
        return ExecuteCore(request, ct).ConfigureAwait(false);
    }

    private async ValueTask ExecuteCore(AyaPostRequest request, CancellationToken ct)
    {
        var creates = request.CreateFiles.Select(x => x.ToFileEntity()).ToArray();
        var database = await Factory.CreateAsync(ct);

        await database.ExecuteAsync(
            async command =>
            {
                if (creates.Length > 0)
                {
                    await command.ExecuteNonQueryAsync(creates.CreateInsertQuery(), ct);
                }

                if (request.DeleteIds.Length > 0)
                {
                    await command.ExecuteNonQueryAsync(
                        request.DeleteIds.CreateDeleteFilesQuery(),
                        ct
                    );
                }
            },
            ct
        );
    }

    private async ValueTask<Result<AyaGetResponse>> GetCore(
        AyaGetRequest request,
        CancellationToken ct
    )
    {
        var response = new AyaGetResponse();
        var database = await Factory.CreateAsync(ct);

        return await database.ExecuteAsync(
            async command =>
            {
                if (request.IsGetFiles)
                {
                    var files = await command
                        .ReadFilesAsync(FilesExt.SelectQuery, ct)
                        .ToArrayAsync();

                    response.Files = files.Select(x => x.ToFile()).ToArray();
                }

                return response;
            },
            ct
        );
    }

    private async ValueTask UpdateCore(AyaPostRequest source, CancellationToken ct)
    {
        await ExecuteAsync(Guid.NewGuid(), new(), source, ct);
    }
}
