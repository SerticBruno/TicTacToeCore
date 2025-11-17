using System.Text.Json.Serialization;
using TicTacToeCore.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Configure Services
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddApplicationRouting();
builder.Services.AddSwaggerDocumentation();
builder.Services.AddApplicationDbContext(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddApplicationServices();

var app = builder.Build();

// Initialize Database
await app.InitializeDatabaseAsync();

// Configure Pipeline
app.ConfigurePipeline();

app.Run();
