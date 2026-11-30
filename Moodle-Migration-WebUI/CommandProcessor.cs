using System.Threading.Tasks;
using Moodle_Migration.Interfaces;
using Moodle_Migration.Services;
using Moodle_Migration_WebUI.Interfaces;

namespace Moodle_Migration_WebUI
{
    public class CommandProcessor:ICommandProcessor
    {
        private readonly IUserService userService;
        private readonly ICourseService courseService;
        private readonly ICategoryService categoryService;
        private readonly IBulkuploadDownloadService bulkuploadDownloadService;
        public CommandProcessor(IUserService userService, ICourseService courseService, ICategoryService categoryService,IBulkuploadDownloadService bulkuploadDownloadService)
        {
            this.userService = userService;
            this.courseService = courseService;
            this.categoryService = categoryService;
            this.bulkuploadDownloadService = bulkuploadDownloadService;
        }

        public async Task<string> ProcessCommand(string[] args,int instanceId)
        {
            string result = string.Empty;
            if (args.Length == 0)
            {
                return "No command provided. Type '-h' for help.";
            }

            switch (args[0])
            {
                case "-h":
                case "--help":
                    result=ShowHelp(args);
                    break;
                case "-u":
                case "--user":
                    result = await userService.ProcessUser(args, instanceId);                                                                              
                    break;
                case "-c":
                case "--course":
                    result = await courseService.ProcessCourse(args, instanceId);
                    break;
                case "-ct":
                case "--category":
                    result = await categoryService.ProcessCategory(args, instanceId);
                    break;
                case "-r":
                case "--report":
                    result = await bulkuploadDownloadService.ProcessBulkuploadReport(args);
                    break;
                default:
                    Console.WriteLine("No operation specified!");
                    break;
            }
            return result;
        }

        private string ShowHelp(string[] args)
        {
            // Simplified help logic for brevity
            return args.Length == 1
                ? "Help: Use '-u', '-c', or '-ct' with appropriate parameters."
                : $"Detailed help for command '{args[1]}' not implemented.";
        }
    }
}
