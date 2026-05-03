using System.Reflection;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Robot Controller API",
        Description = "New backend service that provides resources for the Moon robot simulator.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Aarya Patel",
            Email = "aaryapat06@gmail.com"
        },
    });

    // Add XML comments (see step 5)
    var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(System.IO.Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

// Use repository pattern with FastMember ORM
builder.Services.AddScoped<robot_controller_api.Persistence.IRobotCommandDataAccess, robot_controller_api.Persistence.RobotCommandRepository>();
builder.Services.AddScoped<robot_controller_api.Persistence.IMapDataAccess, robot_controller_api.Persistence.MapRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(setup => setup.InjectStylesheet("/styles/theme-flattop.css"));
}

app.UseStaticFiles();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
