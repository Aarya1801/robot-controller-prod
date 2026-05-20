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

// Use EF Core repositories
builder.Services.AddScoped<robot_controller_api.Persistence.IRobotCommandDataAccess, robot_controller_api.Persistence.RobotCommandEF>();
builder.Services.AddScoped<robot_controller_api.Persistence.IMapDataAccess, robot_controller_api.Persistence.MapEF>();

builder.Services.AddScoped<robot_controller_api.Persistence.RobotContext>();
builder.Services.AddScoped<robot_controller_api.Persistence.UserDataAccess>();

// Add authentication and authorization
builder.Services.AddAuthentication("BasicAuthentication")
    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions,
        robot_controller_api.Authentication.BasicAuthenticationHandler>(
        "BasicAuthentication", options => { });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireClaim(System.Security.Claims.ClaimTypes.Role, "Admin"));
    options.AddPolicy("UserOnly", policy =>
        policy.RequireClaim(System.Security.Claims.ClaimTypes.Role, "Admin", "User"));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(setup => setup.InjectStylesheet("/styles/theme-flattop.css"));
}

app.UseStaticFiles();


app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

app.MapControllers();

app.Run();
