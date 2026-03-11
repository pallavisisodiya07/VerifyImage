using Amazon.Rekognition;
using Amazon.Comprehend;
using Amazon.Extensions.NETCore.Setup;
using SmartModerator.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add standard API services
builder.Services.AddControllers();

// Register AWS Services
builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
builder.Services.AddAWSService<IAmazonRekognition>();
builder.Services.AddAWSService<IAmazonComprehend>();
builder.Services.AddScoped<ModerationService>();

// Configure Swagger to force the File Upload Button
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SmartModerator AI", Version = "v1" });
    
    // The "Magic" fix for the Browse button
    c.MapType<IFormFile>(() => new OpenApiSchema { Type = "string", Format = "binary" });
});

var app = builder.Build();

// Set Swagger as the home page
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        c.RoutePrefix = string.Empty; 
    });
}

app.MapControllers();
app.Run();