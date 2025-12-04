// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using Domain.Messaging;
using Quartz;

namespace Infrastructure.Settings;

internal sealed class JobSetup
{
    [Required]
    public string UploadMultimediaMessageGroup { get; init; } = string.Empty;

    [Required]
    public string EmailNotificationMessageGroup { get; init; } = string.Empty;

    [Required]
    public string ReportingMessageGroup { get; init; } = string.Empty;

    public JobKey BuildJobKey(MessageTypeKey messageType)
    {
        string key = GetKey(messageType);

        return JobKey.Create($"{key}Job", UploadMultimediaMessageGroup);
    }

    public JobDataMap SetJobData(MessageTypeKey messageType, object value)
    {
        string key = GetKey(messageType);

        JobDataMap jobData = new() { { $"{key}Data", value } };

        return jobData;
    }

    private string GetKey(MessageTypeKey messageType) => messageType switch
    {
        MessageTypeKey.UploadMultimedia => UploadMultimediaMessageGroup,
        MessageTypeKey.EmailNotification => EmailNotificationMessageGroup,
        MessageTypeKey.Reporting => ReportingMessageGroup,
        _ => ""
    };
}
