// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Messaging;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Quartz;

namespace Infrastructure.Implementations.Messaging;

internal sealed class MessengerBus(
    ISchedulerFactory schedulerFactory,
    IOptions<JobSetup> options)
{
    private IScheduler? _scheduler;

    private readonly JobSetup _options = options.Value;

    public async Task Publish(MessageTypeKey messageType, object data)
    {
        JobKey jobKey = _options.BuildJobKey(messageType);

        JobDataMap jobData = _options.SetJobData(messageType, data);

        await Execute(jobKey, jobData, 10);
    }

    private async Task Execute(JobKey jobKey, JobDataMap jobData, int delay)
    {
        _scheduler ??= await schedulerFactory.GetScheduler();

        ITrigger trigger = TriggerBuilder
            .Create()
            .ForJob(jobKey)
            .UsingJobData(jobData)
            .StartAt(DateTimeOffset.UtcNow.AddSeconds(delay))
            .Build();

        await _scheduler.ScheduleJob(trigger);
    }
}
