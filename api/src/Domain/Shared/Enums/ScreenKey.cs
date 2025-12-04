// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Shared.Enums;

public enum ScreenKey : short
{
    [Description("Home")]
    Home = 00,

    [Description("Perfiles")]
    Profiles = 01,

    [Description("Usuarios")]
    Users = 02,

    [Description("Contencioso")]
    Litigations = 03,

    [Description("Corporativo")]
    Corporates = 04,

    [Description("Consultivo")]
    Advisories = 05,
}
