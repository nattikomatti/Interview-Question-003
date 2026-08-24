using System.ComponentModel.DataAnnotations;

namespace Interview_Question_003.Server.Dtos
{
    public class ApprovalRequestDto
    {

        [Required(ErrorMessage = "กรุณาเลือกรายการอย่างน้อย 1 รายการ")]
        [MinLength(1, ErrorMessage = "กรุณาเลือกรายการอย่างน้อย 1 รายการ")]
        public List<int> DocumentIds { get; set; } = new();

        [Required(ErrorMessage = "กรุณากรอกเหตุผล")]
        [MaxLength(500, ErrorMessage = "เหตุผลต้องไม่เกิน 500 ตัวอักษร")]
        public string Reason { get; set; } = string.Empty;
    }
}
