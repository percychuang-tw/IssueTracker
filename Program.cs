using Microsoft.EntityFrameworkCore;
using IssueTracker.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 設定 SQL Server 連線字串 (可改成你的實際連線)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=IssueTracker;Trusted_Connection=True;TrustServerCertificate=True";

// 加入 DbContext
builder.Services.AddDbContext<IssueDbContext>(options =>
    options.UseSqlServer(connectionString));

// 允許前端跨域請求 (開發環境用)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5500", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

// 開發環境自動建立資料庫 (可移除)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<IssueDbContext>();
    context.Database.EnsureCreated();
}

app.Run();