using Microsoft.EntityFrameworkCore;
using HistoryService.Data;

var builder = WebApplication.CreateBuilder(args);

// Lägg till DbContext och koppla den till SQL Server
builder.Services.AddDbContext<HistoryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Lägg till controllers
builder.Services.AddControllers();

// Lägg till AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers(); //  Gör att våra controllers fungerar!

app.Run();




