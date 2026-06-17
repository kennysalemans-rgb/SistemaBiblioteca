using LibraryBlazor.Components;
using LibraryBlazor.Data;
using LibraryBlazor.Models;
using LibraryBlazor.Services;
using Microsoft.AspNetCore.HttpLogging; // ← agregar este using
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// EF Core - SQL Server localhost
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// App services
builder.Services.AddScoped<LibraryService>();
builder.Services.AddScoped<AuthService>();

// ← NUEVO: autenticación, autorización y logging HTTP
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = HttpLoggingFields.All;
});

var app = builder.Build();

// Apply migrations automatically on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    db.Database.Migrate();
}

// ← MODIFICADO: ahora maneja desarrollo también
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// ← NUEVO: orden correcto de middlewares
app.UseHttpLogging();
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
// === Endpoints CRUD de Usuarios (GET / POST / PUT / DELETE) ===
app.MapGet("/api/users", async (LibraryService svc) =>
{
    var users = await svc.GetAllUsersAsync();
    return Results.Ok(users);
});

app.MapGet("/api/users/{id:int}", async (int id, LibraryService svc) =>
{
    var user = await svc.GetUserByIdAsync(id);
    return user is null ? Results.NotFound() : Results.Ok(user);
});

app.MapPost("/api/users", async (User newUser, LibraryService svc) =>
{
    var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
    var context = new System.ComponentModel.DataAnnotations.ValidationContext(newUser);
    if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(newUser, context, results, true))
        return Results.BadRequest(results.Select(r => r.ErrorMessage));

    var (success, message) = await svc.CreateUserAsync(newUser);
    return success ? Results.Created($"/api/users/{newUser.Id}", newUser) : Results.BadRequest(message);
});

app.MapPut("/api/users/{id:int}", async (int id, User updatedUser, LibraryService svc) =>
{
    updatedUser.Id = id;

    var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
    var context = new System.ComponentModel.DataAnnotations.ValidationContext(updatedUser);
    if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(updatedUser, context, results, true))
        return Results.BadRequest(results.Select(r => r.ErrorMessage));

    var (success, message) = await svc.UpdateUserAsync(updatedUser);
    return success ? Results.Ok(message) : Results.NotFound(message);
});

app.MapDelete("/api/users/{id:int}", async (int id, LibraryService svc) =>
{
    var (success, message) = await svc.DeleteUserAsync(id);
    return success ? Results.Ok(message) : Results.BadRequest(message);
});

app.Run();
// Prueba GitHub Copilot: "Agrega un comentario al final del código"