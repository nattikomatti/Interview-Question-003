namespace Interview_Question_003.Server.Dtos
{
    public class DocumentListItemDto
    {
        public int DocumentId { get; set; }

        public string DocumentNo { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? Reason { get; set; }

        public int StatusId { get; set; }

        public string StatusName { get; set; } = string.Empty;

        
        public bool CanApprove { get; set; }
    }
}
