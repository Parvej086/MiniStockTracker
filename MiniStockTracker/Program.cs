using MiniStockTracker.Services;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddSingleton<StockRepository>();
builder.Services.AddControllers();

// Swagger setup (OpenAPI)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ Enable CORS for frontend connection
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        builder => builder.WithOrigins("http://localhost:3000")
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});


var app = builder.Build();

// Use Swagger in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ✅ Enable CORS middleware BEFORE routing/authorization
app.UseCors("AllowReactApp");

// Optional: HTTPS redirect (you can disable in dev if needed)
app.UseHttpsRedirection();

app.UseAuthorization();

// ✅ Map API controllers
app.MapControllers();

// Start the app
app.Run();
