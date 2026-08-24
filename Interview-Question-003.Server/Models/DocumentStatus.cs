namespace Interview_Question_003.Server.Models
{
    public class DocumentStatus
    {
        public int StatusId { get; set; }

        public string StatusCode { get; set; } = string.Empty;

        public string StatusName { get; set; } = string.Empty;

        public ICollection<ApprovalDocument> Documents { get; set; } = new List<ApprovalDocument>();
    }
}
