namespace Interview_Question_003.Server.Models
{
    public class ApprovalDocument
    {
        public int DocumentId { get; set; }

      
        public string DocumentNo { get; set; } = string.Empty;
 
        public string Title { get; set; } = string.Empty;

 
        public string? Reason { get; set; }

        public int StatusId { get; set; }

        public DocumentStatus Status { get; set; } = null!;

        
        public string? ApprovedBy { get; set; }

        public DateTime? ApprovedDate { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
