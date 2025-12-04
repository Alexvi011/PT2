// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using Application.Abstractions.Providers;
using Microsoft.Extensions.Options;

namespace EmailNotification.Configuration;

internal sealed class EmailProvider(IOptions<EmailNotificationJobSetup> options) : IEmailProvider
{
    private readonly EmailNotificationJobSetup _setup = options.Value;

    public void Send(string to, string subject, string body, List<string>? attachments)
    {
        using SmtpClient smtpClient = CreateSmtpClientInstance();

        MailMessage? mailMessage = GetMailMessage(to, subject, body);

        if (mailMessage is null)
            return;

        if (attachments is not null)
            foreach (Attachment attachment in attachments.Select(AttachFile).OfType<Attachment>())
                mailMessage.Attachments.Add(attachment);

        smtpClient.Send(mailMessage);
    }

    private SmtpClient CreateSmtpClientInstance()
    {
        return new SmtpClient(_setup.Host)
        {
            EnableSsl = _setup.Ssl,
            UseDefaultCredentials = false,
            Port = _setup.Port,
            Credentials = new NetworkCredential(_setup.Address, _setup.Password)
        };
    }

    private MailMessage? GetMailMessage(string to, string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(to) || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(body))
            return null;

        MailMessage mailMessage = new(_setup.Address, to, subject, body)
        {
            DeliveryNotificationOptions = DeliveryNotificationOptions.Delay,
            IsBodyHtml = true,
            From = new MailAddress(_setup.Address, _setup.Name),
            Priority = MailPriority.Normal,
            Body = body
        };

        AlternateView alternateView = AlternateView.CreateAlternateViewFromString(body, Encoding.UTF8, "text/html");

        mailMessage.AlternateViews.Add(alternateView);

        return mailMessage;
    }

    private static Attachment? AttachFile(string urlFile)
    {
        if (string.IsNullOrWhiteSpace(urlFile))
            return null;

        ContentType contentType = new()
        {
            MediaType = MediaTypeNames.Application.Octet,
            Name = Path.GetFileName(urlFile)
        };

        return new Attachment(urlFile, contentType);
    }
}
