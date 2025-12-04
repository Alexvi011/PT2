// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Providers;
using Domain.Shared.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;
using UploadMultimedia.Configuration;

namespace UploadMultimedia;

[DisallowConcurrentExecution]
internal sealed class JobExecution(
    ILogger<JobExecution> logger,
    IOptions<MultimediaJobSetUp> options,
    IMultimediaProvider multimediaProvider)
    : IJob
{
    private readonly MultimediaJobSetUp _notificationSetup = options.Value;

    public async Task Execute(IJobExecutionContext context)
    {
        JobDataMap dataMap = context.MergedJobDataMap;

        if (dataMap.Get(_notificationSetup.JobData) is not MultimediaData multimediaData)
        {
            logger.LogWarning("No multimedia data found.");

            await Task.CompletedTask;
            return;
        }

        string fileName = "multimediaData.FileName";

        UploadFileKey result = multimediaProvider.Upload(multimediaData.File, multimediaData.Directory, ref fileName);

        if (result.Equals(UploadFileKey.Correct))
            logger.LogInformation("File uploaded successfully.");
        else
            logger.LogWarning("Fail to upload file with status: {Result}.", result);

        await Task.CompletedTask;
    }
}
