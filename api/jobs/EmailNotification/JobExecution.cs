// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Reflection;
using Application.Abstractions.Providers;
using EmailNotification.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;

namespace EmailNotification;

[DisallowConcurrentExecution]
internal sealed class JobExecution(
    ILogger<JobExecution> logger,
    IOptions<EmailNotificationJobSetup> setup,
    IEmailProvider emailProvider)
    : IJob
{
    private readonly EmailNotificationJobSetup _setup = setup.Value;

    public async Task Execute(IJobExecutionContext context)
    {
        JobDataMap dataMap = context.MergedJobDataMap;

        if (dataMap.Get(_setup.JobData) is not EmailData emailData)
        {
            logger.LogWarning("No email data found.");

            await Task.CompletedTask;
            return;
        }

        string emailBody = GetHtmlEmailBody(emailData.FileName, emailData.Data);

        if (string.IsNullOrWhiteSpace(emailBody))
        {
            logger.LogWarning("Resource '{EmailDataFileName}' not found.", emailData.FileName);

            await Task.CompletedTask;
            return;
        }

        emailProvider.Send(
            emailData.To,
            emailData.Subject,
            emailBody,
            emailData.Attachments);

        await Task.CompletedTask;
    }

    private static string GetHtmlEmailBody(string fileName, params object[] data)
    {
        string html = GetEmbeddedHtml(fileName);

        for (int i = 0; i < data.Length; i++)
            html = html.Replace("{" + i + "}", data[i].ToString());

        return html.Trim();
    }

    private static string GetEmbeddedHtml(string fileName)
    {
        string resourceName = $"EmailNotification.Templates.{fileName}.html";

        Assembly assembly = Assembly.GetExecutingAssembly();

        using Stream? stream = assembly.GetManifestResourceStream(resourceName);

        if (stream is null)
            return string.Empty;

        using StreamReader reader = new(stream);

        string content = reader.ReadToEnd();

        return content.Trim();
    }
}
