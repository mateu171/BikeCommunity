
using BikeCommunity.Api.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace BikeCommunity.Api.Services;

public class EmailSenderService
{
    private readonly EmailSenderOptions _options;

    public EmailSenderService(
        IOptions<EmailSenderOptions> options)
    {
        _options = options.Value;
    }

    public async Task SendVerificationCodeAsync(
        string recipientEmail,
        string recipientName,
        string code,
        CancellationToken cancellationToken = default)
    {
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

                Код дійсний протягом 10 хвилин.

                Якщо ви не реєструвалися в BikeCommunity,
                проігноруйте цей лист.
                """,

            HtmlBody = $"""
                <h2>Вітаємо, {recipientName}!</h2>
                <p>Для підтвердження електронної пошти введіть код:</p>
                <h1>{code}</h1>
                <p>Код дійсний протягом 10 хвилин.</p>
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
}
