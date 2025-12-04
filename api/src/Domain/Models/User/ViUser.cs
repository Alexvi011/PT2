// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Views;

namespace Domain.Models.User;

public class ViUser : ViShared
{
    public int Employee { get; set; }

    public string Dependency { get; set; } = string.Empty;

    public string Fullname { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string Profile { get; set; } = string.Empty;
}
