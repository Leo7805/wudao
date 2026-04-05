using ServerApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer(); // built-in: enables endpoint discovery for Minimal APIs
builder.Services.AddSwaggerGen();           // Swashbuckle package: generates OpenAPI/Swagger docs

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();
    app.UseSwagger();                           // Swashbuckle package: serves swagger.json
    app.UseSwaggerUI();                         // Swashbuckle package: serves Swagger UI
}

app.MapGet("/", () => "ServerApi is running ...");

app.MapTranslateEndpoint();

app.UseHttpsRedirection();

// app.UseAuthorization();

// app.MapControllers();

app.Run();