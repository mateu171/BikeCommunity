
using BikeCommunity.Api;
using BikeCommunity.Api.Data;
using BikeCommunity.Api.Models;
using BikeCommunity.Api.Options;
using BikeCommunity.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' was not found."
    );

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString)
);

builder.Services.AddAuthentication();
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
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();
builder.Services.AddScoped<EmailVerificationCodeService>();
builder.Services.AddScoped<EmailVerificationService>();
builder.Services.AddScoped<EmailSenderService>();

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

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
