using JuniorAssessment.Data;
using JuniorAssessment.Model;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddHttpClient();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ProductDatabase"));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!context.Products.Any())
    {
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
                CategoryId = 1
            },
            new Product
            {
                Id = 2,
                Name = "ชาเขียวมะนาว",
                Price = 40,
                Description = "ชาเขียวมะนาวสดชื่น",
                IsAvailable = true,
                CategoryId = 2
            }
        );
        context.SaveChanges();
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
