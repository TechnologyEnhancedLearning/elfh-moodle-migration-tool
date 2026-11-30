namespace Moodle_Migration_WebUI.Models
{
    public class ElfhBulkUploadReport
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? EmailAddress { get; set; }

        public string? ExistingAccount { get; set; }

        public string? ExistingAccessToProgramme { get; set; }

        public string? ProgrammeName { get; set; }

        public string? UserGroupName { get; set; }

        public string? Username { get; set; }

        public int UserId { get; set; }

        public string? Password { get; set; }

        public string? Reference { get; set; }
    }
}