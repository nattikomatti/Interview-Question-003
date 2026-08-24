using Microsoft.EntityFrameworkCore;

namespace Interview_Question_003.Server.Models.Context
{
    public class ApprovalDbContext : DbContext
    {

        public ApprovalDbContext(DbContextOptions<ApprovalDbContext> options) : base(options)
        {
        }

        public DbSet<ApprovalDocument> ApprovalDocuments => Set<ApprovalDocument>();

        public DbSet<DocumentStatus> DocumentStatuses => Set<DocumentStatus>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentStatus>(entity =>
            {
                entity.ToTable("DocumentStatus");
                entity.HasKey(e => e.StatusId);
                entity.Property(e => e.StatusId).ValueGeneratedNever();
                entity.Property(e => e.StatusCode).HasMaxLength(20).IsRequired();
                entity.Property(e => e.StatusName).HasMaxLength(50).IsRequired();
                entity.HasIndex(e => e.StatusCode).IsUnique();
            });

            modelBuilder.Entity<ApprovalDocument>(entity =>
            {
                entity.ToTable("ApprovalDocument");
                entity.HasKey(e => e.DocumentId);
                entity.Property(e => e.DocumentNo).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Reason).HasMaxLength(500);
                entity.Property(e => e.ApprovedBy).HasMaxLength(100);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");

                entity.HasIndex(e => e.DocumentNo).IsUnique();
                entity.HasIndex(e => e.StatusId);

                entity.HasOne(e => e.Status)
                      .WithMany(s => s.Documents)
                      .HasForeignKey(e => e.StatusId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            SeedData(modelBuilder);
        }

    
        private static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentStatus>().HasData(
                new DocumentStatus { StatusId = DocumentStatusCodes.Pending, StatusCode = "PENDING", StatusName = "รออนุมัติ" },
                new DocumentStatus { StatusId = DocumentStatusCodes.Approved, StatusCode = "APPROVED", StatusName = "อนุมัติ" },
                new DocumentStatus { StatusId = DocumentStatusCodes.Rejected, StatusCode = "REJECTED", StatusName = "ไม่อนุมัติ" }
            );

            var createdDate = new DateTime(2026, 1, 15, 9, 0, 0);
            var decidedDate = new DateTime(2026, 1, 16, 14, 30, 0);

            modelBuilder.Entity<ApprovalDocument>().HasData(
                new ApprovalDocument { DocumentId = 1, DocumentNo = "DOC-2026-0001", Title = "รายการที่ 1", StatusId = DocumentStatusCodes.Pending, CreatedDate = createdDate },
                new ApprovalDocument { DocumentId = 2, DocumentNo = "DOC-2026-0002", Title = "รายการที่ 2", StatusId = DocumentStatusCodes.Approved, Reason = "เอกสารครบถ้วน ตรวจสอบแล้ว", ApprovedBy = "somchai.k", ApprovedDate = decidedDate, CreatedDate = createdDate },
                new ApprovalDocument { DocumentId = 3, DocumentNo = "DOC-2026-0003", Title = "รายการที่ 3", StatusId = DocumentStatusCodes.Rejected, Reason = "แนบเอกสารประกอบไม่ครบ", ApprovedBy = "somchai.k", ApprovedDate = decidedDate, CreatedDate = createdDate },
                new ApprovalDocument { DocumentId = 4, DocumentNo = "DOC-2026-0004", Title = "รายการที่ 4", StatusId = DocumentStatusCodes.Pending, CreatedDate = createdDate },
                new ApprovalDocument { DocumentId = 5, DocumentNo = "DOC-2026-0005", Title = "รายการที่ 5", StatusId = DocumentStatusCodes.Approved, Reason = "อยู่ในงบประมาณที่อนุมัติไว้", ApprovedBy = "wipada.s", ApprovedDate = decidedDate, CreatedDate = createdDate },
                new ApprovalDocument { DocumentId = 6, DocumentNo = "DOC-2026-0006", Title = "รายการที่ 6", StatusId = DocumentStatusCodes.Rejected, Reason = "เกินวงเงินที่กำหนด", ApprovedBy = "wipada.s", ApprovedDate = decidedDate, CreatedDate = createdDate },
                new ApprovalDocument { DocumentId = 7, DocumentNo = "DOC-2026-0007", Title = "รายการที่ 7", StatusId = DocumentStatusCodes.Pending, CreatedDate = createdDate },
                new ApprovalDocument { DocumentId = 8, DocumentNo = "DOC-2026-0008", Title = "รายการที่ 8", StatusId = DocumentStatusCodes.Pending, CreatedDate = createdDate },
                new ApprovalDocument { DocumentId = 9, DocumentNo = "DOC-2026-0009", Title = "รายการที่ 9", StatusId = DocumentStatusCodes.Pending, CreatedDate = createdDate },
                new ApprovalDocument { DocumentId = 10, DocumentNo = "DOC-2026-0010", Title = "รายการที่ 10", StatusId = DocumentStatusCodes.Pending, CreatedDate = createdDate }
            );
        }
    }
}
