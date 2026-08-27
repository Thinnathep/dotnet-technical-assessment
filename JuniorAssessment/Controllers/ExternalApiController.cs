using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace JuniorAssessment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExternalApiController : ControllerBase
    {
        private readonly HttpClient _hpptclient;

        public ExternalApiController(HttpClient httpClient)
        {
            _hpptclient = httpClient;
        }

        [HttpGet]
        public async Task<IActionResult> GetTodo()
        {
            string url = "https://jsonplaceholder.typicode.com/todos/1";

            var response = await _hpptclient .GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            var data = JsonSerializer.Deserialize<object>(content);

            var result = new
            {
                url = url,
                method = "GET",
                response = data
            };

            return Ok(result);
        }

    }
}
