using Microsoft.Data.SqlClient;
using Moodle_Migration_WebUI.Interfaces;
using Moodle_Migration_WebUI.Models;
using System.Globalization;
using System.Text;
namespace Moodle_Migration_WebUI.Services
{
    public class BulkuploadDownloadService : IBulkuploadDownloadService
    {
        private readonly IBulkuploadDownloadRepository _repository;
        private readonly string _outputDirectory;

        public BulkuploadDownloadService(
            IConfiguration configuration,
            IBulkuploadDownloadRepository repository)
        {
            _repository = repository;

            _outputDirectory =
                configuration["BulkUploadReport:OutputDirectory"]
                ?? Path.Combine(AppContext.BaseDirectory, "Reports");
        }
        public async Task<string> ProcessBulkuploadReport(string[] args)
        {
            string result = string.Empty;
            if (args.Length < 2)
            {
                result = "No report options specified!";
            }
            if (string.IsNullOrEmpty(result))
            {
                args = args.Skip(1).ToArray();
                var parameters = args.Skip(1).ToArray();

                switch (args![0])
                {
                    case "-d":
                    case "--download":
                        result = await GenerateBulkUploadReportAsync(parameters);
                        break;
                    default:
                        result = "Invalid report option!";
                        break;
                }
            }

            Console.Write(result);
            Console.WriteLine();
            return result;
        }

        public async Task<string> GenerateBulkUploadReportAsync(
    string[] parameters,
    CancellationToken cancellationToken = default)
        {
            if (parameters.Length == 0)
                return "No report data specified!";

            if (parameters.Length > 1)
                return "A single parameter in the format 'parameter=value' is required. (The parameter can be 'id')";

            var parts = parameters[0].Split('=', 2);

            if (parts.Length != 2 ||
                !parts[0].Equals("buid", StringComparison.OrdinalIgnoreCase))
            {
                return "Parameters must be in the format 'buid=value'.";
            }

            if (!int.TryParse(parts[1], out int bulkUploadId) || bulkUploadId <= 0)
            {
                return "Bulk upload ID must be greater than zero!";
            }

            // Retrieve report data through repository.
            var reportData = await _repository.GetBulkUploadReportAsync(
                bulkUploadId,
                cancellationToken);

            if (reportData.Count == 0)
                return $"No report data found for Bulk Upload ID: {bulkUploadId}.";

            Directory.CreateDirectory(_outputDirectory);

            string fileName =
                $"BulkUploadReport_{bulkUploadId}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            string filePath = Path.Combine(_outputDirectory, fileName);

            // Get model properties for CSV headers.
            var properties = typeof(ElfhBulkUploadReport).GetProperties();

            await using var fileStream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true);

            await using var writer = new StreamWriter(
                fileStream,
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

            // Write headers.
            await WriteCsvRowAsync(
                writer,
                properties.Select(p => p.Name),
                cancellationToken);

            // Write report data.
            foreach (var record in reportData)
            {
                var values = properties.Select(property =>
                {
                    var value = property.GetValue(record);

                    return value == null
                        ? string.Empty
                        : Convert.ToString(value, CultureInfo.InvariantCulture)
                            ?? string.Empty;
                });

                await WriteCsvRowAsync(writer, values, cancellationToken);
            }

            await writer.FlushAsync(cancellationToken);

            return filePath;
        }

        private static async Task WriteCsvRowAsync(
            StreamWriter writer,
            IEnumerable<string> values,
            CancellationToken cancellationToken)
        {
            string row = string.Join(
                ",",
                values.Select(EscapeCsvValue));

            await writer.WriteLineAsync(row.AsMemory(), cancellationToken);
        }

        private static string EscapeCsvValue(string? value)
        {
            value ??= string.Empty;

            // Escape double quotes by doubling them.
            value = value.Replace("\"", "\"\"");

            // Quote every field to safely handle commas, quotes and newlines.
            return $"\"{value}\"";
        }
    }
}
