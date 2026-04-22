using Microsoft.EntityFrameworkCore;
using ProjectManager.DataAccess;
using ProjectManager.DataAccess.Repositories;
using ProjectManager.ProjectManager.Application.Core.Services;
using ProjectManager.ProjectManager.Application.Core.Services.Interfaces;
using ProjectManager.ProjectManager.Application.Services;
using ProjectManager.ProjectManager.Application.Services.Interfaces;
using ProjectManager.ProjectManager.DataAccess.Repositories;
using ProjectManager.ProjectManager.DataAccess.Repositories.Interfaces;
using ProjectManager.ProjectManager.Presentation.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// cors
var myAllowSpecificOrigins = "_myAllowSpecificOrigins";


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ProjectManagerDbContext>(
    options =>
    {
        options.UseSqlite("Data Source=myapp.db"); // TODO appsettings.json
    });
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IEmployeesRepository, EmployeesRepository>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IProjectsRepository, ProjectsRepository>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IJobsRepository, JobsRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();

app.UseCors("AllowAll");

app.UseSwagger(c =>
{
    c.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi2_0;
});
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
