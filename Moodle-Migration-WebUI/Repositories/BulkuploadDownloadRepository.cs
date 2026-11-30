using Dapper;
using Moodle_Migration_WebUI.Interfaces;
using Moodle_Migration_WebUI.Models;
using System.Data;

namespace Moodle_Migration_WebUI.Repositories
{
    public class BulkuploadDownloadRepository(IDbConnection dbConnection)
        : IBulkuploadDownloadRepository
    {
        public async Task<List<ElfhBulkUploadReport>> GetBulkUploadReportAsync(
            int bulkUploadId,
            CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bulkUploadId", bulkUploadId, DbType.Int32);

            var command = new CommandDefinition(
                commandText: "dbo.proc_BulkUploadEnrolmentReportWithUserId",
                parameters: parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 180,
                cancellationToken: cancellationToken);

            var result = await dbConnection.QueryAsync<ElfhBulkUploadReport>(command);

            return result.ToList();
        }
    }
}