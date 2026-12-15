
using BikeCommunity.Api.Contracts.Auth;
using BikeCommunity.Api.Enums;
using BikeCommunity.Api.Models;
using BikeCommunity.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BikeCommunity.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly EmailVerificationService _emailVerificationService;
    private readonly EmailSenderService _emailSenderService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        EmailVerificationService emailVerificationService,
        EmailSenderService emailSenderService,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _emailVerificationService = emailVerificationService;
        _emailSenderService = emailSenderService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = request.DisplayName.Trim()
        };

        var result = await _userManager.CreateAsync(
            user,
            request.Password
        );

        if (!result.Succeeded)
        {
            var errors = result.Errors
                .Select(error => new
                {
                    Field = error.Code switch
                    {
                        "DuplicateEmail" or "DuplicateUserName" => "email",
                        _ when error.Code.StartsWith("Password") => "password",
                        _ => "general"
                    },
                    error.Description
                })
                .GroupBy(error => error.Field)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Description).ToArray()
                );

            return BadRequest(new { errors });
        }

        var verification = await _emailVerificationService.CreateCodeAsync(
            user,
            EmailVerificationPurpose.EmailConfirmation
        );

        if (verification.Code is null)
        {
            _logger.LogError(
                "Failed to create an email verification code for user {UserId}. Result: {Result}",
                user.Id,
                verification.Result
            );

            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = "Не вдалося створити код підтвердження."
            });
        }

        try
        {
            await _emailSenderService.SendVerificationCodeAsync(
                user.Email!,
                user.DisplayName,
                verification.Code,
                cancellationToken
            );
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to send an email verification code to user {UserId}",
                user.Id
            );

            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                message = "Акаунт створено, але не вдалося надіслати лист із кодом підтвердження. Спробуйте пізніше.",
                email = user.Email
            });
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "Акаунт успішно створено. Код підтвердження надіслано на електронну пошту.",
            email = user.Email
        });
    }


    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(
        [FromBody] VerifyEmailRequest request)
    {
        var email = request.Email.Trim();

        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return BadRequest(new
            {
                message = "Неправильна електронна пошта або код підтвердження."
            });
        }

        if (user.EmailConfirmed)
        {
            return BadRequest(new
            {
                message = "Електронну пошту вже підтверджено."
            });
        }

        var result = await _emailVerificationService.VerifyCodeAsync(
            user,
            EmailVerificationPurpose.EmailConfirmation,
            request.Code
        );

        if (result != VerificationResult.Success)
        {
            var message = result switch
            {
                VerificationResult.InvalidCode =>
                    "Неправильний код підтвердження.",

                VerificationResult.Expired =>
                    "Термін дії коду завершився. Запросіть новий код.",

                VerificationResult.TooManyAttempts =>
                    "Перевищено кількість спроб. Запросіть новий код.",

                VerificationResult.NotFound =>
                    "Код підтвердження не знайдено. Запросіть новий код.",

                _ => "Не вдалося підтвердити електронну пошту."
            };

            return BadRequest(new { message });
        }

        user.EmailConfirmed = true;
        var confirmResult = await _userManager.UpdateAsync(user);
        if (!confirmResult.Succeeded)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = "Не вдалося підтвердити електронну пошту."
            });
        }

        return Ok(new
        {
            message = "Електронну пошту успішно підтверджено. Тепер ви можете увійти в акаунт."
        });
    }


    [HttpPost("resend-verification")]
    public async Task<IActionResult> ResendVerification(
        [FromBody] ResendVerificationRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();

        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return BadRequest(new
            {
                message = "Користувача з такою електронною поштою не знайдено."
            });
        }

        if (user.EmailConfirmed)
        {
            return BadRequest(new
            {
                message = "Електронну пошту вже підтверджено."
            });
        }

        var verification = await _emailVerificationService.CreateCodeAsync(
            user,
            EmailVerificationPurpose.EmailConfirmation
        );

        if (verification.Result == VerificationResult.ResendCooldown)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new
            {
                message = "Зачекайте перед повторним надсиланням коду."
            });
        }

        if (verification.Code is null)
        {
            _logger.LogError(
                "Failed to create an email verification code for user {UserId}. Result: {Result}",
                user.Id,
                verification.Result
            );

            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = "Не вдалося створити код підтвердження."
            });
        }

        try
        {
            await _emailSenderService.SendVerificationCodeAsync(
                user.Email!,
                user.DisplayName,
                verification.Code,
                cancellationToken
            );
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to resend an email verification code to user {UserId}",
                user.Id
            );

            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                message = "Не вдалося надіслати лист. Спробуйте пізніше."
            });
        }

        return Ok(new
        {
            message = "Новий код підтвердження надіслано на електронну пошту."
        });
    }


}
