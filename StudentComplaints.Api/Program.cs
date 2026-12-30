using Microsoft.EntityFrameworkCore;
using StudentComplaints.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(
    @"Server=(localdb)\MSSQLLocalDB;Database=ComplaintsDb;Trusted_Connection=True"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();