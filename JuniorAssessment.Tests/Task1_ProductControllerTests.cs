using JuniorAssessment.Controllers;
using JuniorAssessment.Data;
using JuniorAssessment.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace JuniorAssessment.Tests;

public class Task1_ProductControllerTests
{
    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);

        var catFood = new Category { Id = 1, Name = "อาหาร" };
        var catDrink = new Category { Id = 2, Name = "เครื่องดื่ม" };
        context.Categories.AddRange(catFood, catDrink);

        context.Products.AddRange(
            new Product
            {
                Id = 1,
                Name = "ข้าวมันไก่",
                Price = 60,
                Description = "ข้าวมันไก่ตอนพิเศษ",
                IsAvailable = true,
                CreatedAt = DateTime.UtcNow,
                CategoryId = 1
            },
            new Product
            {
                Id = 2,
                Name = "ชาเขียวมะนาว",
                Price = 40,
                Description = "ชาเขียวมะนาวสดชื่น",
                IsAvailable = true,
                CreatedAt = DateTime.UtcNow,
                CategoryId = 2
            }
        );

        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task GetProducts_ShouldReturnOk_WithProductsAndJoinedCategory()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var controller = new ProductController(context);

        // Act
        var result = await controller.GetProducts();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsAssignableFrom<List<Product>>(okResult.Value);

        Assert.Equal(2, products.Count);
        Assert.NotNull(products[0].Category);
        Assert.Equal("อาหาร", products[0].Category!.Name);
        Assert.NotNull(products[1].Category);
        Assert.Equal("เครื่องดื่ม", products[1].Category!.Name);
    }
}
