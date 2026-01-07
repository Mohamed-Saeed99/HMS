using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.FileProviders;
using mogaHMS.API;
using mogaHMS.Domain;
using mogaHMS.Domain.Common;
using mogaHMS.Infrastructure;
using mogaHMS.Services;
using mogaHMS.Services.Hubs;
using Swashbuckle.AspNetCore.Filters;
using System.Text.Json.Serialization;
OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
//builder.Services.AddOpenApi();


builder.Services.AddHttpContextAccessor();
builder.Services.AddSwaggerGen(c =>
{
    c.ExampleFilters();
    c.EnableAnnotations();
});
builder.Services.AddSwaggerExamplesFromAssemblyOf<Program>();

#region Dependency Injection

builder.Services.AddDomainModuleDependencies()
        .AddInfrastructureModuleDependencies()
        .AddServicesModuleDependencies()
        .AddApiModuleDependencies(builder.Configuration);

#endregion


#region Hangfire

builder.Services.AddHangfire(config =>
{
    config.UseSimpleAssemblyNameTypeSerializer()
          .UseRecommendedSerializerSettings()
          .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddHangfireServer();

#endregion

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
            "http://localhost:4200",
            "https://localhost:4200",
            "https://hms.mogasoft.net"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .WithExposedHeaders("*");
    });
});


var app = builder.Build();

app.UseCors("AllowFrontend");

//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseStaticFiles();

var uploadsPath = Path.Combine(app.Environment.WebRootPath, "uploads");

if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads"
});

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    
    var roles = DefaultRoles.All.Select(r => r.Name);

    foreach (var roleName in roles)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationsHub>("/hubs/notifications");
app.UseHangfireDashboard("/hangfire");

app.Run();

