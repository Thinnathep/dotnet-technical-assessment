using System.Net;
using System.Text.Json;
using JuniorAssessment.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace JuniorAssessment.Tests;

public class Task3_ExternalApiControllerTests
{
    private class MockHttpMessageHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var mockPayload = new
            {
                userId = 1,
                id = 1,
                title = "delectus aut autem",
                completed = false
            };

            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(mockPayload), System.Text.Encoding.UTF8, "application/json")
            };

            return Task.FromResult(response);
        }
    }

    [Fact]
    public async Task GetTodo_ShouldReturnFormattedResponse_WithUrlMethodAndData()
    {
        // Arrange
        var httpClient = new HttpClient(new MockHttpMessageHandler());
        var controller = new ExternalApiController(httpClient);

        // Act
        var result = await controller.GetTodo();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);

        var json = JsonSerializer.Serialize(okResult.Value);
        Assert.Contains("https://jsonplaceholder.typicode.com/todos/1", json);
        Assert.Contains("GET", json);
        Assert.Contains("delectus aut autem", json);
    }
}
