using BSSLTaskManagement.Services;
using BSSLTaskManagement.ServicesInterfaces;
using BSSLTaskManagement.ServicesInterfaces.TaskAssigmentServices;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using TaskManagement;
using static TaskManagement.IdentityLib;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("SysTaskConn") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseSqlServer(connectionString));
const int commandTimeoutInSeconds = 100;


builder.Services.AddDbContext<TaskDbContext>(opt =>
    opt.UseSqlServer(connectionString,
    b => {
        b.MigrationsAssembly("BSSLTaskManagement");
        b.CommandTimeout(commandTimeoutInSeconds);
    }));
builder.Services.AddDefaultIdentity<TaskIdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<TaskIdentityRole>()
    .AddEntityFrameworkStores<TaskDbContext>();



builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.ReturnUrlParameter = "returnUrl";

    // IMPORTANT
    options.SlidingExpiration = true;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("ERP", policy =>
    {
        policy
            .WithOrigins("https://localhost:7199")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});



builder.Services.AddEndpointsApiExplorer();
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddScoped<ISystemSerivces, SystemSerivces>();
builder.Services.AddScoped<IMainMenuSetupServices, MainMenuSetupServices>();
builder.Services.AddScoped<IUserManagementServices, UserManagementServices>();
builder.Services.AddScoped<IConstituencyService, ConstituencyService>();
builder.Services.AddScoped<IAssignTaskServices, AssignTaskServices>();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "BSSL TASK MANAGEMENT SYSTEM API",
            Version = "v1"
        });
    
    //var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    //var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    //options.IncludeXmlComments(xmlPath);
});
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToFolder("/Identity");
})
.AddRazorRuntimeCompilation();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
// Configure the HTTP request pipeline.

app.UseHttpsRedirection();
app.UseDefaultFiles();

app.UseRouting();

app.UseCors("ERP");
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

// // Always sign out and redirect to Login when application root is accessed
// app.MapGet("/", async context =>
// {
//     // Clear existing authentication cookie
//     await context.SignOutAsync(IdentityConstants.ApplicationScheme);

//     // Redirect to Login page
//     context.Response.Redirect("/Identity/Account/Login");
// });
app.MapRazorPages();
app.MapControllers();
app.Run();
