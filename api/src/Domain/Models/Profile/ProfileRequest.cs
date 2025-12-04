// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using Domain.DataAnnotations;
using Domain.Resources;

namespace Domain.Models.Profile;

public sealed record ProfileRequest
{

    [Required(ErrorMessage = RequiredErrors.ProfileNameRequired)]
    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    [ListRequired(ErrorMessage = RequiredErrors.ProfileAccessRequired)]
    public List<ProfileAccessRequest> Access { get; init; } = [];
}
