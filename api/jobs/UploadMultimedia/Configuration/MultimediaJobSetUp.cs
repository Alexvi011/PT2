// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;

namespace UploadMultimedia.Configuration;

internal sealed class MultimediaJobSetUp
{
    [Required]
    public string Key { get; init; } = string.Empty;

    [Required]
    public string Description { get; init; } = string.Empty;

    public string JobName => $"{Key}Job";

    public string JobData => $"{Key}Data";

    [Required]
    public string Root { get; init; } = string.Empty;

    [Required]
    public string Source { get; init; } = string.Empty;

    public List<string> Extensions { get; init; } = [];

    public List<string> ContentTypes { get; init; } = [];

}
