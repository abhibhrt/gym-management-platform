using Microsoft.EntityFrameworkCore;
using Gym_Management.Data;
using Gym_Management.Services;
using Gym_Management.Extensions;


var builder = WebApplication.CreateBuilder(args);


// ======================== MVC / API ==========================

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// ======================== DATABASE ============================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


// ======================== SERVICE SECTION =====================

// -------------------- User Services ---------------------------

builder.Services.AddScoped<UserReadService>();
builder.Services.AddScoped<UserCreationService>();
builder.Services.AddScoped<UserUpdateService>();
builder.Services.AddScoped<UserDeletionService>();
builder.Services.AddScoped<UserBlacklistingService>();
builder.Services.AddScoped<UserSuspensionService>();
builder.Services.AddScoped<UserActivationService>();

// -------------------- Auth Services ---------------------------

builder.Services.AddScoped<AuthService>();


// -------------------- Gym Services ----------------------------

builder.Services.AddScoped<GymService>();
builder.Services.AddScoped<VerifyService>();


// -------------------- Membership Services ---------------------

builder.Services.AddScoped<MembershipService>();


// -------------------- Payment Services ------------------------

builder.Services.AddScoped<PaymentService>();


// ======================== AUTHENTICATION ======================

builder.Services.AddJwtAuthentication(builder.Configuration);

// ======================== AUTHORIZATION =======================

builder.Services.AddAuthorization();


// ============================================================
//                         APPLICATION
// ============================================================

var app = builder.Build();


// ======================== SWAGGER =============================

app.UseSwagger();
app.UseSwaggerUI();


// ======================== MIDDLEWARE ==========================

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();


// ======================== CONTROLLERS =========================

app.MapControllers();


// ======================== RUN ================================

app.Run();