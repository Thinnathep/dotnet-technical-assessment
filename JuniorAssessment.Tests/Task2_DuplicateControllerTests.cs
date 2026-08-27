using JuniorAssessment.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using static JuniorAssessment.Model.DuplicateDto;

namespace JuniorAssessment.Tests;

public class Task2_DuplicateControllerTests
{
    [Fact]
    public void CheckDuplicate_Example1_ShouldReturn_1_2_4()
    {
        // Arrange
        var controller = new DuplicateController();
        var request = new DuplicateRequest { p1 = "1,2,1,3,5,4,2,4" };

        // Act
        var result = controller.CheckDuplicate(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsAssignableFrom<List<DuplicateResponse>>(okResult.Value);

        Assert.Equal(3, list.Count);
        Assert.Equal("1", list[0].rank);
        Assert.Equal("2", list[1].rank);
        Assert.Equal("4", list[2].rank);
    }

    [Fact]
    public void CheckDuplicate_Example2_ShouldReturn_AA_B_1_2_4()
    {
        // Arrange
        var controller = new DuplicateController();
        var request = new DuplicateRequest { p1 = "A,B,1,2,1,AA,3,5,BB,4,2,4,AA,B" };

        // Act
        var result = controller.CheckDuplicate(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsAssignableFrom<List<DuplicateResponse>>(okResult.Value);

        // Expected: AA, B, 1, 2, 4
        Assert.Equal(5, list.Count);
        Assert.Equal("AA", list[0].rank);
        Assert.Equal("B", list[1].rank);
        Assert.Equal("1", list[2].rank);
        Assert.Equal("2", list[3].rank);
        Assert.Equal("4", list[4].rank);
    }

    [Fact]
    public void CheckDuplicate_WhenInputIsEmpty_ShouldReturnBadRequest()
    {
        // Arrange
        var controller = new DuplicateController();
        var request = new DuplicateRequest { p1 = "" };

        // Act
        var result = controller.CheckDuplicate(request);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("กรุณากรอกข้อมูล", badResult.Value);
    }

    [Fact]
    public void CheckDuplicate_WhenInputExceeds99Chars_ShouldReturnBadRequest()
    {
        // Arrange
        var controller = new DuplicateController();
        var longInput = new string('A', 100);
        var request = new DuplicateRequest { p1 = longInput };

        // Act
        var result = controller.CheckDuplicate(request);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("ความยาวเกินกว่า 99 ตัว", badResult.Value);
    }
}
