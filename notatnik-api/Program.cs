using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using notatnik_api.Data;
using notatnik_api.DTOs;
using notatnik_api.Models;
using notatnik_api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured");
var issuer = jwtSettings["Issuer"] ?? "notatnik-api";
var audience = jwtSettings["Audience"] ?? "notatnik-api";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

// Register services
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<INotesService, NotesService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Apply migrations in Development
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Enable static files (for test files in wwwroot/tests)
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

// Helper method to get current user ID from JWT token
string? GetCurrentUserId(HttpContext httpContext)
{
    var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);
    return userIdClaim?.Value;
}

// Registration endpoint
app.MapPost("/register", async (RegisterDto dto, UserManager<ApplicationUser> userManager) =>
{
    var user = new ApplicationUser
    {
        UserName = dto.Email,
        Email = dto.Email
    };

    var result = await userManager.CreateAsync(user, dto.Password);

    if (!result.Succeeded)
    {
        return Results.BadRequest(result.Errors);
    }

    return Results.Ok(new { message = "User registered successfully" });
})
.WithName("Register")
.WithOpenApi();

// Login endpoint
app.MapPost("/login", async (LoginDto dto, UserManager<ApplicationUser> userManager, IJwtService jwtService) =>
{
    var user = await userManager.FindByEmailAsync(dto.Email);
    if (user == null || !await userManager.CheckPasswordAsync(user, dto.Password))
    {
        return Results.Unauthorized();
    }

    var token = jwtService.GenerateToken(user);
    return Results.Ok(token);
})
.WithName("Login")
.WithOpenApi();

// Get all notes
app.MapGet("/notes", async (HttpContext httpContext, INotesService notesService) =>
{
    var userId = GetCurrentUserId(httpContext);
    if (userId == null)
    {
        return Results.Unauthorized();
    }

    var notes = await notesService.GetAllAsync(userId);
    var noteDtos = notes.Select(n => new NoteDto { Id = n.Id, Content = n.Content });
    return Results.Ok(noteDtos);
})
.WithName("GetAllNotes")
.WithOpenApi()
.RequireAuthorization();

// Get note by id
app.MapGet("/notes/{id}", async (int id, HttpContext httpContext, INotesService notesService) =>
{
    var userId = GetCurrentUserId(httpContext);
    if (userId == null)
    {
        return Results.Unauthorized();
    }

    var note = await notesService.GetByIdAsync(id, userId);
    if (note == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(new NoteDto { Id = note.Id, Content = note.Content });
})
.WithName("GetNoteById")
.WithOpenApi()
.RequireAuthorization();

// Create note
app.MapPost("/notes", async (CreateNoteDto dto, HttpContext httpContext, INotesService notesService) =>
{
    var userId = GetCurrentUserId(httpContext);
    if (userId == null)
    {
        return Results.Unauthorized();
    }

    var note = new Note
    {
        Content = dto.Content,
        UserId = userId
    };

    var createdNote = await notesService.CreateAsync(note);
    return Results.Created($"/notes/{createdNote.Id}", new NoteDto { Id = createdNote.Id, Content = createdNote.Content });
})
.WithName("CreateNote")
.WithOpenApi()
.RequireAuthorization();

// Update note
app.MapPut("/notes/{id}", async (int id, UpdateNoteDto dto, HttpContext httpContext, INotesService notesService) =>
{
    var userId = GetCurrentUserId(httpContext);
    if (userId == null)
    {
        return Results.Unauthorized();
    }

    var note = new Note
    {
        Id = id,
        Content = dto.Content,
        UserId = userId
    };

    var (result, updatedNote) = await notesService.UpdateAsync(note);
    
    return result switch
    {
        UpdateResult.Success => Results.NoContent(),
        UpdateResult.NotFound => Results.NotFound(),
        UpdateResult.Forbidden => Results.Forbid(),
        _ => Results.NotFound()
    };
})
.WithName("UpdateNote")
.WithOpenApi()
.RequireAuthorization();

// Delete note
app.MapDelete("/notes/{id}", async (int id, HttpContext httpContext, INotesService notesService) =>
{
    var userId = GetCurrentUserId(httpContext);
    if (userId == null)
    {
        return Results.Unauthorized();
    }

    var result = await notesService.DeleteAsync(id, userId);
    
    return result switch
    {
        UpdateResult.Success => Results.NoContent(),
        UpdateResult.NotFound => Results.NotFound(),
        UpdateResult.Forbidden => Results.Forbid(),
        _ => Results.NotFound()
    };
})
.WithName("DeleteNote")
.WithOpenApi()
.RequireAuthorization();

app.Run();
