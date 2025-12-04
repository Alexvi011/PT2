// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.User;

namespace Application.Abstractions.Providers;

public interface ILdapProvider
{
    bool IsUserAuthenticated(string username, string password);

    ViUserDetail? GetUserInfo(int userId);
}
