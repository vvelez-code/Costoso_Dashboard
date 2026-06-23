using Microsoft.EntityFrameworkCore;
using ContosoDashboard.Data;
using ContosoDashboard.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.Data.Sqlite;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddControllers();

var supportedCultures = new[] { new CultureInfo("es-ES") };

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("es-ES");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

// Add authentication state provider for Blazor
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();

// Configure Database
var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "AppData");
Directory.CreateDirectory(dataDirectory);

var sqliteBuilder = new SqliteConnectionStringBuilder(builder.Configuration.GetConnectionString("DefaultConnection"))
{
    DataSource = Path.Combine(dataDirectory, "ContosoDashboard.db")
};

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(sqliteBuilder.ConnectionString));

// Configure Mock Authentication (Cookie-based for training purposes)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// Add authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Employee", policy => policy.RequireRole("Employee", "TeamLead", "ProjectManager", "Administrator"));
    options.AddPolicy("TeamLead", policy => policy.RequireRole("TeamLead", "ProjectManager", "Administrator"));
    options.AddPolicy("ProjectManager", policy => policy.RequireRole("ProjectManager", "Administrator"));
    options.AddPolicy("Administrator", policy => policy.RequireRole("Administrator"));
});

// Register application services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();

// Add HttpContextAccessor for accessing user claims
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("es-ES"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated(); // For development - use migrations in production
        LocalizeSampleContent(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred creating the database.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
else
{
    // Use HSTS even in development for training purposes
    app.UseHsts();
}

// Add security headers
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    
    // Content Security Policy for Blazor Server
    context.Response.Headers["Content-Security-Policy"] = 
        "default-src 'self'; " +
        "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdn.jsdelivr.net; " +
        "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net; " +
        "font-src 'self' https://cdn.jsdelivr.net; " +
        "img-src 'self' data: https:; " +
        "connect-src 'self' wss: ws:;";
    
    await next();
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Enable authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();

static void LocalizeSampleContent(ApplicationDbContext context)
{
    var hasChanges = false;

    var users = context.Users.Where(user => user.UserId >= 1 && user.UserId <= 4).ToList();
    foreach (var user in users)
    {
        if (user.Department == "Engineering")
        {
            user.Department = "Ingenieria";
            hasChanges = true;
        }

        if (user.JobTitle == "Administrator")
        {
            user.JobTitle = "Administrador";
            hasChanges = true;
        }
        else if (user.JobTitle == "Project Manager")
        {
            user.JobTitle = "Jefe de proyecto";
            hasChanges = true;
        }
        else if (user.JobTitle == "Team Lead")
        {
            user.JobTitle = "Lider de equipo";
            hasChanges = true;
        }
        else if (user.JobTitle == "Software Engineer")
        {
            user.JobTitle = "Ingeniero de software";
            hasChanges = true;
        }
    }

    var project = context.Projects.FirstOrDefault(existingProject => existingProject.ProjectId == 1);
    if (project != null)
    {
        if (project.Name == "ContosoDashboard Development")
        {
            project.Name = "Desarrollo de ContosoDashboard";
            hasChanges = true;
        }

        if (project.Description == "Internal employee productivity dashboard")
        {
            project.Description = "Panel interno de productividad para empleados";
            hasChanges = true;
        }
    }

    foreach (var member in context.ProjectMembers.Where(existingMember => existingMember.ProjectId == 1))
    {
        if (member.Role == "TeamLead")
        {
            member.Role = "Lider de equipo";
            hasChanges = true;
        }
        else if (member.Role == "Developer")
        {
            member.Role = "Desarrollador";
            hasChanges = true;
        }
    }

    foreach (var task in context.Tasks.Where(existingTask => existingTask.TaskId >= 1 && existingTask.TaskId <= 3))
    {
        if (task.Title == "Design database schema")
        {
            task.Title = "Disenar el esquema de base de datos";
            task.Description = "Crear el diagrama de relaciones entre entidades y el diseno de la base de datos";
            hasChanges = true;
        }
        else if (task.Title == "Implement authentication")
        {
            task.Title = "Implementar autenticacion";
            task.Description = "Configurar la autenticacion con Microsoft Entra ID";
            hasChanges = true;
        }
        else if (task.Title == "Create UI mockups")
        {
            task.Title = "Crear maquetas de interfaz";
            task.Description = "Disenar maquetas de interfaz de usuario para las paginas principales";
            hasChanges = true;
        }
    }

    var announcement = context.Announcements.FirstOrDefault(existingAnnouncement => existingAnnouncement.AnnouncementId == 1);
    if (announcement != null && announcement.Title == "Welcome to ContosoDashboard")
    {
        announcement.Title = "Bienvenido a ContosoDashboard";
        announcement.Content = "Bienvenido a la nueva aplicacion ContosoDashboard. Esta plataforma te ayudara a gestionar tus tareas y proyectos de forma mas eficiente.";
        hasChanges = true;
    }

    if (hasChanges)
    {
        context.SaveChanges();
    }
}
