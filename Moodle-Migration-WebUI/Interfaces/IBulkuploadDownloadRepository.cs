using Moodle_Migration_WebUI.Models;

namespace Moodle_Migration_WebUI.Interfaces
{
    public interface IBulkuploadDownloadRepository
    {
        Task<List<ElfhBulkUploadReport>> GetBulkUploadReportAsync(int bulkUploadId,CancellationToken cancellationToken = default);
    }
}
