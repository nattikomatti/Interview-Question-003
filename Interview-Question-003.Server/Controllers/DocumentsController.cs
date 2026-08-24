using Interview_Question_003.Server.Dtos;
using Interview_Question_003.Server.Models;
using Interview_Question_003.Server.Models.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Interview_Question_003.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly ApprovalDbContext _db;
        private static string GetCurrentUser() => "system";

        public DocumentsController(ApprovalDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DocumentListItemDto>>> GetDocuments()
        {
            var documents = await _db.ApprovalDocuments
                .AsNoTracking()
                .OrderBy(d => d.DocumentId)
                .Select(d => new DocumentListItemDto
                {
                    DocumentId = d.DocumentId,
                    DocumentNo = d.DocumentNo,
                    Title = d.Title,
                    Reason = d.Reason,
                    StatusId = d.StatusId,
                    StatusName = d.Status.StatusName,
                    CanApprove = d.StatusId == DocumentStatusCodes.Pending
                })
                .ToListAsync();

            return Ok(documents);
        }


        [HttpPost("approve")]
        public Task<IActionResult> Approve([FromBody] ApprovalRequestDto request)
       => UpdateStatus(request, DocumentStatusCodes.Approved);

       
        [HttpPost("reject")]
        public Task<IActionResult> Reject([FromBody] ApprovalRequestDto request)
            => UpdateStatus(request, DocumentStatusCodes.Rejected);

        private async Task<IActionResult> UpdateStatus(ApprovalRequestDto request, int targetStatusId)
        {
            var reason = request.Reason?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(reason))
            {
                return BadRequest(new { message = "กรุณากรอกเหตุผล" });
            }

            var ids = request.DocumentIds.Distinct().ToList();

            var documents = await _db.ApprovalDocuments
                .Where(d => ids.Contains(d.DocumentId))
                .ToListAsync();

            var notFound = ids.Except(documents.Select(d => d.DocumentId)).ToList();
            if (notFound.Count > 0)
            {
                return NotFound(new { message = $"ไม่พบเอกสารรหัส {string.Join(", ", notFound)}" });
            }

           
            var alreadyDecided = documents
                .Where(d => d.StatusId != DocumentStatusCodes.Pending)
                .Select(d => d.DocumentNo)
                .ToList();

            if (alreadyDecided.Count > 0)
            {
                return BadRequest(new
                {
                    message = $"เอกสาร {string.Join(", ", alreadyDecided)} ถูกดำเนินการไปแล้ว ไม่สามารถทำรายการซ้ำได้"
                });
            }

            var now = DateTime.Now;
            foreach (var document in documents)
            {
                document.StatusId = targetStatusId;
                document.Reason = reason;
                document.ApprovedBy = GetCurrentUser();
                document.ApprovedDate = now;
            }

            await _db.SaveChangesAsync();

            return Ok(new
            {
                updatedCount = documents.Count,
                message = targetStatusId == DocumentStatusCodes.Approved
                    ? "อนุมัติเอกสารเรียบร้อยแล้ว"
                    : "ไม่อนุมัติเอกสารเรียบร้อยแล้ว"
            });
        }

       
       
    }
}
