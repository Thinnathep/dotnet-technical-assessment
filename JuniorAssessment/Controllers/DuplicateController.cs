using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using JuniorAssessment.Model;
using static JuniorAssessment.Model.DuplicateDto;

namespace JuniorAssessment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class DuplicateController : ControllerBase
    {
        [HttpPost]
        public IActionResult CheckDuplicate([FromBody] DuplicateRequest request)
        {

            // เช็คค่าว่าง
            if ((request == null) || string.IsNullOrEmpty(request.p1))
            {
                return BadRequest("กรุณากรอกข้อมูล");
            }

            // เช็คความยาวไม่เกิน 99 ตัว
            if (request.p1.Length > 99)
            {
                return BadRequest("ความยาวเกินกว่า 99 ตัว");
            }

            // ตัด comma แยกเป็น array
            string[] items = request.p1.Split(',');

            // หาเฉพาะตัวที่ซ้ำกัน
            List<string> DuplicateList = new List<string>();

            foreach (string item in items)
            {
                string cleanItem = item.Trim();

                int count = items.Count(x => x.Trim() == cleanItem);

                if (count > 1 && !DuplicateList.Contains(cleanItem))
                {
                    DuplicateList.Add(cleanItem);
                }
            }

            // แยกตัวอักษรและตัวเลข
            List<string> letterList = new List<string>();
            List<int> numberList = new List<int>();

            foreach (string text in DuplicateList)
            {
                if (int.TryParse(text, out int num))
                {
                    numberList.Add(num);
                }
                else
                {
                    letterList.Add(text);
                }
            }

            // เรียงลำดับจากน้อยไปมาก
            letterList.Sort(); // เรียง A-Z
            numberList.Sort(); // เรียงตัวเลข

            // จัด Response เอาตัวอักษรขึ้นก่อน ตามด้วยตัวเลข
            List<DuplicateResponse> result = new List<DuplicateResponse>();

            foreach (string letter in letterList)
            {
                result.Add(new DuplicateResponse { rank = letter });
            }

            foreach (int number in numberList)
            {
                result.Add(new DuplicateResponse { rank = number.ToString() });
            }

            return Ok(result);
        }
       
    }
}
