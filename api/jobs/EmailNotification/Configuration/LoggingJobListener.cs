// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;

namespace EmailNotification.Configuration;

internal sealed class LoggingJobListener(
    ILogger<LoggingJobListener> logger,
    IOptions<EmailNotificationJobSetup> options)
    : IJobListener
{
    private readonly EmailNotificationJobSetup _setup = options.Value;

    public string Name => _setup.JobName;

    public Task JobToBeExecuted(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting job: {JobName}", _setup.JobName);

        return Task.CompletedTask;
    }

    public Task JobExecutionVetoed(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {

        logger.LogWarning("Job execution vetoed: {JobName}", _setup.JobName);

        return Task.CompletedTask;
    }

    public Task JobWasExecuted(
        IJobExecutionContext context,
        JobExecutionException? jobException,
        CancellationToken cancellationToken = default)
    {
        if (jobException is not null)
            logger.LogError(jobException, "Job {JobName} failed", _setup.JobName);
        else
            logger.LogInformation("Completed job: {JobName}", _setup.JobName);

        return Task.CompletedTask;
    }
}
