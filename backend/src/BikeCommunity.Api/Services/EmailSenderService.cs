
using System.Text.Encodings.Web;
using BikeCommunity.Api.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace BikeCommunity.Api.Services;

public class EmailSenderService
{
    private readonly EmailSenderOptions _options;
    private readonly EmailVerificationOptions _verificationOptions;

    public EmailSenderService(
        IOptions<EmailSenderOptions> options,
        IOptions<EmailVerificationOptions> verificationOptions)
    {
        _options = options.Value;
        _verificationOptions = verificationOptions.Value;
    }

    public async Task SendVerificationCodeAsync(
        string recipientEmail,
        string recipientName,
        string code,
        CancellationToken cancellationToken = default)
    {
        var safeRecipientName = HtmlEncoder.Default.Encode(recipientName);
        var safeCode = HtmlEncoder.Default.Encode(code);

        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(
            _options.SenderName,
            _options.SenderEmail
        ));

        message.To.Add(new MailboxAddress(
            recipientName,
            recipientEmail
        ));

        message.Subject = "Підтвердження електронної пошти — BikeCommunity";

        var bodyBuilder = new BodyBuilder
        {
            TextBody = $"""
                Вітаємо, {recipientName}!

                Ваш код підтвердження електронної пошти: {code}

                Код дійсний протягом {_verificationOptions.CodeExpirationMinutes} хвилин.

                Якщо ви не реєструвалися в BikeCommunity,
                проігноруйте цей лист.
                """,

            HtmlBody = $"""
                <h2>Вітаємо, {safeRecipientName}!</h2>
                <p>Для підтвердження електронної пошти введіть код:</p>
                <h1>{safeCode}</h1>
                <p>Код дійсний протягом {_verificationOptions.CodeExpirationMinutes} хвилин.</p>
                <p>Якщо ви не реєструвалися в BikeCommunity,
                проігноруйте цей лист.</p>
                """
        };

        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();

        await client.ConnectAsync(
            _options.Host,
            _options.Port,
            SecureSocketOptions.Auto,
            cancellationToken
        );

        await client.AuthenticateAsync(
            _options.Username,
            _options.Password,
            cancellationToken
        );

        await client.SendAsync(
            new SmtpSendRequest(message),
            cancellationToken
        );

        await client.DisconnectAsync(
            true,
            cancellationToken
        );
    }


    public async Task SendPasswordResetCodeAsync(
        string recipientEmail,
        string recipientName,
        string code,
        CancellationToken cancellationToken = default)
    {
        var safeRecipientName = HtmlEncoder.Default.Encode(recipientName);
        var safeCode = HtmlEncoder.Default.Encode(code);

        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(
            _options.SenderName,
            _options.SenderEmail
        ));

        message.To.Add(new MailboxAddress(
            recipientName,
            recipientEmail
        ));

        message.Subject = "Відновлення пароля — BikeCommunity";

        var bodyBuilder = new BodyBuilder
        {
            TextBody = $"""
            Вітаємо, {recipientName}!

            Ваш код для відновлення пароля: {code}

            Код дійсний протягом {_verificationOptions.CodeExpirationMinutes} хвилин.

            Якщо ви не запитували відновлення пароля,
            проігноруйте цей лист.
            """,

            HtmlBody = $"""
            <h2>Вітаємо, {safeRecipientName}!</h2>
            <p>Для відновлення пароля введіть код:</p>
            <h1>{safeCode}</h1>
            <p>Код дійсний протягом {_verificationOptions.CodeExpirationMinutes} хвилин.</p>
            <p>Якщо ви не запитували відновлення пароля,
            проігноруйте цей лист.</p>
            """
        };

        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();

        await client.ConnectAsync(
            _options.Host,
            _options.Port,
            SecureSocketOptions.Auto,
            cancellationToken
        );

        await client.AuthenticateAsync(
            _options.Username,
            _options.Password,
            cancellationToken
        );

        await client.SendAsync(
            new SmtpSendRequest(message),
            cancellationToken
        );

        await client.DisconnectAsync(
            true,
            cancellationToken
        );
    }

}
