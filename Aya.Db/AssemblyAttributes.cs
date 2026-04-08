using Aya.Contract.Models;
using Nestor.Db.LiteDb.Models;

[assembly: LiteDb(typeof(FileEntity), nameof(FileEntity.Id), false)]
[assembly: LiteDbSourceEntity(typeof(FileEntity), nameof(FileEntity.Id))]
