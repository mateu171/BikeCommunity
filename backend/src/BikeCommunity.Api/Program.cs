
using System.Security.Claims;
using BikeCommunity.Api.Constants;
using BikeCommunity.Api.Data;
using BikeCommunity.Api.Modules.Users.Domain;
using BikeCommunity.Api.Modules.Users.Application.Services;
using BikeCommunity.Api.Options;
using BikeCommunity.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' was not found."
    );

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions => npgsqlOptions.UseNetTopologySuite())
);
builder.Services.Configure<AdminBootstrapOptions>(
    builder.Configuration.GetSection(AdminBootstrapOptions.SectionName)
);

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        var jwtOptions = builder.Configuration
            .GetSection(JwtOptions.SectionName)
            .Get<JwtOptions>()!;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(jwtOptions.SecretKey)
            ),

            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        AuthorizationPolicies.User,
        policy => policy.RequireRole(ApplicationRoles.User)
    );

    options.AddPolicy(
        AuthorizationPolicies.Moderator,
        policy => policy.RequireRole(ApplicationRoles.Moderator)
    );

    options.AddPolicy(
        AuthorizationPolicies.Admin,
        policy => policy.RequireRole(ApplicationRoles.Admin)
    );
});

builder.Services.AddAuthorization();
builder.Services.AddDataProtection();
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;

        options.SignIn.RequireConfirmedEmail = true;

        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;

        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<UkrainianIdentityErrorDescriber>();


builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
    options.TokenLifespan = TimeSpan.FromMinutes(15);
});
builder.Services.AddScoped<EmailVerificationCodeService>();
builder.Services.AddScoped<EmailVerificationService>();
builder.Services.AddScoped<EmailSenderService>();
builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<IdentityRoleSeeder>();
builder.Services.AddScoped<UserRoleService>();

builder.Services
    .AddOptions<EmailSenderOptions>()
    .Bind(builder.Configuration.GetSection(
        EmailSenderOptions.SectionName
    ))
    .Validate(
        options =>
            !string.IsNullOrWhiteSpace(options.Host) &&
            options.Port is > 0 and <= 65535 &&
            !string.IsNullOrWhiteSpace(options.Username) &&
            !string.IsNullOrWhiteSpace(options.Password) &&
            !string.IsNullOrWhiteSpace(options.SenderEmail) &&
            !string.IsNullOrWhiteSpace(options.SenderName),
        "Email sender configuration is invalid."
    )
    .ValidateOnStart();

builder.Services.AddSingleton(TimeProvider.System);

builder.Services
.AddOptions<JwtOptions>()
.Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
.Validate(
    options =>
    {
        if (string.IsNullOrWhiteSpace(options.SecretKey) ||
            string.IsNullOrWhiteSpace(options.Issuer) ||
            string.IsNullOrWhiteSpace(options.Audience) ||
            options.ExpirationMinutes <= 0)
        {
            return false;
        }

        try
        {
            return Convert.FromBase64String(options.SecretKey).Length >= 32;
        }
        catch (FormatException)
        {
            return false;
        }
    },
    "JWT configuration is invalid."
)
.ValidateOnStart();

builder.Services
    .AddOptions<EmailVerificationOptions>()
    .Bind(builder.Configuration.GetSection(
        EmailVerificationOptions.SectionName
    ))
    .Validate(
        options =>
        {
            if (string.IsNullOrWhiteSpace(options.CodeSecret))
            {
                return false;
            }

            try
            {
                return Convert.FromBase64String(options.CodeSecret).Length >= 32;
            }
            catch (FormatException)
            {
                return false;
            }
        },
        "A valid Base64 secret key of at least 32 bytes is required."
    )
    .Validate(
        options => options.CodeExpirationMinutes > 0,
        "Code expiration must be greater than zero."
    )
    .Validate(
        options => options.MaxFailedAttempts > 0,
        "Maximum failed attempts must be greater than zero."
    )
    .Validate(
        options => options.ResendCooldownSeconds > 0,
        "Resend cooldown must be greater than zero."
    )
    .ValidateOnStart();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleSeeder = scope.ServiceProvider
        .GetRequiredService<IdentityRoleSeeder>();

    await roleSeeder.SeedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
