namespace JuniorAssessment.Model
{
    public class DuplicateDto
    {
        public class DuplicateRequest
        // ตัวรับค่าเข้า
        {
            public string? p1 { get; set; }
        }

        public class DuplicateResponse

        // ตัวส่งค่าออก
        {
            public string? rank { get; set; }
        }
    }
}
