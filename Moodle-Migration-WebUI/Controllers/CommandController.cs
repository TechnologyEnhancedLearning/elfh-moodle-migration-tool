
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Moodle_Migration_WebUI.Hubs;
using Moodle_Migration_WebUI.Interfaces;
using Moodle_Migration_WebUI.Repositories;

namespace Moodle_Migration_WebUI.Controllers
{
    public class CommandController : Controller
    {
        private readonly ICommandService _commandService;
        private readonly IHubContext<StatusHub> _hubContext;
        private readonly LoggingDBContext _context;

        public CommandController(
            ICommandService commandService,
            IHubContext<StatusHub> hubContext,
            LoggingDBContext context)
        {
            _commandService = commandService;
            _hubContext = hubContext;
            _context = context;
        }

        public IActionResult Index()
        {
            LoadInstances();

            ViewBag.Operation = "Migration";

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Execute(
            string command,
            string operation = "Migration",
            int? instanceId = null)
        {
            // Preserve the selected tab.
            ViewBag.Operation = operation;

            LoadInstances();

            string currentUser = User.Identity?.Name ?? string.Empty;

            // Validate command input.
            if (string.IsNullOrWhiteSpace(command))
            {
                if (operation == "Report")
                    return BadRequest("Please enter a report command.");

                ViewBag.Result = "Please enter a command.";
                return View("Index");
            }

            // A Moodle instance is required only for migration.
            if (operation == "Migration" && !instanceId.HasValue)
            {
                ViewBag.Result = "Please select a Moodle instance.";
                return View("Index");
            }

            try
            {
                await SendStatusAsync(currentUser, "Starting...");

                await SendStatusAsync(
                    currentUser,
                    operation == "Report"
                        ? "Generating bulk upload report..."
                        : "Processing migration...");

                // Execute the command through the existing CommandService.
                var result = await _commandService.ExecuteCommand(
                    command,
                    instanceId ?? 0);

                // Handle report operation.
                if (operation == "Report")
                {
                    // Check whether a valid CSV file was generated.
                    if (!string.IsNullOrWhiteSpace(result) &&
                        System.IO.File.Exists(result))
                    {
                        await SendStatusAsync(
                            currentUser,
                            "Report generated successfully.");

                        string fileName = Path.GetFileName(result);

                        // Return CSV file directly to the browser.
                        return PhysicalFile(
                            result,
                            "text/csv",
                            fileName);
                    }

                    // Report generation failed or validation failed.
                    string errorMessage = string.IsNullOrWhiteSpace(result)
                        ? "Unable to generate bulk upload report."
                        : result;

                    await SendStatusAsync(
                        currentUser,
                        $"Report generation failed: {errorMessage}");

                    // Return HTTP 400 instead of returning the Razor view.
                    return BadRequest(errorMessage);
                }

                // Handle normal migration operation.
                ViewBag.Result = result;

                await SendStatusAsync(currentUser, "Completed.");

                return View("Index");
            }
            catch (Exception ex)
            {
                string errorMessage =
                    $"An error occurred while executing the command: {ex.Message}";

                await SendStatusAsync(
                    currentUser,
                    operation == "Report"
                        ? $"Report generation failed: {ex.Message}"
                        : "Execution failed.");

                // For report requests, return an error response.
                if (operation == "Report")
                {
                    return BadRequest(errorMessage);
                }

                // For migration, display the error in the existing Razor view.
                ViewBag.Result = errorMessage;

                return View("Index");
            }
        }


        private void LoadInstances()
        {
            ViewBag.Instances = _context.MoodleInstances
                .Where(x => x.IsActive)
                .ToList();
        }

        private async Task SendStatusAsync(
            string user,
            string message)
        {
            if (!string.IsNullOrWhiteSpace(user))
            {
                await _hubContext.Clients
                    .User(user)
                    .SendAsync("ReceiveStatus", message);
            }
        }
    }
}
