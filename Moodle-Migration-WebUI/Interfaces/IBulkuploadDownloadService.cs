namespace Moodle_Migration_WebUI.Interfaces
{
    public interface IBulkuploadDownloadService
    {
        Task<string> ProcessBulkuploadReport(string[] args);
    }
}
